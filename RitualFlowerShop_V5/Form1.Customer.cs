using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace RitualFlowerShop_V5
{
    partial class Form1
    {
        private Rectangle rectCustomerHoverZone = new Rectangle(175, 85, 200, 155);
        private bool isHoveringCustomer = false;
        private bool day3GiftOpened = false;

        private void StartCustomerPhase()
        {
            if (!isSessionActive) return;

            btnSkipPrep.Visible = false;
            if (customerIndex >= DailyCustomers.Count)
            {
                EnterMerchantEvening();
                return;
            }

            foreach (var it in SubItems)
            {
                if (it.CooldownMax > 0 && it.CurrentCooldown > 0)
                    it.CurrentCooldown--;
            }
            RefreshItemButtons();

            tempPrismBoost = tempSmellBoost = tempSoundBoost = tempOilBoost = false;

            currentPhase = DayPhase.CustomerWaiting;
            timeLeft = 150;
            btnPackageAction.Enabled = true;
            btnPackageAction.Text = "ĐÓNG\nGÓI";
            UpdateWorkbenchControlsVisibility();
            InvalidateAllGameplayCanvases();
            SoundManager.PlayCustomer();
            UpdateLiveDebugInfo(force: true);
        }

        private void BtnDoorLetter_Click(object sender, EventArgs e)
        {
            SoundManager.PlayPageFlip();
            if (currentDay == 1)
            {
                string title = "Lá Thư Của Chủ Tiệm Cũ (Đêm 1)";
                string content =
                    "Gửi người trông tiệm mới,\n\n" +
                    "Tôi phải lên vùng biên giới gấp trong 3 ngày. Cậu chỉ cần mở cửa đón khách vào mỗi đêm và chọn đúng chậu hoa trong tủ kính.\n\n" +
                    "Hãy nhớ kỹ quy tắc: Đừng bao giờ gọi thẳng tên cây hay đoán mò trước mặt khách. Mở cuốn Dược Điển dưới bàn, đối chiếu kỹ HÌNH DÁNG, MÙI HƯƠNG, ÂM THANH và XÚC GIÁC của từng chậu hoa rồi mới đóng gói.\n\n" +
                    "Nếu làm sai nghi thức, sương đêm ngoài kia sẽ lấy đi một phần giác quan của cậu.";

                SaveLetterToDesk("Thư Đêm 1", title, content);
                MessageBox.Show(content + "\n\n(Lá thư đã được cất vào mục Thư Lưu Trữ ở trang cuối Dược Điển)", title);
                btnDoorLetter.Visible = false;
                AutoSaveGame();
            }
            else if (currentDay == 2)
            {
                string title = "Mảnh Giấy Nhắn Đêm 2 — Về Kẻ Buôn Dạo";
                string content =
                    "Đêm qua chắc cậu đã gặp Lão Thương Nhân rồi. Hắn mang theo những món đồ cũ kỹ từ vùng sương mù — đắt đỏ nhưng hữu dụng khi giác quan của cậu bắt đầu suy yếu.\n\n" +
                    "Cẩn thận với chiếc Chuông Gió Đồng Thau của hắn: tiếng chuông ép khách nói thẳng tên loài hoa, nhưng mỗi lần rung chuông sẽ rút cạn sắc màu quanh tiệm.\n\n" +
                    "Đêm nay sương dày hơn, lời khách nói đôi khi sẽ bị đứt quãng. Hãy quan sát kỹ dáng vẻ và vật họ mang theo bên mình.";

                SaveLetterToDesk("Thư Đêm 2", title, content);
                MessageBox.Show(content + "\n\n(Mảnh giấy đã được cất vào mục Thư Lưu Trữ ở trang cuối Dược Điển)", title);
                btnDoorLetter.Visible = false;
                AutoSaveGame();
            }
            else if (currentDay == 3 && !day3GiftOpened)
            {
                day3GiftOpened = true;
                var oil = SubItems.First(x => x.Id == "MedicatedOil");
                oil.IsOwned = true;
                oil.StockCount += 1;
                RefreshItemButtons();

                string title = "Hộp Quà Nhỏ & Thư Đêm 3";
                string content =
                    "Chỉ còn đêm nay nữa thôi là tôi quay về tiệm.\n\n" +
                    "Tôi để lại cho cậu một lọ Dầu Gió Thảo Mộc phòng khi đầu ngón tay tê cóng vì sương đêm. Hãy giữ vững tỉnh táo cho tới bình minh nhé.\n\n" +
                    "[Nhận được: +1 Dầu Gió Thảo Mộc]";

                SaveLetterToDesk("Thư Đêm 3", title, content);
                MessageBox.Show(content + "\n\n(Lá thư đã được cất vào mục Thư Lưu Trữ ở trang cuối Dược Điển)", title);
                btnDoorLetter.Visible = false;
                AutoSaveGame();
            }
        }

        private void SaveLetterToDesk(string shortLabel, string title, string content)
        {
            if (!DeskLetters.Any(x => x.Title == title))
                DeskLetters.Add(new SavedLetter { ShortLabel = shortLabel, Title = title, Content = content });
        }

        private void PicCustomerWindow_MouseMove(object sender, MouseEventArgs e)
        {
            bool canInspectCust = (currentPhase == DayPhase.CustomerWaiting || currentPhase == DayPhase.Testing5Sec) && customerIndex < DailyCustomers.Count;
            bool nowHover = canInspectCust && rectCustomerHoverZone.Contains(e.Location);
            if (nowHover != isHoveringCustomer)
            {
                isHoveringCustomer = nowHover;
                picCustomerWindow.Cursor = nowHover ? Cursors.Hand : Cursors.Default;
                picCustomerWindow.Invalidate();
            }
        }

        private void PicCustomerWindow_MouseClick(object sender, MouseEventArgs e)
        {
            if (isHoveringCustomer && (currentPhase == DayPhase.CustomerWaiting || currentPhase == DayPhase.Testing5Sec) && customerIndex < DailyCustomers.Count)
            {
                var c = DailyCustomers[customerIndex];
                MessageBox.Show(
                    $"Khách: {c.Name}\n\n" +
                    $"• Trạng thái quan sát được: {c.InspectStatus}\n" +
                    $"• Vật mang theo bên mình: {c.CarriedItem}",
                    "Quan Sát Vị Khách Qua Khung Cửa");
            }
        }

        private void PicCustomerWindow_Paint(object sender, PaintEventArgs e)
        {
            BeginPerfMeasure();
            Graphics g = e.Graphics;
            SetupHighQualityGraphics(g);
            int w = picCustomerWindow.Width, h = picCustomerWindow.Height;

            Color skyTop = dimColorPenalty ? Color.FromArgb(20, 20, 24) : Color.FromArgb(16, 20, 32);
            Color skyBot = dimColorPenalty ? Color.FromArgb(30, 30, 34) : Color.FromArgb(28, 34, 48);
            using (LinearGradientBrush skyBrush = new LinearGradientBrush(new Rectangle(0, 0, w, h), skyTop, skyBot, LinearGradientMode.Vertical))
                g.FillRectangle(skyBrush, 0, 0, w, h);

            using (SolidBrush mistBrush = new SolidBrush(Color.FromArgb(26, 195, 205, 220)))
            {
                g.FillEllipse(mistBrush, 30, 40, 14, 14);
                g.FillEllipse(mistBrush, 460, 75, 18, 18);
                g.FillEllipse(mistBrush, 110, 180, 12, 12);
                g.FillEllipse(mistBrush, 410, 160, 16, 16);
            }

            int counterTopY = h - 142;

            g.DrawLine(GdiCache.WoodMullionPen, w / 2, 0, w / 2, counterTopY);
            g.DrawLine(GdiCache.WoodMullionPen, 0, 128, w, 128);

            if (currentPhase == DayPhase.MerchantEvening)
            {
                DrawCharacterSilhouette(g, w / 2, 166, Color.FromArgb(72, 54, 42), true);
                DrawShopCounterDesk(g, w, h, counterTopY);

                Rectangle speech = new Rectangle(18, h - 112, w - 36, 98);
                g.FillRectangle(GdiCache.MerchantSpeechFill, speech);
                g.DrawRectangle(GdiCache.BorderGold25, speech);
                g.DrawString("LÃO THƯƠNG NHÂN ĐÊM KHUYA", GdiCache.Consolas95Bold, Brushes.DarkGoldenrod, speech.X + 12, speech.Y + 8);
                g.DrawString("\"Đêm sương biên giới bào mòn giác quan nhanh lắm, cậu trẻ à... Hãy chọn lấy thứ giúp cậu giữ trọn ký ức và đôi mắt sáng.\"", GdiCache.Segoe9Regular, GdiCache.InkDark, new RectangleF(speech.X + 12, speech.Y + 30, speech.Width - 24, 60));
            }
            else if ((currentPhase == DayPhase.CustomerWaiting || currentPhase == DayPhase.Testing5Sec) && customerIndex < DailyCustomers.Count)
            {
                var c = DailyCustomers[customerIndex];
                Color coat = dimColorPenalty ? Color.FromArgb(75, 75, 78) : c.CoatColor;
                DrawCharacterSilhouette(g, w / 2, 166, coat, false);
                DrawShopCounterDesk(g, w, h, counterTopY);

                // Vẽ đồng hồ tròn đếm ngược rút dần theo chiều kim đồng hồ trên đầu khách
                if (currentPhase == DayPhase.CustomerWaiting)
                {
                    DrawCustomerRadialTimer(g, w / 2, 42, 46);
                }

                if (isHoveringCustomer)
                {
                    using (Pen hoverPen = new Pen(Color.FromArgb(160, 215, 185, 110), 1.5f) { DashStyle = DashStyle.Dash })
                        g.DrawRectangle(hoverPen, rectCustomerHoverZone);
                    g.DrawString("[Click để quan sát dáng vẻ khách]", GdiCache.Consolas8Bold, Brushes.Gold, w / 2 - 102, 72);
                }

                Rectangle speech = new Rectangle(18, h - 116, w - 36, 102);
                g.FillRectangle(GdiCache.SpeechFill, speech);
                g.DrawRectangle(GdiCache.BorderGold25, speech);
                g.DrawString($"{c.Name.ToUpper()}", GdiCache.Consolas95Bold, Brushes.SaddleBrown, speech.X + 12, speech.Y + 7);

                string dlg = currentPhase == DayPhase.Testing5Sec
                    ? $"\"Đợi tôi một lát... để tôi thử đặt chậu {pendingChosenPlant?.Name} này trước ngọn nến...\""
                    : (c.IsDialogueRestored ? c.RestoredChimeDialogue : (c.IsDialogueCorrupted ? c.CorruptedDialogue : c.FullDialogue));

                g.DrawString(dlg, GdiCache.Segoe88Bold, GdiCache.InkDark, new RectangleF(speech.X + 12, speech.Y + 27, speech.Width - 24, 68));
            }
            else
            {
                DrawShopCounterDesk(g, w, h, counterTopY);
                g.DrawString("Ngoài khung cửa chỉ có màn sương biên giới tĩnh lặng...", GdiCache.Segoe95Italic, Brushes.LightSlateGray, 115, 155);
            }

            EndPerfMeasure();
        }

        private void DrawCustomerRadialTimer(Graphics g, int centerX, int centerY, int diameter)
        {
            const float MAX_WAIT = 150f;
            float ratio = Math.Max(0f, Math.Min(1f, timeLeft / MAX_WAIT));
            float sweepAngle = 360f * ratio;
            float startAngle = -90f + (360f - sweepAngle);

            Rectangle rect = new Rectangle(centerX - diameter / 2, centerY - diameter / 2, diameter, diameter);

            using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(165, 18, 16, 22)))
                g.FillEllipse(bgBrush, rect);

            Color pieColor = timeLeft > 60 ? Color.FromArgb(220, 212, 168, 78)
                           : (timeLeft > 30 ? Color.FromArgb(230, 230, 130, 50)
                                            : Color.FromArgb(240, 215, 55, 55));

            if (sweepAngle > 0.5f)
            {
                using (SolidBrush pieBrush = new SolidBrush(pieColor))
                    g.FillPie(pieBrush, rect, startAngle, sweepAngle);
            }

            using (Pen rimPen = new Pen(Color.FromArgb(220, 185, 135, 70), 2f))
                g.DrawEllipse(rimPen, rect);

            string secText = $"{timeLeft}s";
            SizeF sz = g.MeasureString(secText, GdiCache.Consolas8Bold);
            g.DrawString(secText, GdiCache.Consolas8Bold, Brushes.White,
                centerX - sz.Width / 2f, centerY - sz.Height / 2f);
        }

        private void DrawShopCounterDesk(Graphics g, int w, int h, int topY)
        {
            Point[] deskTopPts =
            {
                new Point(0, topY),
                new Point(w, topY),
                new Point(w, topY + 14),
                new Point(0, topY + 14)
            };
            Color topWood = dimColorPenalty ? Color.FromArgb(52, 48, 46) : Color.FromArgb(86, 56, 36);
            using (SolidBrush topBrush = new SolidBrush(topWood))
                g.FillPolygon(topBrush, deskTopPts);

            Rectangle frontRect = new Rectangle(0, topY + 14, w, h - (topY + 14));
            Color bodyTop = dimColorPenalty ? Color.FromArgb(36, 34, 32) : Color.FromArgb(54, 34, 22);
            Color bodyBot = dimColorPenalty ? Color.FromArgb(22, 20, 20) : Color.FromArgb(30, 18, 12);
            using (LinearGradientBrush bodyBrush = new LinearGradientBrush(frontRect, bodyTop, bodyBot, LinearGradientMode.Vertical))
                g.FillRectangle(bodyBrush, frontRect);

            g.DrawLine(GdiCache.SillEdgePen, 0, topY, w, topY);
            using (Pen trimPen = new Pen(dimColorPenalty ? Color.Gray : Color.FromArgb(148, 112, 64), 2f))
                g.DrawLine(trimPen, 0, topY + 14, w, topY + 14);

            int candleX = 62;
            int candleBaseY = topY + 7;

            if (!dimColorPenalty)
            {
                using (GraphicsPath halo = new GraphicsPath())
                {
                    halo.AddEllipse(candleX - 34, candleBaseY - 46, 68, 60);
                    using (PathGradientBrush pgb = new PathGradientBrush(halo))
                    {
                        pgb.CenterColor = Color.FromArgb(55, 255, 195, 95);
                        pgb.SurroundColors = new[] { Color.FromArgb(0, 255, 195, 95) };
                        g.FillPath(pgb, halo);
                    }
                }
            }

            g.FillEllipse(Brushes.DarkGoldenrod, candleX - 13, candleBaseY - 3, 26, 6);
            g.DrawEllipse(Pens.Black, candleX - 13, candleBaseY - 3, 26, 6);

            using (SolidBrush waxBrush = new SolidBrush(dimColorPenalty ? Color.LightGray : Color.FromArgb(238, 226, 198)))
                g.FillRectangle(waxBrush, candleX - 4, candleBaseY - 19, 8, 17);
            g.DrawRectangle(Pens.Black, candleX - 4, candleBaseY - 19, 8, 17);

            Point[] flame =
            {
                new Point(candleX, candleBaseY - 29),
                new Point(candleX - 4, candleBaseY - 21),
                new Point(candleX, candleBaseY - 19),
                new Point(candleX + 4, candleBaseY - 21)
            };
            g.FillPolygon(dimColorPenalty ? Brushes.Silver : Brushes.Orange, flame);
            g.FillEllipse(dimColorPenalty ? Brushes.White : Brushes.Yellow, candleX - 2, candleBaseY - 26, 4, 5);
        }

        private void DrawCharacterSilhouette(Graphics g, int cx, int cy, Color coatColor, bool isMerchant)
        {
            using (SolidBrush coatBrush = new SolidBrush(coatColor))
                g.FillPie(coatBrush, cx - 76, cy - 12, 152, 165, 180, 180);

            using (SolidBrush faceBrush = new SolidBrush(dimColorPenalty ? Color.FromArgb(165, 162, 158) : Color.FromArgb(216, 192, 168)))
                g.FillEllipse(faceBrush, cx - 28, cy - 68, 56, 64);

            g.FillEllipse(Brushes.Black, cx - 12, cy - 42, 6, 6);
            g.FillEllipse(Brushes.Black, cx + 6, cy - 42, 6, 6);

            if (isMerchant)
            {
                Point[] hat = { new Point(cx - 48, cy - 58), new Point(cx + 48, cy - 58), new Point(cx, cy - 98) };
                g.FillPolygon(Brushes.SaddleBrown, hat);
                g.DrawPolygon(Pens.Black, hat);
            }
            else
            {
                using (SolidBrush hoodBrush = new SolidBrush(Color.FromArgb(46, 42, 50)))
                    g.FillPie(hoodBrush, cx - 30, cy - 72, 60, 38, 180, 180);
            }
        }
    }
}