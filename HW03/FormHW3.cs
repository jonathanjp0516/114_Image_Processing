using System;
using System.Drawing;
using System.Security.Policy;
using System.Windows.Forms;

namespace HW03
{
    public partial class FormHW3 : Form
    {
        private Bitmap _imgOriginal;
        private Bitmap _imgNoisy;

        public FormHW3()
        {
            InitializeComponent();
            if (cmbMaskSize.Items.Count > 0) cmbMaskSize.SelectedIndex = 0;
        }

        // Load Img
        private void btnLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                using (Bitmap raw = new Bitmap(ofd.FileName))
                {
                    Bitmap resized = ImageProcess.ResizeKeepAspect(raw, 512);

                    _imgOriginal = ImageProcess.ToGrayscale(resized);
                    //_imgOriginal = new Bitmap(resized);
                }

                picOriginal.Image = _imgOriginal;
                picResult.Image = null;
            }
        }

        //Lowpass Filter
        private void btnLowpass_Click(object sender, EventArgs e)
        {
            if (_imgOriginal == null) return;

            int size = int.Parse(cmbMaskSize.Text);

            Bitmap result = ImageProcess.BoxFilter(_imgOriginal, size);
            picResult.Image = result;

            result.Save($"Lowpass_{size}x{size}.jpg");
        }

        //Median Filter

        //Impulse 15%
        private void btnAddImpulseNoise_Click(object sender, EventArgs e)
        {
            if (_imgOriginal == null) return;

            // 15% noise 5% salt, 10% pepper
            _imgNoisy = ImageProcess.AddImpulseNoise(_imgOriginal, 0.05f, 0.10f);

            picResult.Image = _imgNoisy;
            _imgNoisy.Save($"ImpulseNoise.jpg");
            MessageBox.Show("已加入 15% 椒鹽雜訊，請接著按濾波按鈕。");
        }

        private void btnMedian3x3_Click(object sender, EventArgs e)
        {
            if (_imgNoisy == null) { MessageBox.Show("請先加入雜訊！"); return; }

            Bitmap result = ImageProcess.MedianFilter(_imgNoisy, 3);
            picResult.Image = result;
            result.Save($"MedianFilter_3.jpg");
        }

        private void btnMedian5x5_Click(object sender, EventArgs e)
        {
            if (_imgNoisy == null) { MessageBox.Show("請先加入雜訊！"); return; }

            Bitmap result = ImageProcess.MedianFilter(_imgNoisy, 5);
            picResult.Image = result;
            result.Save($"MedianFilter_5.jpg");
        }
        //Alpha-Trimmed Filter

        // MixedNoise
        private void btnAddMixedNoise_Click(object sender, EventArgs e)
        {
            if (_imgOriginal == null) return;

            //Gaussian (var=200) + Impulse (5% salt, 5% pepper)
            _imgNoisy = ImageProcess.AddMixedNoise(_imgOriginal);

            picResult.Image = _imgNoisy;
            _imgNoisy.Save($"MixedNoise.jpg");
            MessageBox.Show("已加入混合雜訊 (高斯+椒鹽)，請接著按濾波按鈕。");
        }

        private void btnAlphaT1_Click(object sender, EventArgs e)
        {
            if (_imgNoisy == null) { MessageBox.Show("請先加入雜訊！"); return; }

            // T=1
            Bitmap result = ImageProcess.AlphaTrimmedMeanFilter(_imgNoisy, 1);
            result.Save($"AlphaTrimmedMeanFilter_1.jpg");
            picResult.Image = result;
        }

        private void btnAlphaT2_Click(object sender, EventArgs e)
        {
            if (_imgNoisy == null) { MessageBox.Show("請先加入雜訊！"); return; }

            // T=2
            Bitmap result = ImageProcess.AlphaTrimmedMeanFilter(_imgNoisy, 2);
            result.Save($"AlphaTrimmedMeanFilter_2.jpg");
            picResult.Image = result;
        }

        private void btnAlphaT4_Click(object sender, EventArgs e)
        {
            if (_imgNoisy == null) { MessageBox.Show("請先加入雜訊！"); return; }

            // T=4
            Bitmap result = ImageProcess.AlphaTrimmedMeanFilter(_imgNoisy, 4);
            result.Save($"AlphaTrimmedMeanFilter_4.jpg");
            picResult.Image = result;
        }

        private void btnSharpen3x3_Click(object sender, EventArgs e)
        {
            if (_imgOriginal == null) return;
            // 執行 High-Boost, Mask=3, A=2
            Bitmap result = ImageProcess.ApplyHighBoost(_imgOriginal, 3, 1.0f);
            picResult.Image = result;
            result.Save($"Sharpended3x3.jpg");
        }

        private void btnSharpen5x5_Click(object sender, EventArgs e)
        {
            if (_imgOriginal == null) return;
            // 執行 High-Boost, Mask=5, A=2
            Bitmap result = ImageProcess.ApplyHighBoost(_imgOriginal, 5, 1.0f);
            picResult.Image = result;
            result.Save($"Sharpended5x5.jpg");
        }

        private void btnSharpen7x7_Click(object sender, EventArgs e)
        {
            if (_imgOriginal == null) return;
            // 執行 High-Boost, Mask=7, A=2
            Bitmap result = ImageProcess.ApplyHighBoost(_imgOriginal, 7, 1.0f);
            picResult.Image = result;
            result.Save($"Sharpended7x7.jpg");
        }

        //Spatial High-Boost Filter
        //Mask=3x3, A=1.2, A=3
        private void btnBoostA12_Click(object sender, EventArgs e)
        {
            if (_imgOriginal == null) return;

            txtBoostA.Text = "1.0";

            Bitmap result = ImageProcess.ApplyHighBoost(_imgOriginal, 3, 1.0f);
            picResult.Image = result;
            result.Save($"HighBoost1.jpg");
        }

        private void btnBoostA30_Click(object sender, EventArgs e)
        {
            if (_imgOriginal == null) return;

            txtBoostA.Text = "3.0";

            // Mask 3x3, A = 3.0
            Bitmap result = ImageProcess.ApplyHighBoost(_imgOriginal, 3, 3.0f);
            picResult.Image = result;
            result.Save($"HighBoost3.jpg");
        }

        private void btnRunBoost_Click(object sender, EventArgs e)
        {
            if (_imgOriginal == null) return;

            float A;
            if (!float.TryParse(txtBoostA.Text, out A))
            {
                MessageBox.Show("請輸入正確的 A 值 (例如 1.5)");
                return;
            }

            Bitmap result = ImageProcess.ApplyHighBoost(_imgOriginal, 3, A);
            picResult.Image = result;
            result.Save($"HighBoostA_{A}.jpg");
        }
    }
}
