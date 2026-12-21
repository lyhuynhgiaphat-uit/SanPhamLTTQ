using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace RitualFlowerShop_V5
{
    public class GameTextBox : TextBox
    {
        public GameTextBox()
        {
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            this.UpdateStyles();
        }
        private Bitmap _buffer;
        private float _saturation = 1f;

        public float Saturation
        {
            get => _saturation;
            set { _saturation = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (_saturation == 1)
            {
                base.OnPaint(e);
                return;
            }

            if (_buffer == null || _buffer.Width != Width || _buffer.Height != Height)
            {
                _buffer?.Dispose();
                _buffer = new Bitmap(Width, Height);
            }

            using (var g = Graphics.FromImage(_buffer))
            {
                g.Clear(BackColor);
                // Runs your existing Paint event handlers, but onto the buffer
                base.OnPaint(new PaintEventArgs(g, ClientRectangle));
            }

            using (var attrs = new ImageAttributes())
            {
                attrs.SetColorMatrix(MakeSaturationMatrix(_saturation));
                e.Graphics.DrawImage(_buffer, ClientRectangle,
                                     0, 0, _buffer.Width, _buffer.Height,
                                     GraphicsUnit.Pixel, attrs);
            }
        }

        private static ColorMatrix MakeSaturationMatrix(float s)
        {
            const float lr = 0.3086f, lg = 0.6094f, lb = 0.0820f;
            float sr = (1 - s) * lr, sg = (1 - s) * lg, sb = (1 - s) * lb;
            return new ColorMatrix(new float[][]
            {
            new float[] { sr + s, sr,     sr,     0, 0 },
            new float[] { sg,     sg + s, sg,     0, 0 },
            new float[] { sb,     sb,     sb + s, 0, 0 },
            new float[] { 0,      0,      0,      1, 0 },
            new float[] { 0,      0,      0,      0, 1 }
            });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _buffer?.Dispose();
            base.Dispose(disposing);
        }
    }   
}