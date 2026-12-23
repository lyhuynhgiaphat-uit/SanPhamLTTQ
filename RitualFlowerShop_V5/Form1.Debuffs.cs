using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace RitualFlowerShop_V5
{
    public partial  class Form1
    {

        private void DrawDebuffIcon(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Debug.Write("p");

            // Box = one third of the smaller screen dimension, kept square
            float size = Math.Min(ClientSize.Width, ClientSize.Height) / 3f;
            float left = (ClientSize.Width - size) / 2f;
            float top = (ClientSize.Height - size) / 2f;

            // Everything below is drawn in a 0..100 coordinate space
            g.TranslateTransform(left, top);
            g.ScaleTransform(size / 100f, size / 100f);

            using (SolidBrush icB = new SolidBrush(System.Drawing.Color.White))
            using (Pen slash = new Pen(System.Drawing.Color.White, 6))    // width is in design units, so it scales too
            using (Pen whitePen = new Pen(System.Drawing.Color.White, 3))
            {
                if (chosenSense == "eye")
                {
                    g.DrawEllipse(whitePen, 3, 20, 94, 60);           
                    g.FillEllipse(icB, 35, 35, 30, 30);
                    if (eyeDebuffLevel == 2)
                    {
                        g.DrawLine(slash, 100, 0, 0, 100);
                    }
                }
                else if (chosenSense == "smell")
                {
                    Point[] tri = { new Point(50, 0), new Point(0, 100), new Point(100, 100) };
                    g.FillPolygon(icB, tri);
                }
                else if (chosenSense == "sound")
                {
                    g.DrawArc(whitePen, 20, 3, 60, 94, -90, 210);
                    g.FillEllipse(icB, 42, 42, 16, 16);
                }
                else if (chosenSense == "touch")
                {
                    g.FillRectangle(icB, 0, 0, 100, 100);
                }
                else
                {
                    return;
                }

                g.DrawLine(slash, 0, 0, 100, 100);           
            }

            g.ResetTransform();
        }

                
        private void DebuffPopUp(float second)
        {
            this.Enabled = false;
            this.pnlDebuff.Visible = true;
            SetSaturation(0);
            int maxtime = (int) (1000 * second);
            this.pnlDebuff.BringToFront();
            int current = 0;

            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
            timer.Interval = 100;
            timer.Tick += (sender, ev) => { current += timer.Interval; this.pnlDebuff.Invalidate();
                if (current >= maxtime)
                {
                    timer.Stop();
                    this.Enabled = true;
                    chosenSense = string.Empty;
                    this.pnlDebuff.Visible = false;
                    SetSaturation(1);
                }
            };
            timer.Start();
           
        }
    }
}
