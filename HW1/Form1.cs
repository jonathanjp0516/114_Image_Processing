using System;
using System.Drawing;
using System.Windows.Forms;
namespace HW1
{
    public partial class Form1 : Form
    {
        private Bitmap _imgSelf;
        private Bitmap _imgClassmate;
        private Rectangle _selectedROI;
        private bool _isSelecting = false;
        private Point _startPoint;
        public Form1()
        {
            InitializeComponent();
            _selectedROI = Rectangle.Empty;
        }

        private void btnLoadSelf_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                using (Bitmap raw = new Bitmap(ofd.FileName))
                {
                    Bitmap resized = ImageProcess.ResizeKeepAspect(raw, 168);
                    _imgSelf = ImageProcess.ToGrayscale(resized);
                    picOriginal.Image = _imgSelf;
                }

            }
        }

        private void btnRunBlend_Click(object sender, EventArgs e)
        {
            if (_imgSelf == null || _imgClassmate == null) return;

            float m = float.Parse(txtM.Text);
            Bitmap result = ImageProcess.BlendImages(_imgSelf, _imgClassmate, m);

            picResult.Image = result;
        }

        // 3.(ROI)
        private void picOriginal_MouseDown(object sender, MouseEventArgs e)
        {
            if (_imgSelf == null) return;
            _isSelecting = true;
            _startPoint = e.Location;
        }

        private void picOriginal_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isSelecting)
            {
                int x = Math.Min(_startPoint.X, e.X);
                int y = Math.Min(_startPoint.Y, e.Y);
                int w = Math.Abs(_startPoint.X - e.X);
                int h = Math.Abs(_startPoint.Y - e.Y);
                picOriginal.Refresh();
                using (Graphics g = picOriginal.CreateGraphics())
                {
                    g.DrawRectangle(Pens.Red, x, y, w, h);
                }
            }
        }

        private void picOriginal_MouseUp(object sender, MouseEventArgs e)
        {
            if (_isSelecting)
            {
                _isSelecting = false;
                int x = Math.Min(_startPoint.X, e.X);
                int y = Math.Min(_startPoint.Y, e.Y);
                int w = Math.Abs(_startPoint.X - e.X);
                int h = Math.Abs(_startPoint.Y - e.Y);

                if (w > 0 && h > 0)
                {
                    _selectedROI = new Rectangle(x, y, w, h);
                }
            }
        }

        // 4
        private void btnZoom_Click(object sender, EventArgs e)
        {
            if (_imgSelf == null) return;

            float k = float.Parse(txtK.Text);

            Bitmap sourceToScale;
            if (_selectedROI != Rectangle.Empty)
            {
                sourceToScale = _imgSelf.Clone(_selectedROI, _imgSelf.PixelFormat);
            }
            else
            {
                sourceToScale = _imgSelf;
            }

            Bitmap result = null;
            if (rbNearest.Checked)
            {
                result = ImageProcess.ZoomNearest(sourceToScale, k);
            }
            else
            {
                result = ImageProcess.ZoomBilinear(sourceToScale, k);
            }

            picResult.Image = result;
        }

        private void btnLoadClassmate_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                using (Bitmap raw = new Bitmap(ofd.FileName))
                {
                    Bitmap resized = ImageProcess.ResizeKeepAspect(raw, 168);

                    _imgSelf = ImageProcess.ToGrayscale(resized);
                    picClassmate.Image = _imgSelf;
                }
            }
        }

        private void picResult_Click(object sender, EventArgs e)
        {

        }

        private void picOriginal_Click(object sender, EventArgs e)
        {

        }

        private void btnRunBlend_Click_1(object sender, EventArgs e)
        {

        }
    }
}
