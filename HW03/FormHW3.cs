using System;
using System.Drawing;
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
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                Bitmap raw = new Bitmap(ofd.FileName);
                _imgOriginal = ImageProcess.ToGrayscale(raw);
                picOriginal.Image = _imgOriginal;

                _imgNoisy = null;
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

            // result.Save($"Lowpass_{size}x{size}.jpg");
        }

        //Median Filter

        //Impulse 15%
        private void btnAddImpulseNoise_Click(object sender, EventArgs e)
        {
            if (_imgOriginal == null) return;

            // 15% noise 5% salt, 10% pepper
            _imgNoisy = ImageProcess.AddImpulseNoise(_imgOriginal, 0.05f, 0.10f);

            picResult.Image = _imgNoisy;
            MessageBox.Show("已加入 15% 椒鹽雜訊，請接著按濾波按鈕。");
        }

        private void btnMedian3x3_Click(object sender, EventArgs e)
        {
            if (_imgNoisy == null) { MessageBox.Show("請先加入雜訊！"); return; }

            Bitmap result = ImageProcess.MedianFilter(_imgNoisy, 3);
            picResult.Image = result;
        }

        private void btnMedian5x5_Click(object sender, EventArgs e)
        {
            if (_imgNoisy == null) { MessageBox.Show("請先加入雜訊！"); return; }

            Bitmap result = ImageProcess.MedianFilter(_imgNoisy, 5);
            picResult.Image = result;
        }
        //Alpha-Trimmed Filter

        // MixedNoise
        private void btnAddMixedNoise_Click(object sender, EventArgs e)
        {
            if (_imgOriginal == null) return;

            //Gaussian (var=200) + Impulse (5% salt, 5% pepper)
            _imgNoisy = ImageProcess.AddMixedNoise(_imgOriginal);

            picResult.Image = _imgNoisy;
            MessageBox.Show("已加入混合雜訊 (高斯+椒鹽)，請接著按濾波按鈕。");
        }

        private void btnAlphaT1_Click(object sender, EventArgs e)
        {
            if (_imgNoisy == null) { MessageBox.Show("請先加入雜訊！"); return; }

            // T=1
            Bitmap result = ImageProcess.AlphaTrimmedMeanFilter(_imgNoisy, 1);
            picResult.Image = result;
        }

        private void btnAlphaT2_Click(object sender, EventArgs e)
        {
            if (_imgNoisy == null) { MessageBox.Show("請先加入雜訊！"); return; }

            // T=2
            Bitmap result = ImageProcess.AlphaTrimmedMeanFilter(_imgNoisy, 2);
            picResult.Image = result;
        }

        private void btnAlphaT4_Click(object sender, EventArgs e)
        {
            if (_imgNoisy == null) { MessageBox.Show("請先加入雜訊！"); return; }

            // T=4
            Bitmap result = ImageProcess.AlphaTrimmedMeanFilter(_imgNoisy, 4);
            picResult.Image = result;
        }
    }
}
