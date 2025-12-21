using System;
using System.Drawing;
using System.Windows.Forms;

namespace HW02
{
    public partial class FormHW2 : Form
    {
        private Bitmap _imgOriginal;
        int picnum = 0;

        public FormHW2()
        {
            InitializeComponent();
        }

        // 1.Load Image
        private void btnLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                using (Bitmap raw = new Bitmap(ofd.FileName))
                {
                    Bitmap resized = ImageProcess.ResizeKeepAspect(raw, 512);

                    //_imgOriginal = ImageProcess.ToGrayscale(resized);
                    _imgOriginal = new Bitmap(resized);
                }

                picOriginal.Image = _imgOriginal;
                picResult.Image = null;
            }
        }

        // 2.HE (Global)
        private void btnGlobalHE_Click(object sender, EventArgs e)
        {
            if (_imgOriginal == null)
            {
                MessageBox.Show("請先載入圖片！");
                return;
            }

            Bitmap result = ImageProcess.GlobalHE(_imgOriginal);
            picResult.Image = result;
            string algo = "GHE";
            string filename = $"{algo}{picnum}.jpg";
            result.Save(filename);
            picnum++;
        }

        // 3.HE (Local)
        private void btnLocalHE_Click(object sender, EventArgs e)
        {
            if (_imgOriginal == null)
            {
                MessageBox.Show("請先載入圖片！");
                return;
            }

            int winSize;
            if (!int.TryParse(txtWindowSize.Text, out winSize))
            {
                MessageBox.Show("視窗大小請輸入數字！");
                return;
            }

            if (winSize % 2 == 0)
            {
                MessageBox.Show("視窗大小必須是奇數 (例如 7, 15, 25)！");
                return;
            }

            this.Text = "運算中... (請稍候)";
            this.Cursor = Cursors.WaitCursor;
            Application.DoEvents();

            System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
            sw.Start();

            Bitmap midLayer = ImageProcess.ToGrayscale(_imgOriginal);
            Bitmap result = ImageProcess.LocalHE(midLayer, winSize);
            string algo = "LHE";
            string filename = $"{algo}{picnum}_{winSize}.jpg";
            result.Save(filename);
            picnum++;

            sw.Stop();
            this.Cursor = Cursors.Default;
            this.Text = $"運算完成！耗時: {sw.ElapsedMilliseconds} ms";

            picResult.Image = result;
        }

        private void btnToGreyScale_Click(object sender, EventArgs e)
        {
            if (_imgOriginal == null)
            {
                MessageBox.Show("請先載入圖片！");
                return;
            }

            Bitmap result = ImageProcess.ToGrayscale(_imgOriginal);
            picBK.Image = result;

            string algo = "greyed";
            string filename = $"{algo}{picnum}.jpg";
            result.Save(filename);
            picnum++;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            
        }
    }
}
