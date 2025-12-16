using System;
using System.Drawing;
using System.Windows.Forms;
namespace HW1
{
    public partial class FormHW1 : Form
    {
        private Bitmap _imgSelf;
        private Bitmap _imgClassmate;
        private Rectangle _selectedROI;
        private bool _isSelecting = false;
        private Point _startPoint;


        public FormHW1()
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
                    Bitmap resized = ImageProcess.ResizeKeepAspect(raw, 256);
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
            string filename = $"Zoom_{m}x.jpg";
            result.Save(filename);
        }

        // 3.(ROI)
        private void picOriginal_MouseDown(object sender, MouseEventArgs e)
        {
            if (_imgSelf == null) return;
            _isSelecting = true;
            _startPoint = e.Location;
            _selectedROI = Rectangle.Empty; // 清除舊框
            picOriginal.Invalidate();       // 觸發重畫 (清除舊框視覺)
        }

        private void picOriginal_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isSelecting)
            {
                int x = Math.Min(_startPoint.X, e.X);
                int y = Math.Min(_startPoint.Y, e.Y);
                int w = Math.Abs(_startPoint.X - e.X);
                int h = Math.Abs(_startPoint.Y - e.Y);

                if (picOriginal.Image != null)
                {
                    // 確保 x, y 不小於 0
                    x = Math.Max(0, x);
                    y = Math.Max(0, y);
                    // 確保寬高不超出圖片邊界
                    w = Math.Min(w, picOriginal.Image.Width - x);
                    h = Math.Min(h, picOriginal.Image.Height - y);
                }

                _selectedROI = new Rectangle(x, y, w, h);
                picOriginal.Invalidate();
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

            string algo = rbNearest.Checked ? "Nearest" : "Bilinear";
            string filename = $"Zoom_{algo}_{k}x.jpg";
            result.Save(filename);
        }

        private void btnLoadClassmate_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                using (Bitmap raw = new Bitmap(ofd.FileName))
                {
                    Bitmap resized = ImageProcess.ResizeKeepAspect(raw, 256);

                    _imgClassmate = ImageProcess.ToGrayscale(resized);
                    picClassmate.Image = _imgClassmate;
                }
            }
        }

        private void picResult_Click(object sender, EventArgs e)
        {

        }

        private void picOriginal_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void picOriginal_Paint(object sender, PaintEventArgs e)
        {
            // 如果有選取範圍，且寬高大於0，就畫紅框
            if (_selectedROI != Rectangle.Empty && _selectedROI.Width > 0 && _selectedROI.Height > 0)
            {
                // 使用紅色，寬度 2 的筆
                using (Pen pen = new Pen(Color.Red, 2))
                {
                    // 畫在 PictureBox 上
                    e.Graphics.DrawRectangle(pen, _selectedROI);
                }
            }
        }

        private void rbNearest_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnResult_Click(object sender, EventArgs e)
        {
            
        }
    }
}
