using System;
using System.Drawing;
using System.Security.Policy;
using System.Windows.Forms;

namespace HW04
{
    public partial class FormHW5 : Form
    {
        private Bitmap _imgOriginal;

        public FormHW5()
        {
            InitializeComponent();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                Bitmap raw = new Bitmap(ofd.FileName);
                // 建議縮小一點加快運算
                Bitmap resized = ImageProcess.ResizeKeepAspect(raw, 256);
                _imgOriginal = ImageProcess.ToGrayscale(resized);
                picOriginal.Image = _imgOriginal;
                picResult.Image = null;
            }
        }

        // ==========================================
        // 1. Prewitt Operator
        // ==========================================
        // 垂直邊緣偵測 (Vertical) -> 偵測左右差異
        private readonly int[,] PrewittV = { { -1, 0, 1 }, { -1, 0, 1 }, { -1, 0, 1 } };
        // 水平邊緣偵測 (Horizontal) -> 偵測上下差異
        private readonly int[,] PrewittH = { { -1, -1, -1 }, { 0, 0, 0 }, { 1, 1, 1 } };
        // 對角線 (Diagonal)
        private readonly int[,] PrewittD1 = { { 0, 1, 1 }, { -1, 0, 1 }, { -1, -1, 0 } };
        private readonly int[,] PrewittD2 = { { -1, -1, 0 }, { -1, 0, 1 }, { 0, 1, 1 } };

        private void btnPrewittV_Click(object sender, EventArgs e)
        {
            if (_imgOriginal == null) return;
            Bitmap result = ImageProcess.ApplyConvolution(_imgOriginal, PrewittV);
            picResult.Image = result;
            //result.Save($"ConvolutionV.jpg");
        }
        private void btnPrewittH_Click(object sender, EventArgs e)
        {
            if (_imgOriginal == null) return;
            picResult.Image = ImageProcess.ApplyConvolution(_imgOriginal, PrewittH);
        }
        private void btnPrewittDiag_Click(object sender, EventArgs e)
        {
            if (_imgOriginal == null) return;
            // 這裡示範其中一個對角線方向
            Bitmap result = ImageProcess.CombineGradients(_imgOriginal, PrewittD1, PrewittD2);
            picResult.Image = result;
            result.Save($"Prewitt_Diag_Combined.jpg");
        }
        private void btnPrewittAll_Click(object sender, EventArgs e)
        {
            if (_imgOriginal == null) return;
            // 合併 水平 與 垂直，顯示完整輪廓
            Bitmap result = ImageProcess.CombineGradients(_imgOriginal, PrewittH, PrewittV);
            picResult.Image = result;
            result.Save($"Prewitt_Combined.jpg");
        }

        // ==========================================
        // 2. Sobel Operator
        // ==========================================
        // 垂直 (加重中間權重)
        private readonly int[,] SobelV = { { -1, 0, 1 }, { -2, 0, 2 }, { -1, 0, 1 } };
        // 水平
        private readonly int[,] SobelH = { { -1, -2, -1 }, { 0, 0, 0 }, { 1, 2, 1 } };
        // 對角線
        private readonly int[,] SobelD1 = { { 0, 1, 2 }, { -1, 0, 1 }, { -2, -1, 0 } };

        private void btnSobelV_Click(object sender, EventArgs e)
        {
            if (_imgOriginal == null) return;
            picResult.Image = ImageProcess.ApplyConvolution(_imgOriginal, SobelV);
        }
        private void btnSobelH_Click(object sender, EventArgs e)
        {
            if (_imgOriginal == null) return;
            picResult.Image = ImageProcess.ApplyConvolution(_imgOriginal, SobelH);
        }
        private void btnSobelDiag_Click(object sender, EventArgs e)
        {
            if (_imgOriginal == null) return;
            Bitmap result = ImageProcess.ApplyConvolution(_imgOriginal, SobelD1);
            picResult.Image = result;
            result.Save($"Sobel_Diag.jpg");
        }
        private void btnSobelAll_Click(object sender, EventArgs e)
        {
            if (_imgOriginal == null) return;
            // 合併 水平 與 垂直
            Bitmap result = ImageProcess.CombineGradients(_imgOriginal, SobelH, SobelV);
            picResult.Image = result;
            result.Save($"Sobel_Combined.jpg");
        }

        // ==========================================
        // 3. Laplacian Filter (Sharpening Masks)
        // 依據作業 PDF 上的 Mask 數值
        // ==========================================
        // Mask A: 4-neighbor sharpening
        private readonly int[,] LapA = { { 0, -1, 0 }, { -1, 5, -1 }, { 0, -1, 0 } };
        // Mask B: 8-neighbor sharpening (Diagonal included)
        private readonly int[,] LapB = { { -1, -1, -1 }, { -1, 9, -1 }, { -1, -1, -1 } };

        private void btnLaplacianA_Click(object sender, EventArgs e)
        {
            if (_imgOriginal == null) return;
            // Laplacian 的結果可能包含負值，ApplyConvolution 預設有做 Abs 處理
            // 但這兩個 Mask 是 Sharpening Mask，總和為 1，不需要 Abs 也能顯示正常影像
            // 這裡直接套用即可
            Bitmap result = ImageProcess.ApplyConvolution(_imgOriginal, LapA, 1, false);
            picResult.Image = result;
            result.Save($"LaplacianA_Sharpened.jpg");
        }

        private void btnLaplacianB_Click(object sender, EventArgs e)
        {
            if (_imgOriginal == null) return;
            Bitmap result = ImageProcess.ApplyConvolution(_imgOriginal, LapB, 1, false);
            picResult.Image = result;
            result.Save($"LaplacianB_Sharpened.jpg");
        }
    }
}
