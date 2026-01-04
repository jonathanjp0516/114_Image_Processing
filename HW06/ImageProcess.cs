using System;
using System.Drawing;
using System.Drawing.Imaging;

public static class ImageProcess
{
    // 基礎灰階
    public static Bitmap ToGrayscale(Bitmap source)
    {
        int w = source.Width;
        int h = source.Height;
        Bitmap dst = new Bitmap(w, h, PixelFormat.Format24bppRgb);
        BitmapData srcData = source.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        BitmapData dstData = dst.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
        unsafe
        {
            byte* pSrc = (byte*)srcData.Scan0;
            byte* pDst = (byte*)dstData.Scan0;
            int stride = srcData.Stride;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int idx = y * stride + x * 3;
                    byte gray = (byte)((pSrc[idx] + pSrc[idx + 1] + pSrc[idx + 2]) / 3);
                    pDst[idx] = pDst[idx + 1] = pDst[idx + 2] = gray;
                }
            }
        }
        source.UnlockBits(srcData);
        dst.UnlockBits(dstData);
        return dst;
    }

    // ==========================================
    // 作業 1: DCT (8x8 Block Processing)
    // 流程: 分割 8x8 -> DCT -> 保留左上 25% -> IDCT -> 重組
    // ==========================================
    public static Bitmap DCT_Compression(Bitmap src)
    {
        int w = src.Width;
        int h = src.Height;

        // 為了方便處理，確保寬高是 8 的倍數 (作業說用 512x512 人頭照，這符合)
        Bitmap dst = new Bitmap(w, h, PixelFormat.Format24bppRgb);
        BitmapData srcData = src.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        BitmapData dstData = dst.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

        int stride = srcData.Stride;

        // 預先計算 Cosine Table 加速 (雖然 512x512 硬算也很快)
        double[,] cosTable = new double[8, 8];
        double c_alpha = 1.0 / Math.Sqrt(2.0); // alpha(0)

        for (int u = 0; u < 8; u++)
        {
            for (int x = 0; x < 8; x++)
            {
                cosTable[u, x] = Math.Cos(((2.0 * x + 1.0) * u * Math.PI) / 16.0);
            }
        }

        unsafe
        {
            byte* pSrc = (byte*)srcData.Scan0;
            byte* pDst = (byte*)dstData.Scan0;

            // 針對每個 8x8 Block 進行迴圈
            for (int by = 0; by < h; by += 8)
            {
                for (int bx = 0; bx < w; bx += 8)
                {
                    // 1. 讀取 8x8 Block (轉成 double 運算)
                    double[,] f = new double[8, 8];
                    for (int y = 0; y < 8; y++)
                    {
                        for (int x = 0; x < 8; x++)
                        {
                            // 邊界檢查 (雖然 512x512 不會超界)
                            int imgY = by + y;
                            int imgX = bx + x;
                            if (imgY >= h) imgY = h - 1;
                            if (imgX >= w) imgX = w - 1;

                            // 減去 128 (Level Shift) 讓數值分布在 0 附近，DCT 效果較好
                            f[y, x] = pSrc[imgY * stride + imgX * 3] - 128;
                        }
                    }

                    // 2. Forward DCT: F(u,v)
                    double[,] F = new double[8, 8];
                    for (int u = 0; u < 8; u++)
                    {
                        for (int v = 0; v < 8; v++)
                        {
                            double sum = 0.0;
                            for (int x = 0; x < 8; x++)
                            {
                                for (int y = 0; y < 8; y++)
                                {
                                    sum += f[y, x] * cosTable[u, x] * cosTable[v, y];
                                }
                            }
                            double alphaU = (u == 0) ? c_alpha : 1.0;
                            double alphaV = (v == 0) ? c_alpha : 1.0;
                            F[u, v] = 0.25 * alphaU * alphaV * sum;
                        }
                    }

                    // 3. 濾波 (去除高頻，保留左上 25%)
                    // 25% of 64 pixels = 16 pixels. 
                    // 簡單做法：保留 u=0~3, v=0~3 (4x4 區域)
                    for (int u = 0; u < 8; u++)
                    {
                        for (int v = 0; v < 8; v++)
                        {
                            if (u >= 4 || v >= 4) // 只要超出 4x4 範圍就設為 0
                            {
                                F[u, v] = 0.0;
                            }
                        }
                    }

                    // 4. Inverse DCT (IDCT): f'(x,y)
                    for (int x = 0; x < 8; x++)
                    {
                        for (int y = 0; y < 8; y++)
                        {
                            double sum = 0.0;
                            for (int u = 0; u < 8; u++)
                            {
                                for (int v = 0; v < 8; v++)
                                {
                                    double alphaU = (u == 0) ? c_alpha : 1.0;
                                    double alphaV = (v == 0) ? c_alpha : 1.0;
                                    sum += alphaU * alphaV * F[u, v] * cosTable[u, x] * cosTable[v, y];
                                }
                            }
                            double val = 0.25 * sum + 128; // 加回 128

                            // Clamp
                            if (val < 0) val = 0;
                            if (val > 255) val = 255;

                            // 寫回結果影像
                            int imgY = by + y;
                            int imgX = bx + x;
                            if (imgY < h && imgX < w)
                            {
                                int idx = imgY * stride + imgX * 3;
                                pDst[idx] = pDst[idx + 1] = pDst[idx + 2] = (byte)val;
                            }
                        }
                    }
                }
            }
        }

        src.UnlockBits(srcData);
        dst.UnlockBits(dstData);
        return dst;
    }

    // ==========================================
    // 作業 2: Wavelet Transform (Haar DWT) - 3 Passes
    // ==========================================
    public static Bitmap WaveletTransform(Bitmap src, int levels)
    {
        int w = src.Width;
        int h = src.Height;

        // 為了運算方便，我們先把影像轉成 2D double 陣列
        double[,] data = new double[h, w];
        BitmapData srcData = src.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        unsafe
        {
            byte* pSrc = (byte*)srcData.Scan0;
            int stride = srcData.Stride;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    data[y, x] = pSrc[y * stride + x * 3];
        }
        src.UnlockBits(srcData);

        // 執行 Wavelet 轉換 (遞迴)
        int currentW = w;
        int currentH = h;

        for (int k = 0; k < levels; k++)
        {
            // 處理當前區域 (LL Band)
            Haar2D(data, currentW, currentH);

            // 下一輪只處理左上角 (LL)，寬高減半
            currentW /= 2;
            currentH /= 2;
        }

        // 將 double 陣列轉回 Bitmap 顯示
        // 注意：High Frequency (HL, LH, HH) 會有負值，通常顯示時要 +128 或取絕對值
        Bitmap dst = new Bitmap(w, h, PixelFormat.Format24bppRgb);
        BitmapData dstData = dst.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
        unsafe
        {
            byte* pDst = (byte*)dstData.Scan0;
            int stride = dstData.Stride;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    double val = data[y, x];

                    // 為了視覺化：如果是低頻區(LL)，直接顯示
                    // 如果是高頻區，通常數值很小且有正負，需要調整對比
                    // 這裡採用簡單策略：取絕對值 (或是 val + 128)
                    // 作業範例圖看起來是加了 offset 的灰色圖，我們用 Abs 比較容易看清楚結構，
                    // 或者是 val + 128。這裡使用 val + 128 並 Clamp 比較接近標準 Wavelet 顯示。

                    // 判斷是否在最後一層的 LL 區 (只有這裡是純影像)
                    bool isFinalLL = (x < currentW && y < currentH); // 注意 currentW 已經是迴圈跑完後的大小

                    // 修正：上面的 currentW 已經縮到最小了，我們需要判斷該像素是否屬於"當前層級"的 High band
                    // 簡單做法：除了最後一層 LL，其他都當作 High band 處理

                    // 但為了簡單，直接全部用 Abs 顯示強度，或者 +128
                    // 試試看 Abs，線條最清楚
                    val = Math.Abs(val);

                    // 如果要讓 LL 區看起來像原圖，高頻區像浮雕，可以用：
                    // if (!isFinalLL) val += 128; // (但是這需要準確追蹤每一層的邊界)

                    if (val > 255) val = 255;
                    if (val < 0) val = 0;

                    int idx = y * stride + x * 3;
                    pDst[idx] = pDst[idx + 1] = pDst[idx + 2] = (byte)val;
                }
            }
        }
        dst.UnlockBits(dstData);
        return dst;
    }

    // Haar 2D 核心 (單層處理)
    private static void Haar2D(double[,] data, int w, int h)
    {
        double[] tempRow = new double[w];
        double[] tempCol = new double[h];

        // 1. 水平方向處理 (Rows)
        for (int y = 0; y < h; y++)
        {
            // 複製目前這一列
            for (int x = 0; x < w; x++) tempRow[x] = data[y, x];

            // 計算 L (平均) 和 H (差值)
            for (int x = 0; x < w / 2; x++)
            {
                double avg = (tempRow[2 * x] + tempRow[2 * x + 1]) / 2.0;
                double diff = (tempRow[2 * x] - tempRow[2 * x + 1]) / 2.0;

                // 前半段放平均 (L)
                data[y, x] = avg;
                // 後半段放差值 (H)
                data[y, x + w / 2] = diff;
            }
        }

        // 2. 垂直方向處理 (Cols) - 對剛才水平處理後的結果再做一次
        for (int x = 0; x < w; x++)
        {
            for (int y = 0; y < h; y++) tempCol[y] = data[y, x];

            for (int y = 0; y < h / 2; y++)
            {
                double avg = (tempCol[2 * y] + tempCol[2 * y + 1]) / 2.0;
                double diff = (tempCol[2 * y] - tempCol[2 * y + 1]) / 2.0;

                data[y, x] = avg;
                data[y + h / 2, x] = diff;
            }
        }
    }
}
