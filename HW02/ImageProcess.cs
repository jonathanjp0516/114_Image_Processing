using System;
using System.Drawing;
using System.Drawing.Imaging;

public static class ImageProcess
{
    // ==========================================
    // [沿用] 基礎功能：轉灰階
    // ==========================================
    public static Bitmap ToGrayscale(Bitmap source)
    {
        int w = source.Width;
        int h = source.Height;
        Bitmap dst = new Bitmap(w, h, PixelFormat.Format24bppRgb);

        BitmapData srcData = source.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        BitmapData dstData = dst.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

        unsafe
        {
            byte* ptrSrc = (byte*)srcData.Scan0;
            byte* ptrDst = (byte*)dstData.Scan0;
            int stride = srcData.Stride;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int index = y * stride + x * 3;
                    byte b = ptrSrc[index];
                    byte g = ptrSrc[index + 1];
                    byte r = ptrSrc[index + 2];
                    byte gray = (byte)((r + g + b) / 3);

                    ptrDst[index] = gray;
                    ptrDst[index + 1] = gray;
                    ptrDst[index + 2] = gray;
                }
            }
        }
        source.UnlockBits(srcData);
        dst.UnlockBits(dstData);
        return dst;
    }

    // ==========================================
    // [沿用] 基礎功能：等比例縮放 (防止 Local HE 跑太久炸開)
    // ==========================================
    public static Bitmap ResizeKeepAspect(Bitmap src, int maxDimension)
    {
        if (src.Width <= maxDimension && src.Height <= maxDimension) return new Bitmap(src);

        int newW, newH;
        if (src.Width > src.Height)
        {
            newW = maxDimension;
            newH = (int)(src.Height * ((float)newW / src.Width));
        }
        else
        {
            newH = maxDimension;
            newW = (int)(src.Width * ((float)newH / src.Height));
        }
        return new Bitmap(src, new Size(newW, newH));
    }

    // ==========================================
    // [新功能] 作業 2-1: Global Histogram Equalization
    // ==========================================
    public static Bitmap GlobalHE(Bitmap src)
    {
        int w = src.Width;
        int h = src.Height;
        Bitmap dst = new Bitmap(w, h, PixelFormat.Format24bppRgb);

        BitmapData srcData = src.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        BitmapData dstData = dst.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

        unsafe
        {
            byte* pSrc = (byte*)srcData.Scan0;
            byte* pDst = (byte*)dstData.Scan0;
            int stride = srcData.Stride;

            // 1. 統計直方圖
            int[] histogram = new int[256];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    // 取藍色通道代表灰階值
                    histogram[pSrc[y * stride + x * 3]]++;
                }
            }

            // 2. 計算 CDF (累積分布) 與 對應表 (Map)
            int totalPixels = w * h;
            int[] cdf = new int[256];
            byte[] map = new byte[256];
            long sum = 0;

            // 找出最小非0的CDF值 (雖簡化版公式可忽略，但標準版有助對比)
            // 這裡採用標準簡化公式: output = floor(255 * CDF(v))
            for (int i = 0; i < 256; i++)
            {
                sum += histogram[i];
                cdf[i] = (int)sum;
                map[i] = (byte)(255.0 * cdf[i] / totalPixels);
            }

            // 3. 填入新像素
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int idx = y * stride + x * 3;
                    byte oldVal = pSrc[idx];
                    byte newVal = map[oldVal];

                    pDst[idx] = newVal;
                    pDst[idx + 1] = newVal;
                    pDst[idx + 2] = newVal;
                }
            }
        }
        src.UnlockBits(srcData);
        dst.UnlockBits(dstData);
        return dst;
    }

    // ==========================================
    // [新功能] 作業 2-2: Local Histogram Equalization
    // ==========================================
    public static Bitmap LocalHE(Bitmap src, int windowSize)
    {
        int w = src.Width;
        int h = src.Height;
        Bitmap dst = new Bitmap(w, h, PixelFormat.Format24bppRgb);

        BitmapData srcData = src.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        BitmapData dstData = dst.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

        int stride = srcData.Stride;
        int radius = windowSize / 2;

        unsafe
        {
            byte* pSrc = (byte*)srcData.Scan0;
            byte* pDst = (byte*)dstData.Scan0;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int centerIdx = y * stride + x * 3;
                    byte centerVal = pSrc[centerIdx];

                    // 針對每個像素，統計其周圍 Window 的直方圖
                    // 優化技巧：不需要算完整 Map，只要算出 CenterVal 在局部區域排第幾名 (CDF)
                    int countLessOrEqual = 0;
                    int totalInWindow = 0;

                    for (int wy = -radius; wy <= radius; wy++)
                    {
                        int ny = y + wy;
                        if (ny < 0 || ny >= h) continue; // 邊界檢查

                        for (int wx = -radius; wx <= radius; wx++)
                        {
                            int nx = x + wx;
                            if (nx < 0 || nx >= w) continue; // 邊界檢查

                            int nIdx = ny * stride + nx * 3;
                            byte nVal = pSrc[nIdx];

                            // 只要統計小於等於中心值的數量即可 (這就是該點的 CDF 值)
                            if (nVal <= centerVal)
                            {
                                countLessOrEqual++;
                            }
                            totalInWindow++;
                        }
                    }

                    // 公式: New = 255 * (LocalCDF)
                    byte newVal = (byte)(255.0 * countLessOrEqual / totalInWindow);

                    pDst[centerIdx] = newVal;
                    pDst[centerIdx + 1] = newVal;
                    pDst[centerIdx + 2] = newVal;
                }
            }
        }
        src.UnlockBits(srcData);
        dst.UnlockBits(dstData);
        return dst;
    }
}
