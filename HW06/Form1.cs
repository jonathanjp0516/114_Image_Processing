using System;
using System.Drawing;
using System.Windows.Forms;

namespace HW06
{
    public partial class Form1 : Form
    {
        private Bitmap _imgOriginal;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            // 建議選 512x512 的圖片，計算比較方便
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                Bitmap raw = new Bitmap(ofd.FileName);
                // 轉灰階
                _imgOriginal = ImageProcess.ToGrayscale(raw);
                picOriginal.Image = _imgOriginal;
                picResult.Image = null;
            }
        }

        // 作業 1: DCT
        private void btnDCT_Click(object sender, EventArgs e)
        {
            if (_imgOriginal == null) return;

            // 執行 DCT -> 去除高頻 -> IDCT
            Bitmap result = ImageProcess.DCT_Compression(_imgOriginal);
            picResult.Image = result;

            result.Save("DCT_Result.jpg");
        }

        // 作業 2: Wavelet
        private void btnWavelet_Click(object sender, EventArgs e)
        {
            if (_imgOriginal == null) return;

            // 執行 3 層 Haar Wavelet
            Bitmap result = ImageProcess.WaveletTransform(_imgOriginal, 3);
            picResult.Image = result;

            result.Save("Wavelet_Result.jpg");
        }
    }
}