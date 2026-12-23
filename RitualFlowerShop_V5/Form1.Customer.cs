using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace RitualFlowerShop_V5
{
    partial class Form1
    {
        private Rectangle rectCustomerHoverZone = new Rectangle(175, 110, 200, 175);
        private Rectangle rectScrollLetter = new Rectangle((554 - 54) / 2, 232, 54, 18);
        private bool isHoveringCustomer = false;
        private bool isHoveringScrollLetter = false;
        private bool day3GiftOpened = false;
        private bool isShowingCustomerInspect = false;
        private bool isWaitingClickToAdvance = false;
        private bool isGameOverMistakesPending = false;
        private bool hasPendingDebuffPopup = false;
        private string speechOverrideTitle = null;
        private string speechOverrideBody = null;
        private System.Drawing.Color speechOverrideTitleColor = System.Drawing.Color.SaddleBrown;

        private Bitmap customerBackdropCache = null;
        private Size customerBackdropSize = Size.Empty;
        private bool customerBackdropDimState = false;
        private readonly Region customerZoomClipRegion = new Region();

        private bool IsScrollLetterVisibleOnDesk()
        {
            if (currentPhase == DayPhase.MerchantEvening || hasOpenedDailyLetter) return false;
            return currentDay == 1 || currentDay == 2 || (currentDay == 3 && !day3GiftOpened);
        }

        private void ClearSpeechOverride()
        {
            isShowingCustomerInspect = false;
            isWaitingClickToAdvance = false;
            speechOverrideTitle = null;
            speechOverrideBody = null;
            speechOverrideTitleColor = System.Drawing.Color.SaddleBrown;
        }

        private void ShowInSpeechBox(string title, string body, System.Drawing.Color titleColor, bool waitForClickToAdvance = false)
        {
            speechOverrideTitle = title;
            speechOverrideBody = body;
            speechOverrideTitleColor = titleColor;
            isWaitingClickToAdvance = waitForClickToAdvance;
            picCustomerWindow.Invalidate();
        }

        private string GetMerchantEveningDialogue()
        {
            if (isDay3MerchantFinale)
            {
                return day3MerchantLine ?? "\"Sương đã chạm đáy giếng... Lại gần ngọn nến đi, kẻ giữ tiệm.\"";
            }

            if (currentDay >= 2)
            {
                return "\"Sương biên giới thích ăn những đôi mắt mệt mỏi, nhưng lại nể trọng kẻ biết giữ ngân lượng... " +
                       "Nếu tới bình minh cuối cùng, túi xu của ngươi đủ nặng để làm trĩu cán cân, " +
                       "ta có thể mở một ngã rẽ không ghi trong Dược Điển.\"";
            }

            return "\"Đêm sương biên giới bào mòn giác quan nhanh lắm, kẻ giữ tiệm trẻ... " +
                   "Hãy chọn lấy thứ giúp ngươi giữ trọn ký ức và đôi mắt sáng.\"";
        }

        private void StartCustomerPhase()
        {
            if (!isSessionActive) return;

            ClearSpeechOverride();
            btnSkipPrep.Visible = false;
            if (customerIndex >= DailyCustomers.Count)
            {
                if (currentDay >= MAX_DEMO_DAYS)
                    EnterDay3MerchantFinale();
                else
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
            timeLeft = GetCustomerWaitDurationForDay(currentDay);
            btnPackageAction.Enabled = true;
            btnPackageAction.Text = "ĐÓNG\nGÓI";
            UpdateWorkbenchControlsVisibility();

            // Tránh gọi InvalidateAllGameplayCanvases() để không ép vẽ lại toàn bộ khung cùng lúc
            picCustomerWindow.Invalidate();
            picPlayerCard.Invalidate();
            pnlTopStatus.Invalidate();
            if (isBookOpen) picBookCanvas.Invalidate();

            SoundManager.PlayCustomer();
            UpdateLiveDebugInfo(force: true);
        }

        private void BtnDoorLetter_Click(object sender, EventArgs e)
        {
            if (!IsScrollLetterVisibleOnDesk()) return;

            SoundManager.PlayPageFlip();
            if (currentDay == 1)
            {
                string title = "Chiếu Thư Của Tiên Chưởng Tiệm (Đêm I)";
                string content =
                    "Gửi người kế vị bên bờ Quên Lãng,\n\n" +
                    "Tiệm hoa này dựng lên từ thời các lữ hành đoàn còn mang lễ vật qua đèo Sương Mù. Ta phải lên Vọng Tháp Biên Giới ba đêm, để lại cho ngươi ngọn nến và Dược Điển cổ.\n\n" +
                    "Đừng bao giờ gọi thẳng tên thảo dược hay đoán mò trước mặt khách. Hãy đối chiếu DÁNG CHẬU, HƯƠNG KHÍ, ÂM VỌNG và ĐỘ LẠNH trên đầu ngón tay trước khi niêm phong.\n\n" +
                    "Chỉ khi ngọn đèn trên quầy chưa từng tắt, mực đen chưa kịp xóa nhòa trang sách, và hầu hết lữ khách rời đi trong bình yên — rạng đông mới chịu mở cửa thật sự.";

                SaveLetterToDesk("Chiếu thư Đêm I", title, content);
                MessageBox.Show(content + "\n\n(Cuộn thư đã được niêm cất trong mục Thư Lưu Trữ ở cuối Dược Điển.)", title);
                UnlockAfterDailyLetter();
            }
            else if (currentDay == 2)
            {
                string title = "Mảnh Da Dê Của Kẻ Gác Đêm (Đêm II)";
                string content =
                    "Đêm qua tiếng chuông đồng vọng tận cổng thành. Lão Thương Nhân áo choàng tro vốn là kẻ thu mua dư âm của vùng biên — vật phẩm của lão đắt đỏ nhưng đủ sức cứu vãn một giác quan đang rạn nứt.\n\n" +
                    "Lời đồn trong quán trọ cũ bảo rằng lão không chỉ bán đồ nghề: kẻ nào giữ được ngân lượng dồi dào qua ba đêm sương có thể đổi lấy một lời mời gọi khác hẳn lối mòn của người gác tiệm.\n\n" +
                    "Cẩn trọng với Chuông Gió Đồng Thau — ép khách thổ lộ tên hoa sẽ rút cạn sắc màu quanh quầy.";

                SaveLetterToDesk("Da dê Đêm II", title, content);
                MessageBox.Show(content + "\n\n(Mảnh da dê đã được niêm cất trong mục Thư Lưu Trữ ở cuối Dược Điển.)", title);
                UnlockAfterDailyLetter();
            }
            else if (currentDay == 3 && !day3GiftOpened)
            {
                day3GiftOpened = true;
                hasDay3Talisman = true;

                var oil = SubItems.First(x => x.Id == "MedicatedOil");
                oil.IsOwned = true;
                oil.StockCount += 1;
                RefreshItemButtons();

                string title = "Hộp Nhựa Thông & Di Bút (Đêm III)";
                string content =
                    "Đêm thứ ba là ranh giới giữa kẻ giữ tiệm và bóng ma của sương mù. Biên sử cũ chép rằng nhiều người gác đã gục ngã ngay trước hồi chuông rạng đông.\n\n" +
                    "Ta gửi lại Bùa Hộ Mệnh cổ để gánh bớt sai phạm cho ngươi qua mười bốn lượt khách, cùng một lọ Dầu Gió Thảo Mộc sưởi ấm đầu ngón tay.\n\n" +
                    "[Lễ vật nhận được: +1 Bùa Hộ Mệnh (tăng giới hạn sai lên 5) & +1 Dầu Gió Thảo Mộc]";

                SaveLetterToDesk("Di bút Đêm III", title, content);
                MessageBox.Show(content + "\n\n(Cuộn thư đã được niêm cất trong mục Thư Lưu Trữ ở cuối Dược Điển.)", title);
                UnlockAfterDailyLetter();
            }
        }

        private void UnlockAfterDailyLetter()
        {
            hasOpenedDailyLetter = true;
            isHoveringScrollLetter = false;
            if (btnDoorLetter != null) btnDoorLetter.Visible = false;
            btnSkipPrep.Enabled = true;
            btnSkipPrep.Text = (customerIndex == 0) ? "Mở cửa đón khách đầu" : $"Đón khách #{customerIndex + 1}/{DailyCustomers.Count}";
            picCustomerWindow.Invalidate();
            picPlayerCard.Invalidate();
            AutoSaveGame();
        }

        private void SaveLetterToDesk(string shortLabel, string title, string content)
        {
            if (!DeskLetters.Any(x => x.Title == title))
                DeskLetters.Add(new SavedLetter { ShortLabel = shortLabel, Title = title, Content = content });
        }

        private void PicCustomerWindow_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDay3MerchantFinale && !day3MerchantDeparted)
            {
                if (picCustomerWindow.Cursor != Cursors.Hand)
                    picCustomerWindow.Cursor = Cursors.Hand;
                return;
            }

            if (isWaitingClickToAdvance)
            {
                if (picCustomerWindow.Cursor != Cursors.Hand)
                    picCustomerWindow.Cursor = Cursors.Hand;
                return;
            }

            bool canInspectCust = (currentPhase == DayPhase.CustomerWaiting || currentPhase == DayPhase.Testing5Sec) && customerIndex < DailyCustomers.Count;
            bool nowHoverCust = canInspectCust && rectCustomerHoverZone.Contains(e.Location);
            bool nowHoverScroll = IsScrollLetterVisibleOnDesk() && rectScrollLetter.Contains(e.Location);

            if (nowHoverCust != isHoveringCustomer || nowHoverScroll != isHoveringScrollLetter)
            {
                isHoveringCustomer = nowHoverCust;
                isHoveringScrollLetter = nowHoverScroll;
                picCustomerWindow.Cursor = (nowHoverCust || nowHoverScroll) ? Cursors.Hand : Cursors.Default;
                picCustomerWindow.Invalidate();
            }
        }

        private void PicCustomerWindow_MouseClick(object sender, MouseEventArgs e)
        {
            if (isDay3MerchantFinale && currentPhase == DayPhase.MerchantEvening)
            {
                HandleDay3MerchantClick();
                return;
            }

            if (isWaitingClickToAdvance)
            {
                if (isGameOverMistakesPending)
                {
                    isGameOverMistakesPending = false;
                    resolveStage = 0;
                    hasPendingDebuffPopup = false;
                    ClearSpeechOverride();
                    StartNewDay(currentDay);
                    return;
                }

                if (resolveStage == 1)
                {
                    resolveStage = 2;
                    bool isLastCustomer = (customerIndex >= DailyCustomers.Count - 1);
                    string body = pendingResultSummary;
                    hasPendingDebuffPopup = false;

                    if (!isLastCustomer)
                    {
                        string taxMsg = ApplyPerceptualTaxByDay(showPopup: false);
                        body += $"\n• Thuế Nhận Thức: {taxMsg}";
                        if (!string.IsNullOrEmpty(chosenSense))
                            hasPendingDebuffPopup = true;
                    }

                    string title = pendingAnswerCorrect ? "LỄ VẬT & THUẾ NHẬN THỨC" : "PHẢN PHỆ & THUẾ NHẬN THỨC";
                    System.Drawing.Color titleCol = pendingAnswerCorrect ? System.Drawing.Color.DarkGoldenrod : System.Drawing.Color.Firebrick;

                    ShowInSpeechBox(title, body, titleCol, waitForClickToAdvance: true);
                    return;
                }

                bool showPopupNow = hasPendingDebuffPopup;
                hasPendingDebuffPopup = false;

                ClearSpeechOverride();
                AdvanceAfterCustomerResolved();

                if (showPopupNow)
                {
                    SoundManager.PlayDebuff();
                    DebuffPopUp(time_debufficon);
                }
                return;
            }

            if (IsScrollLetterVisibleOnDesk() && rectScrollLetter.Contains(e.Location))
            {
                BtnDoorLetter_Click(sender, e);
                return;
            }

            if (isHoveringCustomer && (currentPhase == DayPhase.CustomerWaiting || currentPhase == DayPhase.Testing5Sec) && customerIndex < DailyCustomers.Count)
            {
                isShowingCustomerInspect = !isShowingCustomerInspect;
                picCustomerWindow.Invalidate();
            }
        }

        private void DrawCustomerZoomed(Graphics g, Image img, int centerX, int counterTopY, int clipBottomY, int targetHeight = 185, float zoom = 1.15f)
        {
            if (img == null || img.Width <= 0 || img.Height <= 0) return;

            float scale = (targetHeight / (float)img.Height) * zoom;
            int w = Math.Max(1, (int)Math.Round(img.Width * scale));
            int h = Math.Max(1, (int)Math.Round(img.Height * scale));
            int x = centerX - w / 2;
            int y = counterTopY - h;

            Rectangle clipBounds = new Rectangle(0, 0, Math.Max(1, centerX * 2), Math.Max(1, clipBottomY));
            Region prevClip = g.Clip;

            try
            {
                customerZoomClipRegion.MakeEmpty();
                customerZoomClipRegion.Union(clipBounds);
                if (prevClip != null)
                    customerZoomClipRegion.Intersect(prevClip);

                g.Clip = customerZoomClipRegion;
                SpriteManager.DrawPixelImage(g, img, new Rectangle(x, y, w, h));
            }
            finally
            {
                g.Clip = prevClip;
                if (prevClip != null)
                    prevClip.Dispose();
            }
        }

        private Bitmap EnsureCustomerBackdropCache(int w, int h, int counterTopY)
        {
            if (customerBackdropCache != null &&
                customerBackdropSize.Width == w &&
                customerBackdropSize.Height == h &&
                customerBackdropDimState == dimColorPenalty)
            {
                return customerBackdropCache;
            }

            customerBackdropCache?.Dispose();
            customerBackdropCache = new Bitmap(Math.Max(1, w), Math.Max(1, h));
            customerBackdropSize = new Size(w, h);
            customerBackdropDimState = dimColorPenalty;

            using (Graphics bg = Graphics.FromImage(customerBackdropCache))
            {
                SetupHighQualityGraphics(bg);

                System.Drawing.Color skyTop = dimColorPenalty ? System.Drawing.Color.FromArgb(20, 20, 24) : System.Drawing.Color.FromArgb(16, 20, 32);
                System.Drawing.Color skyBot = dimColorPenalty ? System.Drawing.Color.FromArgb(30, 30, 34) : System.Drawing.Color.FromArgb(28, 34, 48);
                using (LinearGradientBrush skyBrush = new LinearGradientBrush(new Rectangle(0, 0, w, h), skyTop, skyBot, LinearGradientMode.Vertical))
                    bg.FillRectangle(skyBrush, 0, 0, w, h);

                using (SolidBrush mistBrush = new SolidBrush(System.Drawing.Color.FromArgb(26, 195, 205, 220)))
                {
                    bg.FillEllipse(mistBrush, 30, 40, 14, 14);
                    bg.FillEllipse(mistBrush, 460, 75, 18, 18);
                    bg.FillEllipse(mistBrush, 110, 180, 12, 12);
                    bg.FillEllipse(mistBrush, 410, 160, 16, 16);
                }

                bg.DrawLine(GdiCache.WoodMullionPen, w / 2, 0, w / 2, counterTopY);
                bg.DrawLine(GdiCache.WoodMullionPen, 0, 128, w, 128);

                DrawShopCounterDesk(bg, w, h, counterTopY);
            }

            return customerBackdropCache;
        }

        private void PicCustomerWindow_Paint(object sender, PaintEventArgs e)
        {
            BeginPerfMeasure();
            Graphics g = e.Graphics;
            SetupHighQualityGraphics(g);
            int w = picCustomerWindow.Width, h = picCustomerWindow.Height;
            int counterTopY = h - 142;

            Bitmap backdrop = EnsureCustomerBackdropCache(w, h, counterTopY);
            g.DrawImageUnscaled(backdrop, 0, 0);

            if (currentPhase == DayPhase.MerchantEvening)
            {
                if (!day3MerchantDeparted)
                {
                    if (SpriteManager.TryGetCustomerSprite("Merchant", 0, out Image merchantImg))
                    {
                        DrawCustomerZoomed(g, merchantImg, w / 2, counterTopY, counterTopY, targetHeight: 185, zoom: 1.15f);
                    }
                    else
                    {
                        DrawCharacterSilhouette(g, w / 2, 166, System.Drawing.Color.FromArgb(72, 54, 42), true);
                    }
                }

                Rectangle speech = new Rectangle(18, h - 112, w - 36, 98);
                g.FillRectangle(GdiCache.MerchantSpeechFill, speech);
                g.DrawRectangle(GdiCache.BorderGold25, speech);

                string merchantBody = GetMerchantEveningDialogue();
                if (isDay3MerchantFinale && (day3MerchantTalkStep == 0 || day3MerchantTalkStep == 1 || day3MerchantTalkStep == 3))
                    merchantBody += "\n[NEXT]";

                g.DrawString("LÃO THƯƠNG NHÂN BIÊN GIỚI", GdiCache.Consolas95Bold, Brushes.DarkGoldenrod, speech.X + 12, speech.Y + 8);
                g.DrawString(merchantBody, GdiCache.Segoe9Regular, GdiCache.InkDark, new RectangleF(speech.X + 12, speech.Y + 28, speech.Width - 24, 64));
            }
            else if ((currentPhase == DayPhase.CustomerWaiting || currentPhase == DayPhase.Testing5Sec || isWaitingClickToAdvance) && customerIndex < DailyCustomers.Count)
            {
                var c = DailyCustomers[customerIndex];
                System.Drawing.Color coat = dimColorPenalty ? System.Drawing.Color.FromArgb(75, 75, 78) : c.CoatColor;

                if (!isWaitingClickToAdvance)
                {
                    string lookupKey = !string.IsNullOrWhiteSpace(c.Id) ? c.Id : c.Name;
                    if (SpriteManager.TryGetCustomerSprite(lookupKey, customerIndex, out Image custImg))
                    {
                        DrawCustomerZoomed(g, custImg, w / 2, counterTopY, counterTopY, targetHeight: 185, zoom: 1.15f);
                    }
                    else
                    {
                        DrawCharacterSilhouette(g, w / 2, 166, coat, false);
                    }
                }

                if (currentPhase == DayPhase.CustomerWaiting || isWaitingClickToAdvance)
                {
                    DrawCustomerRadialTimer(g, w / 2, 42, 46, showEllipsis: isWaitingClickToAdvance);
                }

                if (isHoveringCustomer && !isWaitingClickToAdvance)
                {
                    using (Pen hoverPen = new Pen(System.Drawing.Color.FromArgb(160, 215, 185, 110), 1.5f) { DashStyle = DashStyle.Dash })
                        g.DrawRectangle(hoverPen, rectCustomerHoverZone);
                    string hint = isShowingCustomerInspect ? "[Nhấn để nghe lại lời thỉnh cầu]" : "[Nhấn để soi dung mạo lữ khách]";
                    SizeF hintSz = g.MeasureString(hint, GdiCache.Consolas8Bold);
                    g.DrawString(hint, GdiCache.Consolas8Bold, Brushes.Gold, (w - hintSz.Width) / 2f, 72);
                }

                Rectangle speech = new Rectangle(18, h - 116, w - 36, 102);
                g.FillRectangle(GdiCache.SpeechFill, speech);
                g.DrawRectangle(GdiCache.BorderGold25, speech);

                string headerTitle;
                string bodyText;
                System.Drawing.Color headerColor;

                if (isWaitingClickToAdvance && !string.IsNullOrEmpty(speechOverrideBody))
                {
                    headerTitle = speechOverrideTitle ?? c.Name.ToUpper();
                    bodyText = speechOverrideBody + "\n[NEXT]";
                    headerColor = speechOverrideTitleColor;
                }
                else if (isShowingCustomerInspect)
                {
                    headerTitle = $"DUNG MẠO: {c.Name.ToUpper()}";
                    string statusText = FormatGameTextWithErosion(c.InspectStatus, "inspect_status", allowHeavyErosion: false);
                    string itemText = FormatGameTextWithErosion(c.CarriedItem, "inspect_item", allowHeavyErosion: false);
                    bodyText = $"• Khí sắc: {statusText}\n• Tín vật: {itemText}";
                    headerColor = System.Drawing.Color.DarkSlateBlue;
                }
                else
                {
                    headerTitle = c.Name.ToUpper();
                    bodyText = currentPhase == DayPhase.Testing5Sec
                        ? "Khoan đã... để ta thực hiện nghi thức trước ngọn nến đã."
                        : GetCustomerDialogueText(c);
                    headerColor = System.Drawing.Color.SaddleBrown;
                }

                using (SolidBrush titleBrush = new SolidBrush(headerColor))
                    g.DrawString(headerTitle, GdiCache.Consolas95Bold, titleBrush, speech.X + 12, speech.Y + 7);
                g.DrawString(bodyText, GdiCache.Segoe88Bold, GdiCache.InkDark, new RectangleF(speech.X + 12, speech.Y + 26, speech.Width - 24, 72));
            }
            else
            {
                string ambientText = (currentDay == 1 && !hasOpenedDailyLetter)
                    ? "Khởi đầu phiên canh tại bờ Quên Lãng...\nNgoài khung cửa chỉ có sương biên giới lặng ngắt.\nMột cuộn chiếu thư niêm sáp đang nằm trên quầy."
                    : (IsScrollLetterVisibleOnDesk()
                        ? "Sương khuya phủ kín bậc thềm đá...\nTrên mặt quầy vừa hiện thêm một thư tín mới."
                        : "Ngoài khung cửa chỉ có màn sương biên giới lặng ngắt...");

                using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    g.DrawString(ambientText, GdiCache.Segoe95Italic, Brushes.LightSlateGray, new RectangleF(24, 118, w - 48, 88), sf);
                }
            }

            if (IsScrollLetterVisibleOnDesk())
            {
                DrawScrollLetterOnDesk(g, rectScrollLetter, isHoveringScrollLetter);
            }

            EndPerfMeasure();
        }

        private void DrawScrollLetterOnDesk(Graphics g, Rectangle rect, bool isHovered)
        {
            int x = rect.X, y = rect.Y, w = rect.Width, h = rect.Height;

            if (isHovered)
            {
                using (GraphicsPath glow = new GraphicsPath())
                {
                    glow.AddEllipse(x - 10, y - 6, w + 20, h + 12);
                    using (PathGradientBrush pgb = new PathGradientBrush(glow))
                    {
                        pgb.CenterColor = System.Drawing.Color.FromArgb(85, 255, 215, 110);
                        pgb.SurroundColors = new[] { System.Drawing.Color.FromArgb(0, 255, 215, 110) };
                        g.FillPath(pgb, glow);
                    }
                }
            }

            using (SolidBrush shadow = new SolidBrush(System.Drawing.Color.FromArgb(115, 0, 0, 0)))
                g.FillEllipse(shadow, x + 2, y + h - 5, w - 4, 6);

            Rectangle body = new Rectangle(x + 5, y + 3, w - 10, h - 6);
            System.Drawing.Color paperLight = dimColorPenalty ? System.Drawing.Color.FromArgb(205, 205, 205) : System.Drawing.Color.FromArgb(236, 218, 178);
            System.Drawing.Color paperDark = dimColorPenalty ? System.Drawing.Color.FromArgb(145, 145, 145) : System.Drawing.Color.FromArgb(196, 170, 126);
            using (LinearGradientBrush pb = new LinearGradientBrush(body, paperLight, paperDark, LinearGradientMode.Vertical))
                g.FillRectangle(pb, body);

            using (SolidBrush rollEnd = new SolidBrush(paperDark))
            {
                g.FillEllipse(rollEnd, x + 2, y + 3, 6, h - 6);
                g.FillEllipse(rollEnd, x + w - 8, y + 3, 6, h - 6);
            }
            using (Pen outline = new Pen(System.Drawing.Color.FromArgb(72, 48, 30), 1f))
            {
                g.DrawRectangle(outline, body);
                g.DrawEllipse(outline, x + 2, y + 3, 6, h - 6);
                g.DrawEllipse(outline, x + w - 8, y + 3, 6, h - 6);
            }

            System.Drawing.Color ribbonCol = (currentDay == 3 && !day3GiftOpened)
                ? System.Drawing.Color.FromArgb(195, 142, 48)
                : System.Drawing.Color.FromArgb(158, 42, 42);
            using (SolidBrush rb = new SolidBrush(ribbonCol))
                g.FillRectangle(rb, x + w / 2 - 3, y + 2, 6, h - 4);
            using (Pen rPen = new Pen(System.Drawing.Color.FromArgb(90, 20, 20), 1f))
                g.DrawRectangle(rPen, x + w / 2 - 3, y + 2, 6, h - 4);
        }

        private void DrawCustomerRadialTimer(Graphics g, int centerX, int centerY, int diameter, bool showEllipsis = false)
        {
            float maxWait = GetCustomerWaitDurationForDay(currentDay);
            float ratio = showEllipsis ? 0f : Math.Max(0f, Math.Min(1f, timeLeft / maxWait));
            float sweepAngle = 360f * ratio;
            float startAngle = -90f + (360f - sweepAngle);

            Rectangle rect = new Rectangle(centerX - diameter / 2, centerY - diameter / 2, diameter, diameter);

            using (SolidBrush bgBrush = new SolidBrush(System.Drawing.Color.FromArgb(165, 18, 16, 22)))
                g.FillEllipse(bgBrush, rect);

            if (!showEllipsis && sweepAngle > 0.5f)
            {
                System.Drawing.Color pieColor = timeLeft > 60 ? System.Drawing.Color.FromArgb(220, 212, 168, 78)
                               : (timeLeft > 30 ? System.Drawing.Color.FromArgb(230, 230, 130, 50)
                                                : System.Drawing.Color.FromArgb(240, 215, 55, 55));
                using (SolidBrush pieBrush = new SolidBrush(pieColor))
                    g.FillPie(pieBrush, rect, startAngle, sweepAngle);
            }

            using (Pen rimPen = new Pen(System.Drawing.Color.FromArgb(220, 185, 135, 70), 2f))
                g.DrawEllipse(rimPen, rect);

            string secText = showEllipsis ? "..." : $"{timeLeft}s";
            SizeF sz = g.MeasureString(secText, GdiCache.Consolas8Bold);
            g.DrawString(secText, GdiCache.Consolas8Bold, Brushes.White,
                centerX - sz.Width / 2f, centerY - sz.Height / 2f);
        }

        private void DrawShopCounterDesk(Graphics g, int w, int h, int topY)
        {
            int topDepth = 26;
            Point[] deskTopPts =
            {
                new Point(0, topY),
                new Point(w, topY),
                new Point(w, topY + topDepth),
                new Point(0, topY + topDepth)
            };
            System.Drawing.Color topWood = dimColorPenalty ? System.Drawing.Color.FromArgb(52, 48, 46) : System.Drawing.Color.FromArgb(86, 56, 36);
            using (SolidBrush topBrush = new SolidBrush(topWood))
                g.FillPolygon(topBrush, deskTopPts);

            Rectangle frontRect = new Rectangle(0, topY + topDepth, w, h - (topY + topDepth));
            System.Drawing.Color bodyTop = dimColorPenalty ? System.Drawing.Color.FromArgb(36, 34, 32) : System.Drawing.Color.FromArgb(54, 34, 22);
            System.Drawing.Color bodyBot = dimColorPenalty ? System.Drawing.Color.FromArgb(22, 20, 20) : System.Drawing.Color.FromArgb(30, 18, 12);
            using (LinearGradientBrush bodyBrush = new LinearGradientBrush(frontRect, bodyTop, bodyBot, LinearGradientMode.Vertical))
                g.FillRectangle(bodyBrush, frontRect);

            g.DrawLine(GdiCache.SillEdgePen, 0, topY, w, topY);
            using (Pen trimPen = new Pen(dimColorPenalty ? System.Drawing.Color.Gray : System.Drawing.Color.FromArgb(148, 112, 64), 2f))
                g.DrawLine(trimPen, 0, topY + topDepth, w, topY + topDepth);

            int candleX = 62;
            int candleBaseY = topY + 14;

            if (!dimColorPenalty)
            {
                using (GraphicsPath halo = new GraphicsPath())
                {
                    halo.AddEllipse(candleX - 34, candleBaseY - 46, 68, 60);
                    using (PathGradientBrush pgb = new PathGradientBrush(halo))
                    {
                        pgb.CenterColor = System.Drawing.Color.FromArgb(55, 255, 195, 95);
                        pgb.SurroundColors = new[] { System.Drawing.Color.FromArgb(0, 255, 195, 95) };
                        g.FillPath(pgb, halo);
                    }
                }
            }

            g.FillEllipse(Brushes.DarkGoldenrod, candleX - 13, candleBaseY - 3, 26, 6);
            g.DrawEllipse(Pens.Black, candleX - 13, candleBaseY - 3, 26, 6);

            using (SolidBrush waxBrush = new SolidBrush(dimColorPenalty ? System.Drawing.Color.LightGray : System.Drawing.Color.FromArgb(238, 226, 198)))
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

        private void DrawCharacterSilhouette(Graphics g, int cx, int cy, System.Drawing.Color coatColor, bool isMerchant)
        {
            using (SolidBrush coatBrush = new SolidBrush(coatColor))
                g.FillPie(coatBrush, cx - 76, cy - 12, 152, 165, 180, 180);

            using (SolidBrush faceBrush = new SolidBrush(dimColorPenalty ? System.Drawing.Color.FromArgb(165, 162, 158) : System.Drawing.Color.FromArgb(216, 192, 168)))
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
                using (SolidBrush hoodBrush = new SolidBrush(System.Drawing.Color.FromArgb(46, 42, 50)))
                    g.FillPie(hoodBrush, cx - 30, cy - 72, 60, 38, 180, 180);
            }
        }
    }
}