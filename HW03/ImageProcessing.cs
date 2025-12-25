using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;

public static class ImageProcess
{
    private static Random rand = new Random();

    // 1. 基礎灰階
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

    // ----------------------------------------------------
    // 作業 (1): Spatial Lowpass Filter (平均濾波器)
    // ----------------------------------------------------
    public static Bitmap BoxFilter(Bitmap src, int maskSize)
    {
        int w = src.Width;
        int h = src.Height;
        Bitmap dst = new Bitmap(w, h, PixelFormat.Format24bppRgb);
        BitmapData srcData = src.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        BitmapData dstData = dst.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

        int stride = srcData.Stride;
        int r = maskSize / 2;

        unsafe
        {
            byte* pSrc = (byte*)srcData.Scan0;
            byte* pDst = (byte*)dstData.Scan0;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int sum = 0;
                    int count = 0;

                    for (int ky = -r; ky <= r; ky++)
                    {
                        int ny = y + ky;
                        if (ny < 0 || ny >= h) continue;
                        for (int kx = -r; kx <= r; kx++)
                        {
                            int nx = x + kx;
                            if (nx < 0 || nx >= w) continue;

                            // 取灰階值 (B channel)
                            sum += pSrc[ny * stride + nx * 3];
                            count++;
                        }
                    }

                    byte avg = (byte)(sum / count);
                    int idx = y * stride + x * 3;
                    pDst[idx] = pDst[idx + 1] = pDst[idx + 2] = avg;
                }
            }
        }
        src.UnlockBits(srcData);
        dst.UnlockBits(dstData);
        return dst;
    }

    // ----------------------------------------------------
    // 作業 (2) & (3) 雜訊產生工具
    // ----------------------------------------------------

    // 加入椒鹽雜訊 (Impulse Noise)
    // saltProb: 白雜訊機率 (0.05), pepperProb: 黑雜訊機率 (0.1)
    public static Bitmap AddImpulseNoise(Bitmap src, float saltProb, float pepperProb)
    {
        Bitmap dst = (Bitmap)src.Clone();
        int w = dst.Width;
        int h = dst.Height;
        BitmapData data = dst.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);

        unsafe
        {
            byte* ptr = (byte*)data.Scan0;
            int stride = data.Stride;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    double r = rand.NextDouble();
                    int idx = y * stride + x * 3;

                    if (r < pepperProb)
                    {
                        // Pepper (Black)
                        ptr[idx] = ptr[idx + 1] = ptr[idx + 2] = 0;
                    }
                    else if (r < (pepperProb + saltProb))
                    {
                        // Salt (White)
                        ptr[idx] = ptr[idx + 1] = ptr[idx + 2] = 255;
                    }
                }
            }
        }
        dst.UnlockBits(data);
        return dst;
    }

    // 加入混合雜訊 (Gaussian + Impulse)
    // Gaussian: Mean=0, Var=200 => StdDev = sqrt(200) approx 14.14
    public static Bitmap AddMixedNoise(Bitmap src)
    {
        Bitmap dst = (Bitmap)src.Clone();
        int w = dst.Width;
        int h = dst.Height;
        BitmapData data = dst.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);

        double stdDev = Math.Sqrt(200);

        unsafe
        {
            byte* ptr = (byte*)data.Scan0;
            int stride = data.Stride;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int idx = y * stride + x * 3;
                    int oldVal = ptr[idx];

                    // 1. 先加 Gaussian Noise (Box-Muller Transform)
                    double u1 = 1.0 - rand.NextDouble();
                    double u2 = 1.0 - rand.NextDouble();
                    double randStdNormal = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Sin(2.0 * Math.PI * u2);
                    double gaussianNoise = 0 + stdDev * randStdNormal;

                    int newVal = (int)(oldVal + gaussianNoise);
                    // Clamp 0~255
                    if (newVal > 255) newVal = 255;
                    if (newVal < 0) newVal = 0;

                    // 2. 再加 Impulse Noise (5% salt, 5% pepper)
                    double r = rand.NextDouble();
                    if (r < 0.05) newVal = 0;       // Pepper
                    else if (r < 0.10) newVal = 255; // Salt

                    ptr[idx] = ptr[idx + 1] = ptr[idx + 2] = (byte)newVal;
                }
            }
        }
        dst.UnlockBits(data);
        return dst;
    }

    // ----------------------------------------------------
    // 作業 (2): Median Filter (中值濾波)
    // ----------------------------------------------------
    public static Bitmap MedianFilter(Bitmap src, int maskSize)
    {
        int w = src.Width;
        int h = src.Height;
        Bitmap dst = new Bitmap(w, h, PixelFormat.Format24bppRgb);
        BitmapData srcData = src.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        BitmapData dstData = dst.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

        int stride = srcData.Stride;
        int r = maskSize / 2;

        unsafe
        {
            byte* pSrc = (byte*)srcData.Scan0;
            byte* pDst = (byte*)dstData.Scan0;

            // 預先宣告陣列避免一直 new
            byte[] windowPixels = new byte[maskSize * maskSize];

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int count = 0;
                    for (int ky = -r; ky <= r; ky++)
                    {
                        int ny = y + ky;
                        if (ny < 0 || ny >= h) continue;
                        for (int kx = -r; kx <= r; kx++)
                        {
                            int nx = x + kx;
                            if (nx < 0 || nx >= w) continue;

                            windowPixels[count++] = pSrc[ny * stride + nx * 3];
                        }
                    }

                    // 排序
                    Array.Sort(windowPixels, 0, count);
                    // 取中位數
                    byte median = windowPixels[count / 2];

                    int idx = y * stride + x * 3;
                    pDst[idx] = pDst[idx + 1] = pDst[idx + 2] = median;
                }
            }
        }
        src.UnlockBits(srcData);
        dst.UnlockBits(dstData);
        return dst;
    }

    // ----------------------------------------------------
    // 作業 (3): Alpha-Trimmed Mean Filter
    // 固定使用 3x3 Mask
    // T: 每一端要修剪掉的數量 (Trim parameter)
    // ----------------------------------------------------
    public static Bitmap AlphaTrimmedMeanFilter(Bitmap src, int T)
    {
        int w = src.Width;
        int h = src.Height;
        Bitmap dst = new Bitmap(w, h, PixelFormat.Format24bppRgb);
        BitmapData srcData = src.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        BitmapData dstData = dst.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

        int stride = srcData.Stride;
        // 固定 3x3 => r=1
        int r = 1;

        unsafe
        {
            byte* pSrc = (byte*)srcData.Scan0;
            byte* pDst = (byte*)dstData.Scan0;
            byte[] windowPixels = new byte[9];

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int count = 0;
                    for (int ky = -r; ky <= r; ky++)
                    {
                        int ny = y + ky;
                        // 邊界補值：如果超出邊界，直接取邊緣點，保持 9 個點
                        // 或是簡單跳過 (這裡為了保持 Trim 邏輯，建議用 Clamp)
                        if (ny < 0) ny = 0;
                        if (ny >= h) ny = h - 1;

                        for (int kx = -r; kx <= r; kx++)
                        {
                            int nx = x + kx;
                            if (nx < 0) nx = 0;
                            if (nx >= w) nx = w - 1;

                            windowPixels[count++] = pSrc[ny * stride + nx * 3];
                        }
                    }

                    // 排序
                    Array.Sort(windowPixels);

                    // Alpha-Trimmed 邏輯
                    // 總共9個點，去掉前面 T 個，去掉後面 T 個，剩餘的取平均
                    int sum = 0;
                    int actualCount = 0;

                    // 範圍從 T 到 (9 - T - 1)
                    // T=1: index 1~7
                    // T=2: index 2~6
                    // T=4: index 4 (就是中位數)
                    for (int k = T; k < (9 - T); k++)
                    {
                        sum += windowPixels[k];
                        actualCount++;
                    }

                    byte resultVal;
                    if (actualCount > 0)
                        resultVal = (byte)(sum / actualCount);
                    else
                        resultVal = windowPixels[4]; // fallback to median if error

                    int idx = y * stride + x * 3;
                    pDst[idx] = pDst[idx + 1] = pDst[idx + 2] = resultVal;
                }
            }
        }
        src.UnlockBits(srcData);
        dst.UnlockBits(dstData);
        return dst;
    }

    // ==========================================
    // 作業 (4): Sharpening / High-Boost Filter
    // 依賴作業(1)的 BoxFilter 來產生 Lowpass 影像
    // 公式: Result = A * Original - Lowpass
    // ------------------------------------------
    // Task 1 (Highpass Sharpening) 通常等同於 A = 2.0
    // Task 2 (High-Boost) 則是指定 A = 1.2, A = 3.0 等等
    // ==========================================
    public static Bitmap ApplyHighBoost(Bitmap src, int maskSize, float A)
    {
        // 1. 先利用 BoxFilter 取得模糊影像 (Lowpass)
        Bitmap blur = BoxFilter(src, maskSize);

        int w = src.Width;
        int h = src.Height;
        Bitmap dst = new Bitmap(w, h, PixelFormat.Format24bppRgb);

        BitmapData srcData = src.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        BitmapData blurData = blur.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        BitmapData dstData = dst.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

        unsafe
        {
            byte* pSrc = (byte*)srcData.Scan0;
            byte* pBlur = (byte*)blurData.Scan0;
            byte* pDst = (byte*)dstData.Scan0;
            int stride = srcData.Stride; // 假設全部 stride 一樣

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int idx = y * stride + x * 3;

                    // 對 RGB 三個通道做 High-Boost 運算
                    for (int c = 0; c < 3; c++)
                    {
                        byte original = pSrc[idx + c];
                        byte lowpass = pBlur[idx + c];

                        // 公式: A * Original - Lowpass
                        float val = A * original - lowpass;

                        // 截斷處理 (Clamp) 0~255
                        if (val > 255) val = 255;
                        if (val < 0) val = 0;

                        pDst[idx + c] = (byte)val;
                    }
                }
            }
        }

        src.UnlockBits(srcData);
        blur.UnlockBits(blurData);
        dst.UnlockBits(dstData);

        // blur 是一張暫存圖片，用完要釋放記憶體
        blur.Dispose();

        return dst;
    }
}
