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
            Rectangle bookRect = new Rectangle(0, 0, w, h);

            if (!isBookOpen)
            {
                Rectangle cover;
                if (GameDatabase.TryGetBookOutside(out Image outsideImg))
                {
                    int pad = 6;
                    float scale = Math.Min((float)(w - pad * 2) / outsideImg.Width, (float)(h - pad * 2) / outsideImg.Height);
                    int drawW = Math.Max(1, (int)(outsideImg.Width * scale));
                    int drawH = Math.Max(1, (int)(outsideImg.Height * scale));
                    cover = new Rectangle((w - drawW) / 2, (h - drawH) / 2, drawW, drawH);

                    GameDatabase.DrawPixelImage(g, outsideImg, cover);
                }
                else
                {
                    cover = new Rectangle(155, 16, 366, 252);
                    using (SolidBrush leather = new SolidBrush(System.Drawing.Color.FromArgb(62, 34, 26)))
                        g.FillRectangle(leather, cover);
                    g.DrawRectangle(GdiCache.BorderGold25, cover);
                    g.DrawRectangle(GdiCache.BorderGold1, cover.X + 10, cover.Y + 10, cover.Width - 20, cover.Height - 20);
                }

                int textX = cover.X + (int)(cover.Width * 0.14f);
                int textW = Math.Max(60, (int)(cover.Width * 0.72f));
                int titleY = cover.Y + (int)(cover.Height * 0.35f);
                int subY = titleY + 26;

                using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                using (Font titleFont = new Font("Consolas", 10f, FontStyle.Bold))
                using (Font subFont = new Font("Segoe UI", 7.5f, FontStyle.Italic))
                {
                    g.DrawString("DƯỢC ĐIỂN BIÊN GIỚI", titleFont, Brushes.Gold, new RectangleF(textX, titleY, textW, 24), sf);
                    g.DrawString("Nhấp để mở sổ 12 loài hoa", subFont, Brushes.Wheat, new RectangleF(textX, subY, textW, 24), sf);
                }

                EndPerfMeasure();
                return;
            }

            int midX = w / 2;
            if (GameDatabase.TryGetBookInside(out Image insideImg))
            {
                // Overscan nhẹ để cắt phần viền tối thừa quanh mép ảnh sách mở
                Rectangle insideBleed = new Rectangle(-12, -8, w + 24, h + 16);
                GameDatabase.DrawPixelImage(g, insideImg, insideBleed);
            }
            else
            {
                g.FillRectangle(GdiCache.Parchment232, 12, 10, midX - 14, h - 22);
                g.FillRectangle(GdiCache.Parchment226, midX + 2, 10, midX - 14, h - 22);
                g.DrawRectangle(GdiCache.BookFramePen, 12, 10, w - 24, h - 22);
                g.DrawLine(GdiCache.BookFramePen, midX, 10, midX, h - 12);
            }

            if (bookSpread == 0)
            {
                g.DrawString("MỤC LỤC DƯỢC ĐIỂN", GdiCache.Consolas115Bold, GdiCache.InkDark, 36, 22);
                g.DrawString("DANH MỤC (TIẾP)", GdiCache.Consolas115Bold, GdiCache.InkDark, midX + 24, 22);

                for (int i = 0; i < 12; i++)
                {
                    bool isLeft = i < 6;
                    int row = i % 6;
                    int rx = isLeft ? 34 : midX + 22;
                    int ry = 56 + row * 29;
                    PlantDef p = AllEncyclopediaPlants[i];
                    string title = debuffLangVisual ? $"0{i + 1}. [Mực nhòe...]" : $"{i + 1:D2}. {p.Name}";
                    g.DrawString(title, GdiCache.Consolas95Bold, GdiCache.InkDark, rx, ry + 3);
                    g.DrawLine(GdiCache.DividerGold15, rx, ry + 23, rx + midX - 64, ry + 23);
                }

                g.DrawString(">> Trang 7: Ghi Chú Bút Lông & Thư Lưu Trữ", GdiCache.Consolas85Bold, Brushes.SaddleBrown, midX + 22, 228);
            }
            else if (bookSpread >= 1 && bookSpread <= 6)
            {
                int leftIdx = (bookSpread - 1) * 2;
                DrawEncyclopediaPage(g, AllEncyclopediaPlants[leftIdx], 34, 22, midX - 50);
                DrawEncyclopediaPage(g, AllEncyclopediaPlants[leftIdx + 1], midX + 18, 22, midX - 50);
            }
            else
            {
                g.DrawString("GHI CHÚ VĨNH VIỄN (BÚT LÔNG NGỖNG)", GdiCache.Consolas95Bold, GdiCache.InkDark, 34, 22);
                if (PermanentQuillNotes.Count == 0)
                {
                    g.DrawString("Chưa có ghi chú nào.\nDùng Bút Lông Ngỗng ở góc phải để chép mẹo tra cứu.", GdiCache.Segoe85Italic, Brushes.DimGray, 34, 54);
                }
                else
                {
                    for (int i = 0; i < Math.Min(PermanentQuillNotes.Count, 6); i++)
                        g.DrawString("• " + PermanentQuillNotes[i], GdiCache.Segoe85Regular, GdiCache.InkDark, new RectangleF(34, 50 + i * 32, midX - 54, 30));
                }

                g.DrawString("THƯ LƯU TRỮ TRÊN BÀN", GdiCache.Consolas95Bold, GdiCache.InkDark, midX + 24, 22);
                if (DeskLetters.Count == 0)
                {
                    g.DrawString("Chưa thu thập lá thư nào.", GdiCache.Segoe85Italic, Brushes.DimGray, midX + 24, 54);
                }
                else
                {
                    for (int i = 0; i < DeskLetters.Count; i++)
                    {
                        Rectangle lr = new Rectangle(midX + 24, 58 + i * 32, midX - 56, 26);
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