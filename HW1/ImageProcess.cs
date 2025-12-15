using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace HW1
{
    public static class ImageProcess
    {
        // 輔助函數：將彩色轉灰階 (依照作業公式: (R+G+B)/3)
        public static Bitmap ToGrayscale(Bitmap source)
        {
            int w = source.Width;
            int h = source.Height;
            Bitmap dst = new Bitmap(w, h, PixelFormat.Format24bppRgb);

            BitmapData srcData = source.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dstData = dst.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int bytesPerPixel = 3;
            int stride = srcData.Stride; // 掃描線寬度 (包含 Padding)

            unsafe
            {
                byte* ptrSrc = (byte*)srcData.Scan0;
                byte* ptrDst = (byte*)dstData.Scan0;

                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        // 指標位置計算
                        int index = y * stride + x * bytesPerPixel;

                        // Windows Bitmap 順序通常是 B, G, R
                        byte b = ptrSrc[index];
                        byte g = ptrSrc[index + 1];
                        byte r = ptrSrc[index + 2];

                        // 作業公式: (R+G+B)/3
                        byte gray = (byte)((r + g + b) / 3);

                        ptrDst[index] = gray;     // B
                        ptrDst[index + 1] = gray; // G
                        ptrDst[index + 2] = gray; // R
                    }
                }
            }

            source.UnlockBits(srcData);
            dst.UnlockBits(dstData);
            return dst;
        }

        // 作業 (1): 影像合成 F = mI1 + nI2
        public static Bitmap BlendImages(Bitmap img1, Bitmap img2, float m)
        {
            float n = 1.0f - m;
            int w = Math.Min(img1.Width, img2.Width);
            int h = Math.Min(img1.Height, img2.Height);

            Bitmap result = new Bitmap(w, h, PixelFormat.Format24bppRgb);

            BitmapData d1 = img1.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData d2 = img2.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dRes = result.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int stride = d1.Stride;

            unsafe
            {
                byte* p1 = (byte*)d1.Scan0;
                byte* p2 = (byte*)d2.Scan0;
                byte* pR = (byte*)dRes.Scan0;

                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w * 3; x++) // *3 因為是 RGB 三個通道一起處理
                    {
                        int idx = y * stride + x;
                        // 公式: F = m*I1 + n*I2
                        pR[idx] = (byte)(m * p1[idx] + n * p2[idx]);
                    }
                }
            }

            img1.UnlockBits(d1);
            img2.UnlockBits(d2);
            result.UnlockBits(dRes);

            return result;
        }

        // 作業 (2): 最近鄰插值 (First-Order / Nearest Neighbor)
        public static Bitmap ZoomNearest(Bitmap src, float k)
        {
            int newW = (int)(src.Width * k);
            int newH = (int)(src.Height * k);
            Bitmap result = new Bitmap(newW, newH, PixelFormat.Format24bppRgb);

            BitmapData srcData = src.LockBits(new Rectangle(0, 0, src.Width, src.Height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData resData = result.LockBits(new Rectangle(0, 0, newW, newH), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int srcStride = srcData.Stride;
            int resStride = resData.Stride;

            unsafe
            {
                byte* pSrc = (byte*)srcData.Scan0;
                byte* pRes = (byte*)resData.Scan0;

                for (int y = 0; y < newH; y++)
                {
                    // 反推來源座標
                    int srcY = (int)(y / k);
                    if (srcY >= src.Height) srcY = src.Height - 1;

                    for (int x = 0; x < newW; x++)
                    {
                        int srcX = (int)(x / k);
                        if (srcX >= src.Width) srcX = src.Width - 1;

                        int oldIdx = srcY * srcStride + srcX * 3;
                        int newIdx = y * resStride + x * 3;

                        pRes[newIdx] = pSrc[oldIdx];         // B
                        pRes[newIdx + 1] = pSrc[oldIdx + 1]; // G
                        pRes[newIdx + 2] = pSrc[oldIdx + 2]; // R
                    }
                }
            }

            src.UnlockBits(srcData);
            result.UnlockBits(resData);
            return result;
        }

        public static Bitmap ResizeKeepAspect(Bitmap src, int maxDimension)
        {
            int newW, newH;

            // 判斷是寬比較長，還是高比較長
            if (src.Width > src.Height)
            {
                // 寬度為主，設為 maxDimension (例如 600)
                newW = maxDimension;
                // 高度依比例縮放： 新高 = 原高 * (新寬 / 原寬)
                newH = (int)(src.Height * ((float)newW / src.Width));
            }
            else
            {
                // 高度為主
                newH = maxDimension;
                newW = (int)(src.Width * ((float)newH / src.Height));
            }

            // 建立新縮圖
            return new Bitmap(src, new Size(newW, newH));
        }

        // 作業 (2): 雙線性插值 (Bilinear Interpolation)
        public static Bitmap ZoomBilinear(Bitmap src, float k)
        {
            int newW = (int)(src.Width * k);
            int newH = (int)(src.Height * k);
            Bitmap result = new Bitmap(newW, newH, PixelFormat.Format24bppRgb);

            BitmapData srcData = src.LockBits(new Rectangle(0, 0, src.Width, src.Height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData resData = result.LockBits(new Rectangle(0, 0, newW, newH), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int srcStride = srcData.Stride;
            int resStride = resData.Stride;

            unsafe
            {
                byte* pSrc = (byte*)srcData.Scan0;
                byte* pRes = (byte*)resData.Scan0;

                for (int y = 0; y < newH; y++)
                {
                    // 計算對應的原始浮點數座標
                    float srcY = y / k;
                    int y1 = (int)srcY;
                    int y2 = Math.Min(y1 + 1, src.Height - 1);
                    float dy = srcY - y1; // Y方向權重

                    for (int x = 0; x < newW; x++)
                    {
                        float srcX = x / k;
                        int x1 = (int)srcX;
                        int x2 = Math.Min(x1 + 1, src.Width - 1);
                        float dx = srcX - x1; // X方向權重

                        // 我們需要取得四個點的指標位置
                        // P1(x1, y1), P2(x2, y1), P3(x1, y2), P4(x2, y2)

                        int idx1 = y1 * srcStride + x1 * 3;
                        int idx2 = y1 * srcStride + x2 * 3;
                        int idx3 = y2 * srcStride + x1 * 3;
                        int idx4 = y2 * srcStride + x2 * 3;

                        int targetIdx = y * resStride + x * 3;

                        // 對 RGB 三個通道分別做內插
                        for (int c = 0; c < 3; c++)
                        {
                            byte c1 = pSrc[idx1 + c];
                            byte c2 = pSrc[idx2 + c];
                            byte c3 = pSrc[idx3 + c];
                            byte c4 = pSrc[idx4 + c];

                            // 先對 X 方向內插
                            float topInterp = c1 * (1 - dx) + c2 * dx;
                            float botInterp = c3 * (1 - dx) + c4 * dx;

                            // 再對 Y 方向內插
                            float finalVal = topInterp * (1 - dy) + botInterp * dy;

                            pRes[targetIdx + c] = (byte)Math.Round(finalVal);
                        }
                    }
                }
            }

            src.UnlockBits(srcData);
            result.UnlockBits(resData);
            return result;
        }
    }
}