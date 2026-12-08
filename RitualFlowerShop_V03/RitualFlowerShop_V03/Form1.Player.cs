using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace RitualFlowerShop_V03
{
    public partial class Form1
    {

        // ================= VẼ KHUNG NGƯỜI CHƠI (Ăn mòn biến mất dần hình ảnh nhân vật chính) =================

        private void PicPlayerCard_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.FromArgb(26, 22, 28));

            g.DrawString("NGƯỜI CHƠI", new Font("Consolas", 10.5f, FontStyle.Bold), Brushes.Wheat, 86, 10);

            Rectangle portraitRect = new Rectangle(24, 38, 206, 223);
            Color bgMirror = Color.FromArgb(185, 180, 172);
            g.FillRectangle(new SolidBrush(bgMirror), portraitRect);

            // Vẽ hình ảnh nhân vật chính bị ăn mòn / xóa nhòa dần thành khoảng trống nền khi sai nghi lễ
            if (dailyMistakes < 3)
            {
                // Thân áo (bị ăn mòn khuyết mảng khi sai 1-2 lần)
                g.FillRectangle(new SolidBrush(Color.FromArgb(45, 40, 52)), 72, 165, 110, 96);
                if (dailyMistakes >= 1)
                {
                    // Khoảng trống nền ăn mòn vào vai áo
                    g.FillRectangle(new SolidBrush(bgMirror), 72, 165, 28, 45);
                    g.FillRectangle(new SolidBrush(bgMirror), 152, 195, 30, 66);
                }

                // Khuôn mặt
                g.FillRectangle(new SolidBrush(Color.FromArgb(228, 198, 172)), 92, 82, 70, 82);
                // Tóc
                g.FillRectangle(new SolidBrush(Color.FromArgb(30, 26, 28)), 88, 68, 78, 24);

                if (dailyMistakes == 0)
                {
                    // Nguyên vẹn: Đủ 2 mắt và miệng
                    g.FillRectangle(Brushes.Black, 106, 116, 8, 8);
                    g.FillRectangle(Brushes.Black, 140, 116, 8, 8);
                    g.FillRectangle(Brushes.Black, 118, 144, 18, 3);
                }
                else if (dailyMistakes == 1)
                {
                    // Sai 1 lần: Miệng và phần cằm dưới bị ăn mòn biến mất thành nền gương
                    g.FillRectangle(Brushes.Black, 106, 116, 8, 8);
                    g.FillRectangle(Brushes.Black, 140, 116, 8, 8);
                    g.FillRectangle(new SolidBrush(bgMirror), 92, 136, 70, 28);
                    g.FillRectangle(new SolidBrush(bgMirror), 135, 68, 32, 18);
                }
                else if (dailyMistakes == 2)
                {
                    // Sai 2 lần: Nửa khuôn mặt, mắt phải và tóc bị xóa rỗng hoàn toàn, chỉ còn lại một con mắt mờ
                    g.FillRectangle(new SolidBrush(bgMirror), 124, 68, 44, 96);
                    g.FillRectangle(new SolidBrush(bgMirror), 92, 134, 36, 30);
                    g.FillRectangle(new SolidBrush(Color.FromArgb(90, 85, 85)), 106, 116, 7, 7);
                }
            }
            else
            {
                // Sai 3 lần: Hình ảnh nhân vật chính biến mất hoàn toàn khỏi khung gương
                g.DrawString("...", new Font("Consolas", 14f, FontStyle.Italic), Brushes.DimGray, 112, 138);
            }

            g.DrawRectangle(new Pen(Color.FromArgb(120, 100, 80), 2), portraitRect);

            // Cột 4 ô vuông bên phải thể hiện các giác quan bị Thuế Nhận Thức tước đoạt
            List<string> activeDebuffs = new List<string>();
            if (debuffColorBlind) activeDebuffs.Add("MẮT");
            if (debuffNoSmell) activeDebuffs.Add("MŨI");
            if (debuffNoSound) activeDebuffs.Add("TAI");
            if (debuffNoTouch) activeDebuffs.Add("TAY");
            if (debuffLangVisual && activeDebuffs.Count < 4) activeDebuffs.Add("CHỮ");

            for (int i = 0; i < 4; i++)
            {
                Rectangle slotR = new Rectangle(248, 40 + i * 56, 46, 46);
                bool hasDebuff = (i < activeDebuffs.Count);
                g.FillRectangle(new SolidBrush(hasDebuff ? Color.FromArgb(200, 35, 45) : Color.FromArgb(38, 34, 42)), slotR);
                g.DrawRectangle(new Pen(hasDebuff ? Color.White : Color.DimGray, 2), slotR);

                if (hasDebuff)
                    g.DrawString(activeDebuffs[i], new Font("Consolas", 9f, FontStyle.Bold), Brushes.White, slotR.X + 8, slotR.Y + 15);
            }
        }

        private void PicPlayerCard_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.X >= 24 && e.X <= 230)
            {
                string selfStatus = dailyMistakes == 0 ? "Nhân dạng rõ nét trong gương."
                    : (dailyMistakes == 1 ? "Đường nét khuôn mặt bắt đầu bị ăn mòn biến mất..."
                    : "Hơn nửa khuôn mặt đã bị xóa rỗng — sắp đánh mất chính mình!");
                mainToolTip.SetToolTip(picPlayerCard, selfStatus);
            }
            else if (e.X >= 248 && e.X <= 294)
            {
                List<string> info = new List<string>();
                if (debuffColorBlind) info.Add("Mù Màu: Thị giác chỉ thấy màu xám.");
                if (debuffNoSmell) info.Add("Mất Khứu Giác: Nút [Ngửi] bị khóa.");
                if (debuffNoSound) info.Add("Ù Tai: Nút [Nghe] bị khóa.");
                if (debuffNoTouch) info.Add("Tê Tay: Nút [Chạm] bị khóa.");
                if (debuffLangVisual) info.Add("Mù Chữ Ngôn Ngữ: Mặt chữ trong Dược Điển bị nhòe.");
                mainToolTip.SetToolTip(picPlayerCard, info.Count > 0 ? string.Join("\n", info) : "Các giác quan đang nguyên vẹn");
            }
        }
    }
}
