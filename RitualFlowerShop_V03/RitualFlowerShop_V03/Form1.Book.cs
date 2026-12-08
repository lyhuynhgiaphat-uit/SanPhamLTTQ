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
        // ================= VẼ DƯỢC ĐIỂN & XẤP THƯ BÊN TRÁI CUỐN SÁCH =================

        private void PicBookCanvas_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int w = picBookCanvas.Width, h = picBookCanvas.Height;
            g.Clear(Color.FromArgb(34, 24, 18)); // Mặt bàn gỗ tối dưới sách
            tocHitboxes.Clear();
            deskLetterHitboxes.Clear();

            if (!isBookOpen)
            {
                // Khi sách đóng: Hiển thị các lá thư đã nhận xếp gọn ở bàn phía bên trái cuốn sách
                g.DrawString("THƯ ĐÃ NHẬN TRÊN BÀN:", new Font("Consolas", 9f, FontStyle.Bold), Brushes.Wheat, 18, 16);
                if (DeskLetters.Count == 0)
                {
                    g.DrawString("(Chưa có lá thư nào trên bàn)", new Font("Segoe UI", 8.5f, FontStyle.Italic), Brushes.Tan, 18, 42);
                }
                else
                {
                    for (int i = 0; i < DeskLetters.Count; i++)
                    {
                        var let = DeskLetters[i];
                        Rectangle letRect = new Rectangle(18, 42 + i * 56, 285, 46);
                        deskLetterHitboxes.Add((letRect, let));

                        g.FillRectangle(new SolidBrush(Color.FromArgb(228, 214, 182)), letRect);
                        g.DrawRectangle(new Pen(Color.SaddleBrown, 2), letRect);
                        g.DrawString(let.ShortLabel, new Font("Consolas", 9.5f, FontStyle.Bold), Brushes.DarkRed, letRect.X + 10, letRect.Y + 6);
                        g.DrawString("[Bấm để đọc lại]", new Font("Segoe UI", 8f, FontStyle.Italic), new SolidBrush(Color.FromArgb(60, 40, 25)), letRect.X + 10, letRect.Y + 25);
                    }
                }

                // Cuốn Dược Điển đóng nằm ở nửa bên phải
                Rectangle closedCover = new Rectangle(w / 2, 12, w / 2 - 20, h - 24);
                g.FillRectangle(new SolidBrush(Color.FromArgb(38, 22, 16)), closedCover.X - 14, closedCover.Y, 14, closedCover.Height);
                g.FillRectangle(new SolidBrush(Color.FromArgb(62, 36, 26)), closedCover);
                g.DrawRectangle(new Pen(Color.FromArgb(190, 150, 80), 4), closedCover);
                g.DrawRectangle(new Pen(Color.FromArgb(130, 95, 50), 2), closedCover.X + 10, closedCover.Y + 10, closedCover.Width - 20, closedCover.Height - 20);

                g.DrawString("DƯỢC ĐIỂN\nBỜ QUÊN LÃNG", new Font("Consolas", 14.5f, FontStyle.Bold), Brushes.Gold, closedCover.X + 42, 62);
                g.DrawString("[Bấm vào bìa sách để mở]", new Font("Segoe UI", 9.5f, FontStyle.Italic), Brushes.Wheat, closedCover.X + 58, 178);
                return;
            }

            // Khi sách mở: Hai trang sách xòe rộng phủ kín cả bên trái (che đi mấy lá thư)
            Rectangle leftPage = new Rectangle(12, 8, w / 2 - 14, h - 42);
            Rectangle rightPage = new Rectangle(w / 2 + 2, 8, w / 2 - 14, h - 42);

            g.FillRectangle(new SolidBrush(Color.FromArgb(232, 220, 194)), leftPage);
            g.FillRectangle(new SolidBrush(Color.FromArgb(226, 213, 186)), rightPage);
            g.DrawRectangle(new Pen(Color.FromArgb(85, 58, 38), 3), leftPage);
            g.DrawRectangle(new Pen(Color.FromArgb(85, 58, 38), 3), rightPage);

            if (bookSpread == 0)
            {
                g.DrawString("MỤC LỤC THẢO MỘC NGHI LỄ", new Font("Consolas", 10f, FontStyle.Bold), Brushes.SaddleBrown, leftPage.X + 14, 14);
                g.DrawLine(Pens.SaddleBrown, leftPage.X + 12, 34, leftPage.Right - 12, 34);

                for (int i = 0; i < AllEncyclopediaPlants.Count; i++)
                {
                    int targetSpread = (i / 2) + 1;
                    int pageNum = i + 1;
                    int colX = (i < 6) ? leftPage.X + 10 : leftPage.X + 166;
                    int rowY = 42 + (i % 6) * 30;
                    Rectangle r = new Rectangle(colX, rowY, 148, 25);
                    tocHitboxes.Add((r, targetSpread));

                    g.FillRectangle(new SolidBrush(Color.FromArgb(218, 204, 174)), r);
                    g.DrawRectangle(Pens.Tan, r);
                    string mark = AllEncyclopediaPlants[i].IsTextCorrupted ? " [!]" : "";
                    g.DrawString($"{i + 1}.{AllEncyclopediaPlants[i].Name.Replace("Hoa ", "")}{mark}", new Font("Segoe UI", 8f, FontStyle.Bold), AllEncyclopediaPlants[i].IsTextCorrupted ? Brushes.DarkRed : Brushes.Black, colX + 4, rowY + 4);
                    g.DrawString($"Tr.{pageNum}", new Font("Consolas", 7.5f), Brushes.SaddleBrown, r.Right - 32, rowY + 5);
                }

                int rx = rightPage.X + 14;
                g.DrawString("PHỤ LỤC GHI CHÚ TAY", new Font("Consolas", 10f, FontStyle.Bold), Brushes.SaddleBrown, rx, 14);
                g.DrawLine(Pens.SaddleBrown, rx, 34, rightPage.Right - 12, 34);

                Rectangle noteTocBox = new Rectangle(rx, 52, rightPage.Width - 28, 68);
                tocHitboxes.Add((noteTocBox, 7));
                g.FillRectangle(new SolidBrush(Color.FromArgb(212, 195, 160)), noteTocBox);
                g.DrawRectangle(new Pen(Color.DarkSlateBlue, 2), noteTocBox);
                g.DrawString("Lề Sổ Bút Lông Ngỗng (Tr.13–14)", new Font("Consolas", 9.5f, FontStyle.Bold), Brushes.DarkBlue, rx + 8, 62);
                g.DrawString($"Đã chép {PermanentQuillNotes.Count} dòng bất tử.", new Font("Segoe UI", 8.5f), Brushes.Black, rx + 8, 86);
                return;
            }

            if (bookSpread >= 1 && bookSpread <= 6)
            {
                int leftPlantIdx = (bookSpread - 1) * 2;
                int rightPlantIdx = leftPlantIdx + 1;

                DrawFullSinglePlantPage(g, AllEncyclopediaPlants[leftPlantIdx], leftPage, leftPlantIdx + 1);
                DrawFullSinglePlantPage(g, AllEncyclopediaPlants[rightPlantIdx], rightPage, rightPlantIdx + 1);
                return;
            }

            if (bookSpread == 7)
            {
                g.DrawString("LỀ SỔ GHI CHÚ BÚT LÔNG NGỖNG", new Font("Consolas", 9.5f, FontStyle.Bold), Brushes.DarkBlue, leftPage.X + 12, 14);
                g.DrawLine(Pens.DarkBlue, leftPage.X + 12, 34, leftPage.Right - 12, 34);

                string leftNotes = PermanentQuillNotes.Count == 0
                    ? "(Trang trống — dùng Bút Lông Ngỗng để chép ghi chú bất tử)"
                    : string.Join("\n\n", PermanentQuillNotes.Take(4));
                g.DrawString(leftNotes, new Font("Segoe UI", 8.8f, FontStyle.Bold), Brushes.DarkBlue, new RectangleF(leftPage.X + 12, 42, leftPage.Width - 24, leftPage.Height - 65));
                g.DrawString("Trang 13", new Font("Consolas", 8f), Brushes.SaddleBrown, leftPage.Right - 65, leftPage.Bottom - 18);

                int rx = rightPage.X + 12;
                g.DrawString("LỀ GHI CHÚ TIẾP THEO", new Font("Consolas", 9.5f, FontStyle.Bold), Brushes.DarkBlue, rx, 14);
                g.DrawLine(Pens.DarkBlue, rx, 34, rightPage.Right - 12, 34);

                if (PermanentQuillNotes.Count > 4)
                {
                    string rightNotes = string.Join("\n\n", PermanentQuillNotes.Skip(4));
                    g.DrawString(rightNotes, new Font("Segoe UI", 8.8f, FontStyle.Bold), Brushes.DarkBlue, new RectangleF(rx, 42, rightPage.Width - 24, rightPage.Height - 65));
                }
                g.DrawString("Trang 14", new Font("Consolas", 8f), Brushes.SaddleBrown, rightPage.Right - 65, rightPage.Bottom - 18);
            }
        }

        private void DrawFullSinglePlantPage(Graphics g, PlantDef p, Rectangle pageRect, int pageNumber)
        {
            int x = pageRect.X + 12;
            int w = pageRect.Width - 24;

            g.DrawString($"{pageNumber:D2}. {p.Name.ToUpper()}", new Font("Consolas", 10.5f, FontStyle.Bold), Brushes.DarkRed, x, 14);
            g.DrawLine(new Pen(Color.SaddleBrown, 1.5f), x, 34, pageRect.Right - 12, 34);

            if (p.IsTextCorrupted)
            {
                g.DrawString("CÔNG DỤNG:\n████████████████████████", new Font("Segoe UI", 8.8f, FontStyle.Bold), Brushes.Black, new RectangleF(x, 42, w, 45));
                g.FillRectangle(Brushes.Black, x, 95, w, 105);
                g.DrawString("VẾT MỰC ĐEN ĂN MÒN CHỮ!", new Font("Consolas", 8.5f, FontStyle.Bold), Brushes.White, new RectangleF(x + 10, 125, w - 20, 40));
            }
            else if (debuffLangVisual)
            {
                g.DrawString("C~ng d#ng: ??? ??? (Mặt chữ đang nhòe đi do Thuế Ngôn Ngữ...)", new Font("Segoe UI", 8.5f, FontStyle.Italic), Brushes.DimGray, new RectangleF(x, 45, w, 140));
            }
            else
            {
                g.DrawString($"Công dụng: {p.Purpose}", new Font("Segoe UI", 8.6f, FontStyle.Bold), Brushes.Black, new RectangleF(x, 40, w, 40));
                g.DrawLine(Pens.Tan, x, 82, pageRect.Right - 12, 82);

                string details =
                    $"[Xem] {p.LookDesc}\n\n" +
                    $"[Ngửi] {p.SmellDesc}\n\n" +
                    $"[Nghe] {p.SoundDesc}\n\n" +
                    $"[Chạm] {p.TouchDesc}";
                g.DrawString(details, new Font("Segoe UI", 8.1f), new SolidBrush(Color.FromArgb(35, 25, 20)), new RectangleF(x, 88, w, 128));
            }

            g.DrawString($"Trang {pageNumber}/14", new Font("Consolas", 8f), Brushes.SaddleBrown, pageRect.Right - 72, pageRect.Bottom - 18);
        }

        private void PicBookCanvas_MouseClick(object sender, MouseEventArgs e)
        {
            if (!isBookOpen)
            {
                // Bấm vào các lá thư xếp bên trái khi sách đóng -> Đọc lại thư
                foreach (var hit in deskLetterHitboxes)
                {
                    if (hit.Rect.Contains(e.Location))
                    {
                        MessageBox.Show(hit.Letter.Content, hit.Letter.Title);
                        return;
                    }
                }

                // Bấm vào bìa sách bên phải -> Mở sách (che phủ xấp thư bên trái)
                if (e.X >= picBookCanvas.Width / 2)
                {
                    isBookOpen = true;
                    bookSpread = 0;
                    UpdateBookButtons();
                    picBookCanvas.Invalidate();
                }
                return;
            }

            if (bookSpread == 0)
            {
                foreach (var hit in tocHitboxes)
                {
                    if (hit.Rect.Contains(e.Location))
                    {
                        bookSpread = hit.TargetSpread;
                        picBookCanvas.Invalidate();
                        break;
                    }
                }
            }
        }
    }
}
