using System;
using System.Drawing;
using System.Windows.Forms;

namespace RitualFlowerShop_V5
{
    partial class Form1
    {
        private void UpdateBookButtons()
        {
            btnBookPrev.Visible = isBookOpen && bookSpread > 0;
            btnBookToc.Visible = isBookOpen && bookSpread > 0;
            btnBookClose.Visible = isBookOpen;
            btnBookNext.Visible = isBookOpen && bookSpread < 7;
        }

        private void PicBookCanvas_MouseClick(object sender, MouseEventArgs e)
        {
            if (!isBookOpen)
            {
                SoundManager.PlayPageFlip();
                isBookOpen = true;
                bookSpread = 0;
                UpdateBookButtons();
                picBookCanvas.Invalidate();
                UpdateLiveDebugInfo(force: true);
                return;
            }

            int w = picBookCanvas.Width;
            int midX = w / 2;

            if (bookSpread == 0)
            {
                for (int i = 0; i < 12; i++)
                {
                    bool isLeft = i < 6;
                    int row = i % 6;
                    Rectangle rowRect = new Rectangle(isLeft ? 28 : midX + 20, 56 + row * 29, midX - 52, 25);
                    if (rowRect.Contains(e.Location))
                    {
                        SoundManager.PlayPageFlip();
                        bookSpread = (i / 2) + 1;
                        UpdateBookButtons();
                        picBookCanvas.Invalidate();
                        UpdateLiveDebugInfo(force: true);
                        return;
                    }
                }

                Rectangle noteShortcut = new Rectangle(midX + 20, 226, midX - 52, 22);
                if (noteShortcut.Contains(e.Location))
                {
                    SoundManager.PlayPageFlip();
                    bookSpread = 7;
                    UpdateBookButtons();
                    picBookCanvas.Invalidate();
                    UpdateLiveDebugInfo(force: true);
                }
            }
            else if (bookSpread == 7)
            {
                for (int i = 0; i < DeskLetters.Count; i++)
                {
                    Rectangle lr = new Rectangle(midX + 24, 58 + i * 32, midX - 54, 26);
                    if (lr.Contains(e.Location))
                    {
                        SoundManager.PlayPageFlip();
                        MessageBox.Show(DeskLetters[i].Content, DeskLetters[i].Title);
                        return;
                    }
                }
            }
        }

