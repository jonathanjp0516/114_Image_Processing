using System;
using System.Drawing;
using System.Drawing.Imaging;

public static class ImageProcess
{
    // 轉灰階 (邊緣偵測前置作業)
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
    // 通用卷積運算 (Convolution 3x3)
    // weight: 總權重 (通常 Laplacian 為 1，邊緣偵測為 1 或不做除法)
    // ==========================================
    public static Bitmap ApplyConvolution(Bitmap src, int[,] mask, int weight = 1, bool isAbs = true)
    {
        int w = src.Width;
        int h = src.Height;
        Bitmap dst = new Bitmap(w, h, PixelFormat.Format24bppRgb);
        BitmapData srcData = src.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        BitmapData dstData = dst.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

        int stride = srcData.Stride;
        int r = 1; // 3x3 mask, radius = 1

        unsafe
        {
            byte* pSrc = (byte*)srcData.Scan0;
            byte* pDst = (byte*)dstData.Scan0;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int sum = 0;

                    for (int ky = -r; ky <= r; ky++)
                    {
                        int ny = y + ky;
                        if (ny < 0) ny = 0;      // 邊界處理 (Clamp)
                        if (ny >= h) ny = h - 1;

                        for (int kx = -r; kx <= r; kx++)
                        {
                            int nx = x + kx;
                            if (nx < 0) nx = 0;
                            if (nx >= w) nx = w - 1;

                            // 取灰階值
                            int val = pSrc[ny * stride + nx * 3];
                            // 卷積運算
                            sum += val * mask[ky + r, kx + r];
                        }
                    }

                    // 處理結果
                    if (weight != 0) sum /= weight;
                    if (isAbs) sum = Math.Abs(sum); // 邊緣偵測通常取絕對值

                    if (sum > 255) sum = 255;
                    if (sum < 0) sum = 0;

                    int idx = y * stride + x * 3;
                    pDst[idx] = pDst[idx + 1] = pDst[idx + 2] = (byte)sum;
                }
            }
        }
        source.UnlockBits(srcData);
        dst.UnlockBits(dstData);
        return dst;
    }

    // ==========================================
    // 計算梯度 magnitude (合併 Gx 和 Gy)
    // G = |Gx| + |Gy| (近似值，速度快) 或 sqrt(Gx^2 + Gy^2)
    // ==========================================
    public static Bitmap CombineGradients(Bitmap src, int[,] maskX, int[,] maskY)
    {
        int w = src.Width;
        int h = src.Height;
        Bitmap dst = new Bitmap(w, h, PixelFormat.Format24bppRgb);
        BitmapData srcData = src.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        BitmapData dstData = dst.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
        int stride = srcData.Stride;
        int r = 1;

        unsafe
        {
            byte* pSrc = (byte*)srcData.Scan0;
            byte* pDst = (byte*)dstData.Scan0;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int sumX = 0;
                    int sumY = 0;

                    for (int ky = -r; ky <= r; ky++)
                    {
                        int ny = y + ky;
                        if (ny < 0) ny = 0; if (ny >= h) ny = h - 1;
                        for (int kx = -r; kx <= r; kx++)
                        {
                            int nx = x + kx;
                            if (nx < 0) nx = 0; if (nx >= w) nx = w - 1;

                            int val = pSrc[ny * stride + nx * 3];
                            sumX += val * maskX[ky + r, kx + r];
                            sumY += val * maskY[ky + r, kx + r];
                        }
                    }

                    // 計算 Magnitude
                    int magnitude = Math.Abs(sumX) + Math.Abs(sumY);
                    if (magnitude > 255) magnitude = 255;

                    int idx = y * stride + x * 3;
                    pDst[idx] = pDst[idx + 1] = pDst[idx + 2] = (byte)magnitude;
                }
            }
        }
        source.UnlockBits(srcData);
        dst.UnlockBits(dstData);
        return dst;
    }
}