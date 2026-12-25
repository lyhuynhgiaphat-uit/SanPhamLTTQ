using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace RitualFlowerShop_V5
{
    partial class Form1
    {
        private Rectangle rectMirrorBox = new Rectangle(14, 38, 116, 152);
        private Rectangle rectCoinBox = new Rectangle(142, 38, 154, 46);
        string chosenSense;

        private int GetEffectiveEyeLevel(bool isOnWorkbench)
        {
            if (tempPrismBoost) return 0;
            int level = eyeDebuffLevel;
            if (level < 0) return 0;
            if (level > 2) return 2;
            return level;
        }

        private string ApplyPerceptualTaxByDay(bool showPopup = true)
        {
            List<string> candidates = new List<string>();

            if (currentDay == 1)
            {
                if (eyeDebuffLevel < 1) candidates.Add("eye");
            }
            else if (currentDay == 2)
            {
                if (!debuffNoSmell) candidates.Add("smell");
                if (!debuffNoSound) candidates.Add("sound");
                if (!debuffNoTouch) candidates.Add("touch");
                if (eyeDebuffLevel < 2) candidates.Add("eye");
            }
            else
            {
                if (!debuffLangVisual) candidates.Add("lang");
                if (eyeDebuffLevel < 2) candidates.Add("eye");
                if (!debuffNoSmell) candidates.Add("smell");
                if (!debuffNoSound) candidates.Add("sound");
                if (!debuffNoTouch) candidates.Add("touch");
            }

            if (candidates.Count == 0)
            {
                if (currentDay == 1)
                    return "Thị giác đã suy giảm tối đa cho Đêm 1.";
                if (currentDay == 2)
                    return "Các giác quan (Mũi, Tai, Tay) đã suy giảm tối đa cho Đêm 2.";
                return "Giác quan đã chạm ngưỡng suy kiệt tối đa.";
            }

            chosenSense = candidates[rng.Next(candidates.Count)];
            string msg;

            switch (chosenSense)
            {
                case "eye":
                    int maxEyeForDay = (currentDay == 1) ? 1 : 2;
                    eyeDebuffLevel = Math.Min(maxEyeForDay, eyeDebuffLevel + 1);
                    RefreshShelfSlotTexts();
                    msg = eyeDebuffLevel == 1
                        ? "Thị giác suy giảm nấc 1 (Bóng dáng đen trắng kèm rè nhẹ)."
                        : "Thị giác suy giảm nấc 2 (Nhiễu nặng, không thể nhận ra hình dáng cây).";
                    break;
                case "smell":
                    debuffNoSmell = true;
                    if (!smellSoundDebuffOrder.Contains("smell")) smellSoundDebuffOrder.Add("smell");
                    msg = "Khứu giác tê liệt (Không còn ngửi thấy mùi hương của cây).";
                    break;
                case "sound":
                    debuffNoSound = true;
                    if (!smellSoundDebuffOrder.Contains("sound")) smellSoundDebuffOrder.Add("sound");
                    msg = "Thính giác ù đặc (Không nghe thấy âm thanh phát ra từ cây).";
                    break;
                case "touch":
                    debuffNoTouch = true;
                    msg = "Xúc giác đóng băng (Đầu ngón tay mất cảm giác khi chạm).";
                    break;
                default:
                    if (currentDay < MAX_DEMO_DAYS)
                    {
                        debuffLangVisual = false;
                        msg = "Sương biên giới chưa đủ đặc để ăn mòn ngôn ngữ.";
                    }
                    else
                    {
                        debuffLangVisual = true;
                        var cleanPlants = AllEncyclopediaPlants.Where(p => !p.IsTextCorrupted).ToList();
                        if (cleanPlants.Count > 0)
                            cleanPlants[rng.Next(cleanPlants.Count)].IsTextCorrupted = true;
                        if (customerIndex + 1 < DailyCustomers.Count)
                            DailyCustomers[customerIndex + 1].IsDialogueCorrupted = true;
                        ClearLanguageErosionCache();
                        msg = "Ngôn ngữ bị ăn mòn (Ô đen che từng dòng Dược Điển & lời khách đứt quãng).";
                    }
                    break;
            }

            if (showPopup)
            {
                SoundManager.PlayDebuff();
                DebuffPopUp(time_debufficon);
            }

            InvalidateAllGameplayCanvases();
            return msg;
        }

        private void TriggerRitualBacklash(string reason)
        {
            dailyMistakes++;
            int maxMistakes = GetMaxMistakesForCurrentDay();

            if (dailyMistakes >= maxMistakes)
            {
                ShowGameOverScreen(reason);
                return;
            }

            ShowInSpeechBox(
                $"PHẢN PHỆ NGHI LỄ ({dailyMistakes}/{maxMistakes})",
                reason,
                System.Drawing.Color.Firebrick,
                waitForClickToAdvance: true);
        }

        private void PicPlayerCard_MouseMove(object sender, MouseEventArgs e)
        {
            if (rectMirrorBox.Contains(e.Location))
                mainToolTip.SetToolTip(picPlayerCard, "Gương Đồng Soi Nhân Dạng: Phản chiếu mức độ xói mòn giác quan của bạn.");
            else if (rectCoinBox.Contains(e.Location))
                mainToolTip.SetToolTip(picPlayerCard, "Túi Xu Bạc: Dùng để mua vật phẩm hỗ trợ từ Lão Thương Nhân vào cuối đêm.");
        }

        private static void DrawZoomedBottomSprite(Graphics g, Image img, Rectangle bounds, float zoom = 1.32f, int bottomOffset = 2)
        {
            if (img == null || img.Width <= 0 || img.Height <= 0 || bounds.Width <= 0 || bounds.Height <= 0)
                return;

            float baseScale = (float)bounds.Width / img.Width;
            float scale = baseScale * zoom;

            int drawW = Math.Max(1, (int)Math.Round(img.Width * scale));
            int drawH = Math.Max(1, (int)Math.Round(img.Height * scale));
            int drawX = bounds.X + (bounds.Width - drawW) / 2;
            int drawY = bounds.Bottom - drawH + bottomOffset;

            Region prevClip = g.Clip;
            using (Region clipRegion = new Region(bounds))
            {
                if (prevClip != null) clipRegion.Intersect(prevClip);
                g.Clip = clipRegion;
                SpriteManager.DrawPixelImage(g, img, new Rectangle(drawX, drawY, drawW, drawH));
                g.Clip = prevClip;
                if (prevClip != null) prevClip.Dispose();
            }
        }

        private void PicPlayerCard_Paint(object sender, PaintEventArgs e)
        {
            BeginPerfMeasure();
            Graphics g = e.Graphics;
            SetupHighQualityGraphics(g);

            g.DrawString("GƯƠNG SOI & TRẠNG THÁI", GdiCache.Consolas95Bold, Brushes.Gold, 14, 10);

            using (SolidBrush mirrorBg = new SolidBrush(System.Drawing.Color.FromArgb(42, 48, 56)))
                g.FillRectangle(mirrorBg, rectMirrorBox);

            int effectiveEye = GetEffectiveEyeLevel(true);
            bool smellActive = !debuffNoSmell || tempSmellBoost;
            bool soundActive = !debuffNoSound || tempSoundBoost;
            bool touchActive = !debuffNoTouch || tempOilBoost;
            bool langActive = (currentDay >= MAX_DEMO_DAYS) && debuffLangVisual;

            int erosionScore = effectiveEye
                + (!smellActive ? 1 : 0)
                + (!soundActive ? 1 : 0)
                + (!touchActive ? 1 : 0)
                + (langActive ? 1 : 0);
            int witchPhase = Math.Max(1, Math.Min(4, 1 + erosionScore / 2));

            Rectangle mirrorInner = new Rectangle(
                rectMirrorBox.X + 2,
                rectMirrorBox.Y + 2,
                rectMirrorBox.Width - 4,
                rectMirrorBox.Height - 4);

            if (SpriteManager.TryGetWitchPhase(witchPhase, out Image witchImg))
            {
                DrawZoomedBottomSprite(g, witchImg, mirrorInner, zoom: 1.32f, bottomOffset: 2);
            }
            else
            {
                int mcx = rectMirrorBox.X + rectMirrorBox.Width / 2;
                int mcy = rectMirrorBox.Y + 72;
                int skinAlpha = Math.Max(65, 255 - erosionScore * 28);

                using (SolidBrush bodyB = new SolidBrush(System.Drawing.Color.FromArgb(skinAlpha, 68, 76, 88)))
                    g.FillPie(bodyB, mcx - 42, mcy + 24, 84, 70, 180, 180);

                using (SolidBrush faceB = new SolidBrush(System.Drawing.Color.FromArgb(skinAlpha, 214, 190, 166)))
                    g.FillEllipse(faceB, mcx - 22, mcy - 22, 44, 50);

                if (effectiveEye >= 2)
                {
                    g.DrawLine(Pens.DarkRed, mcx - 12, mcy - 2, mcx - 4, mcy - 2);
                    g.DrawLine(Pens.DarkRed, mcx + 4, mcy - 2, mcx + 12, mcy - 2);
                }
                else
                {
                    Brush eyeB = effectiveEye > 0 ? Brushes.LightGray : Brushes.Black;
                    g.FillEllipse(eyeB, mcx - 10, mcy - 5, 5, 5);
                    g.FillEllipse(eyeB, mcx + 5, mcy - 5, 5, 5);
                }
            }

            g.DrawRectangle(GdiCache.MirrorFramePen, rectMirrorBox);

            if (erosionScore >= 3)
            {
                using (Pen crackPen = new Pen(System.Drawing.Color.FromArgb(140, 210, 220, 230), 1.2f))
                {
                    g.DrawLine(crackPen, rectMirrorBox.X + 8, rectMirrorBox.Y + 12, rectMirrorBox.X + 36, rectMirrorBox.Y + 48);
                    g.DrawLine(crackPen, rectMirrorBox.Right - 10, rectMirrorBox.Bottom - 18, rectMirrorBox.Right - 42, rectMirrorBox.Bottom - 54);
                }
            }

            using (SolidBrush coinBg = new SolidBrush(System.Drawing.Color.FromArgb(38, 30, 24)))
                g.FillRectangle(coinBg, rectCoinBox);
            g.DrawRectangle(GdiCache.CoinBoxPen, rectCoinBox);
            g.DrawString($"XU: {coins}", GdiCache.Consolas13Bold, Brushes.Gold, rectCoinBox.X + 12, rectCoinBox.Y + 11);

            int maxMistakes = GetMaxMistakesForCurrentDay();
            string mistakeText = $"Sai phạm: {dailyMistakes}/{maxMistakes}";
            if (currentDay >= MAX_DEMO_DAYS && hasDay3Talisman)
                mistakeText += " (Bùa)";

            int sx = 142, sy = 92;
            g.DrawString(mistakeText, GdiCache.Consolas9Bold, dailyMistakes >= maxMistakes - 1 ? Brushes.OrangeRed : Brushes.Wheat, sx, sy);

            string eyeStatus = effectiveEye == 0 ? "Rõ" : (effectiveEye == 1 ? "Mù màu" : "Nhiễu");
            DrawSenseStatusBadge(g, sx, sy + 24, "Mắt", effectiveEye > 0, eyeStatus);
            DrawSenseStatusBadge(g, sx, sy + 52, "Mũi", !smellActive, smellActive ? "Tốt" : "Mất mùi");
            DrawSenseStatusBadge(g, sx, sy + 80, "Tai", !soundActive, soundActive ? "Tốt" : "Ù đặc");
            DrawSenseStatusBadge(g, sx, sy + 108, "Tay", !touchActive, touchActive ? "Tốt" : "Tê cóng");
            DrawSenseStatusBadge(g, sx, sy + 136, "Sổ", langActive, langActive ? "Bôi đen" : "Rõ");

            EndPerfMeasure();
        }

        private void DrawSenseStatusBadge(Graphics g, int x, int y, string senseName, bool isDebuffed, string statusText)
        {
            Rectangle badgeRect = new Rectangle(x, y, 154, 24);
            System.Drawing.Color bg = isDebuffed ? System.Drawing.Color.FromArgb(72, 28, 32) : System.Drawing.Color.FromArgb(30, 48, 38);
            System.Drawing.Color border = isDebuffed ? System.Drawing.Color.IndianRed : System.Drawing.Color.SeaGreen;

            using (SolidBrush bgB = new SolidBrush(bg))
                g.FillRectangle(bgB, badgeRect);
            using (Pen bdP = new Pen(border, 1.2f))
                g.DrawRectangle(bdP, badgeRect);

            Rectangle iconBox = new Rectangle(x + 4, y + 4, 16, 16);
            using (SolidBrush icB = new SolidBrush(isDebuffed ? System.Drawing.Color.OrangeRed : System.Drawing.Color.MediumAquamarine))
            {
                if (senseName == "Mắt")
                {
                    g.DrawEllipse(isDebuffed ? Pens.OrangeRed : Pens.MediumAquamarine, x + 4, y + 6, 16, 11);
                    g.FillEllipse(icB, x + 9, y + 9, 6, 6);
                }
                else if (senseName == "Mũi")
                {
                    Point[] tri = { new Point(x + 12, y + 4), new Point(x + 5, y + 19), new Point(x + 19, y + 19) };
                    g.FillPolygon(icB, tri);
                }
                else if (senseName == "Tai")
                {
                    g.DrawArc(isDebuffed ? Pens.OrangeRed : Pens.MediumAquamarine, x + 6, y + 4, 12, 16, -90, 210);
                    g.FillEllipse(icB, x + 10, y + 10, 5, 5);
                }
                else if (senseName == "Tay")
                {
                    g.FillRectangle(icB, x + 6, y + 6, 12, 12);
                }
                else
                {
                    g.DrawRectangle(isDebuffed ? Pens.OrangeRed : Pens.MediumAquamarine, iconBox);
                    g.DrawLine(isDebuffed ? Pens.OrangeRed : Pens.MediumAquamarine, x + 12, y + 4, x + 12, y + 20);
                }
            }

            if (isDebuffed)
                g.DrawLine(Pens.White, x + 4, y + 4, x + 20, y + 20);

            g.DrawString($"{senseName}: {statusText}", GdiCache.Consolas85Bold, isDebuffed ? Brushes.LightCoral : Brushes.LightGreen, x + 26, y + 5);
        }
    }
}