        private void PicBookCanvas_Paint(object sender, PaintEventArgs e)
        {
            BeginPerfMeasure();
            Graphics g = e.Graphics;
            SetupHighQualityGraphics(g);
            int w = picBookCanvas.Width, h = picBookCanvas.Height;

            if (!isBookOpen)
            {
                Rectangle cover = new Rectangle(155, 16, 366, 252);
                using (SolidBrush leather = new SolidBrush(System.Drawing.Color.FromArgb(62, 34, 26)))
                    g.FillRectangle(leather, cover);
                g.DrawRectangle(GdiCache.BorderGold25, cover);
                g.DrawRectangle(GdiCache.BorderGold1, cover.X + 10, cover.Y + 10, cover.Width - 20, cover.Height - 20);
                g.DrawString("DƯỢC ĐIỂN BIÊN GIỚI", GdiCache.Consolas14Bold, Brushes.Gold, 225, 92);
                g.DrawString("Nhấp chuột để mở sổ tra cứu 12 loài hoa", GdiCache.Segoe95Italic, Brushes.Wheat, 215, 134);
                EndPerfMeasure();
                return;
            }

            int midX = w / 2;
            g.FillRectangle(GdiCache.Parchment232, 12, 10, midX - 14, h - 22);
            g.FillRectangle(GdiCache.Parchment226, midX + 2, 10, midX - 14, h - 22);
            g.DrawRectangle(GdiCache.BookFramePen, 12, 10, w - 24, h - 22);
            g.DrawLine(GdiCache.BookFramePen, midX, 10, midX, h - 12);

            if (bookSpread == 0)
            {
                g.DrawString("MỤC LỤC DƯỢC ĐIỂN", GdiCache.Consolas115Bold, GdiCache.InkDark, 32, 22);
                g.DrawString("DANH MỤC (TIẾP)", GdiCache.Consolas115Bold, GdiCache.InkDark, midX + 24, 22);

                for (int i = 0; i < 12; i++)
                {
                    bool isLeft = i < 6;
                    int row = i % 6;
                    int rx = isLeft ? 28 : midX + 20;
                    int ry = 56 + row * 29;
                    var p = AllEncyclopediaPlants[i];
                    string title = debuffLangVisual ? $"0{i + 1}. [Mực nhòe...]" : $"{i + 1:D2}. {p.Name}";
                    g.DrawString(title, GdiCache.Consolas95Bold, GdiCache.InkDark, rx, ry + 3);
                    g.DrawLine(GdiCache.DividerGold15, rx, ry + 23, rx + midX - 58, ry + 23);
                }

                g.DrawString(">> Trang 7: Ghi Chú Bút Lông & Thư Lưu Trữ", GdiCache.Consolas85Bold, Brushes.SaddleBrown, midX + 20, 228);
            }
            else if (bookSpread >= 1 && bookSpread <= 6)
            {
                int leftIdx = (bookSpread - 1) * 2;
                DrawEncyclopediaPage(g, AllEncyclopediaPlants[leftIdx], 24, 20, midX - 36);
                DrawEncyclopediaPage(g, AllEncyclopediaPlants[leftIdx + 1], midX + 14, 20, midX - 36);
            }
            else
            {
                g.DrawString("GHI CHÚ VĨNH VIỄN (BÚT LÔNG NGỖNG)", GdiCache.Consolas95Bold, GdiCache.InkDark, 24, 20);
                if (PermanentQuillNotes.Count == 0)
                {
                    g.DrawString("Chưa có ghi chú nào.\nDùng Bút Lông Ngỗng ở góc phải để chép mẹo tra cứu.", GdiCache.Segoe85Italic, Brushes.DimGray, 24, 52);
                }
                else
                {
                    for (int i = 0; i < Math.Min(PermanentQuillNotes.Count, 6); i++)
                        g.DrawString("• " + PermanentQuillNotes[i], GdiCache.Segoe85Regular, GdiCache.InkDark, new RectangleF(24, 48 + i * 32, midX - 42, 30));
                }

                g.DrawString("THƯ LƯU TRỮ TRÊN BÀN", GdiCache.Consolas95Bold, GdiCache.InkDark, midX + 24, 20);
                if (DeskLetters.Count == 0)
                {
                    g.DrawString("Chưa thu thập lá thư nào.", GdiCache.Segoe85Italic, Brushes.DimGray, midX + 24, 52);
                }
                else
                {
                    for (int i = 0; i < DeskLetters.Count; i++)
                    {
                        Rectangle lr = new Rectangle(midX + 24, 56 + i * 32, midX - 54, 26);
                        g.FillRectangle(GdiCache.NotePaper, lr);
                        g.DrawRectangle(GdiCache.BorderGold1, lr);
                        g.DrawString($"[Đọc] {DeskLetters[i].Title}", GdiCache.Consolas85Bold, Brushes.SaddleBrown, lr.X + 8, lr.Y + 5);
                    }
                }
            }

            EndPerfMeasure();
        }

        private void DrawEncyclopediaPage(Graphics g, PlantDef p, int x, int y, int width)
        {
            if (p.IsTextCorrupted || debuffLangVisual)
            {
                g.DrawString(p.Name, GdiCache.Consolas105Bold, GdiCache.InkDark, x, y);
                using (SolidBrush inkBlot = new SolidBrush(System.Drawing.Color.FromArgb(225, 22, 18, 24)))
                    g.FillEllipse(inkBlot, x + 10, y + 34, width - 25, 165);
                g.DrawString("[Vệt mực đen trào ngược che kín trang giấy.\nDùng Giấy Thấm Mực Cổ để làm sạch]", GdiCache.Segoe85Italic, Brushes.Wheat, new RectangleF(x + 22, y + 85, width - 45, 70));
                return;
            }

            g.DrawString(p.Name, GdiCache.Consolas105Bold, Brushes.DarkRed, x, y);
            g.DrawLine(GdiCache.DividerGold15, x, y + 22, x + width, y + 22);

            string body =
                $"• Công dụng: {p.Purpose}\n" +
                $"• Hình dáng: {p.LookDesc}\n" +
                $"• Mùi hương: {p.SmellDesc}\n" +
                $"• Âm thanh: {p.SoundDesc}\n" +
                $"• Xúc giác: {p.TouchDesc}";

            g.DrawString(body, GdiCache.Segoe81Regular, GdiCache.InkDark, new RectangleF(x, y + 28, width, 192));
        }
    }
}