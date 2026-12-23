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
                attrs.SetColorMatrix(ColorAdjustment.MakeSaturationMatrix(_saturation));
                e.Graphics.DrawImage(_buffer, ClientRectangle,
                                     0, 0, _buffer.Width, _buffer.Height,
                                     GraphicsUnit.Pixel, attrs);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _buffer?.Dispose();
            base.Dispose(disposing);
        }
    }   
}