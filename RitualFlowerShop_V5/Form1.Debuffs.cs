using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RitualFlowerShop_V5
{
    public partial class Form1
    {
        private void DrawDebuffIcon(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Debug.Write("p");

            // Khung vuông = 1/3 cạnh nhỏ nhất của form
            float size = Math.Min(ClientSize.Width, ClientSize.Height) / 3f;
            float left = (ClientSize.Width - size) / 2f;
            float top = (ClientSize.Height - size) / 2f;

            // Hệ tọa độ 0..100
            g.TranslateTransform(left, top);
            g.ScaleTransform(size / 100f, size / 100f);

            using (SolidBrush icB = new SolidBrush(Color.White))
            using (SolidBrush bookCover = new SolidBrush(Color.FromArgb(190, 145, 85)))
            using (SolidBrush bookPage = new SolidBrush(Color.FromArgb(238, 224, 192)))
            using (Pen slash = new Pen(Color.Red, 6))
            using (Pen whitePen = new Pen(Color.White, 3))
            using (Pen linePen = new Pen(Color.FromArgb(95, 70, 50), 2.5f))
            {
                string sense = (chosenSense ?? string.Empty).Trim().ToLowerInvariant();

                if (sense == "eye")
                {
                    g.DrawEllipse(whitePen, 3, 20, 94, 60);
                    g.FillEllipse(icB, 35, 35, 30, 30);
                    if (eyeDebuffLevel >= 2)
                    {
                        g.DrawLine(slash, 100, 0, 0, 100);
                    }
                }
                else if (sense == "smell")
                {
                    Point[] tri = { new Point(50, 0), new Point(0, 100), new Point(100, 100) };
                    g.FillPolygon(icB, tri);
                }
                else if (sense == "sound")
                {
                    g.DrawArc(whitePen, 20, 3, 60, 94, -90, 210);
                    g.FillEllipse(icB, 42, 42, 16, 16);
                }
                else if (sense == "touch")
                {
                    g.FillRectangle(icB, 0, 0, 100, 100);
                }
                else if (sense == "book" || sense == "language" || sense == "lang")
                {
                    // Bìa & trang sách trong không gian 0..100
                    g.FillRectangle(bookCover, 14, 10, 72, 80);
                    g.DrawRectangle(whitePen, 14, 10, 72, 80);

                    g.FillRectangle(bookPage, 25, 19, 54, 62);
                    g.DrawLine(whitePen, 25, 10, 25, 90); // Gáy sách

                    // Các nét chữ bị ăn mòn
                    for (int y = 31; y <= 69; y += 12)
                    {
                        int lineWidth = (y == 67) ? 26 : 38;
                        g.DrawLine(linePen, 33, y, 33 + lineWidth, y);
                    }
                }
                else
                {
                    g.ResetTransform();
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
            SetSaturation(0f);

            int maxtime = Math.Max(100, (int)(1000 * second));
            this.pnlDebuff.BringToFront();
            this.pnlDebuff.Invalidate();
            int current = 0;

            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
            timer.Interval = 100;
            timer.Tick += (sender, ev) =>
            {
                current += timer.Interval;
                this.pnlDebuff.Invalidate();
                if (current >= maxtime)
                {
                    timer.Stop();
                    timer.Dispose();
                    this.Enabled = true;
                    chosenSense = string.Empty;
                    this.pnlDebuff.Visible = false;
                    SetSaturation(1f);
                }
            };
            timer.Start();
        }
    }
}