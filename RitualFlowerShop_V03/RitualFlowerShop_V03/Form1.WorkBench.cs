using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RitualFlowerShop_V03
{
    public partial class Form1
    {
        private void PicWorkbench_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int w = picWorkbench.Width, h = picWorkbench.Height;

            g.Clear(dimColorPenalty ? Color.FromArgb(36, 32, 30) : Color.FromArgb(46, 30, 22));
            for (int y = 0; y < h; y += 28)
                g.DrawLine(new Pen(Color.FromArgb(32, 20, 14), 2), 0, y, w, y);

            // Nếu là cuối ngày (Thương nhân tới): Không bày cây, chỉ hiển thị bàn đóng cửa đi ngủ
            if (currentPhase == DayPhase.MerchantEvening)
            {
                g.DrawString("Cửa tiệm đã vắng khách. Bấm vào Lão Thương Nhân bên cửa sổ để xem hàng, hoặc đóng cửa đi ngủ.",
                    new Font("Segoe UI", 9.5f, FontStyle.Italic), Brushes.Wheat, new RectangleF(45, 75, 510, 50));
                return;
            }

            // Khăn vải lót chậu
            Rectangle clothRect = new Rectangle(115, 42, 315, 215);
            g.FillRectangle(new SolidBrush(Color.FromArgb(118, 114, 110)), clothRect);
            g.DrawRectangle(new Pen(Color.FromArgb(75, 72, 68), 3), clothRect);

            if (selectedSlot >= 0 && selectedSlot < DailyShelfPlants.Count)
            {
                var p = DailyShelfPlants[selectedSlot].Def;
                bool showGrey = (debuffColorBlind && !tempPrismBoost) || dimColorPenalty;
                DrawDetailedPlant(g, p, 272, 180, showGrey);
                g.DrawString($"[Chậu #{selectedSlot + 1}]", new Font("Consolas", 9.5f, FontStyle.Bold), Brushes.Gold, 235, 12);
            }
            else
            {
                g.DrawString("(Chưa đặt chậu hoa lên bàn)", new Font("Consolas", 9f, FontStyle.Italic), Brushes.LightGray, 178, 140);
            }

            // Thẻ giấy ghi nhận cảm quan nằm phẳng ở đáy bàn (thay cho bong bóng thoại nhọn chỉ vào cây)
            Rectangle noteStripRect = new Rectangle(14, 272, 430, 82);
            g.FillRectangle(new SolidBrush(Color.FromArgb(234, 224, 200)), noteStripRect);
            g.DrawRectangle(new Pen(Color.FromArgb(95, 72, 48), 2), noteStripRect);
            g.DrawString("GHI NHẬN CẢM QUAN:", new Font("Consolas", 8f, FontStyle.Bold), Brushes.SaddleBrown, noteStripRect.X + 8, noteStripRect.Y + 5);
            g.DrawString(currentInspectNote, new Font("Segoe UI", 8.6f, FontStyle.Bold), new SolidBrush(Color.FromArgb(30, 22, 18)), new RectangleF(noteStripRect.X + 8, noteStripRect.Y + 22, noteStripRect.Width - 16, 54));
        }

    }
}
