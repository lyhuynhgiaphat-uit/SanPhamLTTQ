using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace RitualFlowerShop_V5
{
    partial class Form1
    {
        private string GetEyeInspectBanner(int slotIndex, int eyeLevel)
        {
            if (eyeLevel >= 2)
                return $"[Chậu #{slotIndex + 1}] Bạn không thể nhận ra hình dáng của cây.";
            if (eyeLevel == 1)
                return $"[Chậu #{slotIndex + 1}] Bạn chỉ mơ hồ nhìn thấy bóng dáng của cây hoa.";
            return $"Đã đặt [Chậu #{slotIndex + 1}] lên khăn vải. So sánh hình dáng với Dược Điển và dùng XEM / NGỬI / CHẠM / NGHE.";
        }

        private void ClearWorkbenchSelection(string statusBanner)
        {
            selectedSlot = -1;
            SetNoteBoxTextSafe("");
            tempPrismBoost = false;
            tempSmellBoost = false;
            tempSoundBoost = false;
            tempOilBoost = false;
            currentInspectNote = statusBanner;
            UpdateWorkbenchControlsVisibility();
            picWorkbench.Invalidate();
        }

        private void UpdateWorkbenchControlsVisibility()
        {
            bool isEvening = (currentPhase == DayPhase.MerchantEvening);
            bool hasPlantOnTable = (!isEvening && selectedSlot >= 0 && selectedSlot < DailyShelfPlants.Count);

            if (btnToolLook != null)
            {
                btnToolLook.Visible = !isEvening;
                btnToolLook.Enabled = hasPlantOnTable;
            }

            if (btnToolSmell != null)
            {
                btnToolSmell.Visible = !isEvening;
                btnToolSmell.Enabled = hasPlantOnTable;
            }

            if (btnToolTouch != null)
            {
                btnToolTouch.Visible = !isEvening;
                btnToolTouch.Enabled = hasPlantOnTable;
            }

            if (btnToolListen != null)
            {
                btnToolListen.Visible = !isEvening;
                btnToolListen.Enabled = hasPlantOnTable;
            }

            lblNoteTag.Visible = hasPlantOnTable;
            txtNoteBox.Visible = hasPlantOnTable;
            btnPackageAction.Visible = hasPlantOnTable;
            btnSleepAction.Visible = isEvening;
        }

        private void BtnLook_Click(object sender, EventArgs e)
        {
            PerformInspect("look");
        }

        private void BtnPackageAction_Click(object sender, EventArgs e)
        {
            if (currentPhase != DayPhase.CustomerWaiting) return;
            if (selectedSlot < 0 || selectedSlot >= DailyShelfPlants.Count) return;
            if (customerIndex < 0 || customerIndex >= DailyCustomers.Count) return;

            var chosen = DailyShelfPlants[selectedSlot].Def;
            var cust = DailyCustomers[customerIndex];

            DialogResult confirm = MessageBox.Show(
                $"Bó hoa [Chậu #{selectedSlot + 1}] và trao cho {cust.Name}?",
                "Xác Nhận Trao Hoa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;
            pendingChosenPlant = chosen;
            pendingAnswerCorrect = (chosen.Id == cust.RequiredPlantId);
            testDelayCounter = 5;
            currentPhase = DayPhase.Testing5Sec;
            btnPackageAction.Enabled = false;
            btnPackageAction.Text = "...";
            picCustomerWindow.Invalidate();
            UpdateLiveDebugInfo(force: true);
        }

        private void DrawEyeLv1StaticOverlay(Graphics g, Rectangle area, int seed)
        {
            if (area.Width <= 0 || area.Height <= 0) return;

            Random r = new Random(seed);

            // Quét ngang mảnh để giữ nét trắng-xám-đen của dáng cây/chậu
            using (Pen scanPen = new Pen(Color.FromArgb(34, 240, 240, 240), 1f))
            {
                for (int y = area.Y + (seed % 3); y < area.Bottom; y += 4)
                    g.DrawLine(scanPen, area.X, y, area.Right, y);
            }

            // Vài vạch rè ngang nhẹ (analog tear)
            int tearCount = 3;
            for (int i = 0; i < tearCount; i++)
            {
                int ty = area.Y + r.Next(Math.Max(1, area.Height));
                int th = r.Next(1, 3);
                int tx = area.X + r.Next(Math.Max(1, area.Width / 4));
                int tw = r.Next(Math.Max(8, area.Width / 4), Math.Max(12, area.Width / 2));
                Color c = (i % 2 == 0)
                    ? Color.FromArgb(65, 235, 235, 235)
                    : Color.FromArgb(55, 20, 20, 24);
                using (SolidBrush b = new SolidBrush(c))
                    g.FillRectangle(b, tx, ty, Math.Min(tw, area.Right - tx), th);
            }

            // Hạt rè li ti thưa
            int specks = Math.Max(18, (area.Width * area.Height) / 260);
            for (int i = 0; i < specks; i++)
            {
                int sx = area.X + r.Next(area.Width);
                int sy = area.Y + r.Next(area.Height);
                Color c = r.Next(2) == 0
                    ? Color.FromArgb(95, 245, 245, 245)
                    : Color.FromArgb(85, 15, 15, 18);
                using (SolidBrush b = new SolidBrush(c))
                    g.FillRectangle(b, sx, sy, 2, 1);
            }
        }

        private void DrawEyeNoiseOverlay(Graphics g, Rectangle area, int seed, bool heavyNoise = false)
        {
            if (area.Width <= 0 || area.Height <= 0) return;

            Random rng = new Random(seed);

            using (SolidBrush haze = new SolidBrush(Color.FromArgb(heavyNoise ? 225 : 65, 16, 16, 20)))
                g.FillRectangle(haze, area);

            int dotDivisor = heavyNoise ? 12 : 42;
            int dotCount = Math.Max(80, (area.Width * area.Height) / dotDivisor);
            for (int i = 0; i < dotCount; i++)
            {
                int x = area.X + rng.Next(area.Width);
                int y = area.Y + rng.Next(area.Height);
                int sz = rng.Next(1, heavyNoise ? 4 : 3);
                int alpha = rng.Next(heavyNoise ? 150 : 75, 250);
                Color c = rng.Next(2) == 0
                    ? Color.FromArgb(alpha, 235, 235, 235)
                    : Color.FromArgb(alpha, 12, 12, 14);

                using (SolidBrush b = new SolidBrush(c))
                    g.FillRectangle(b, x, y, sz, sz);
            }

            int lineCount = heavyNoise ? 18 : 6;
            for (int i = 0; i < lineCount; i++)
            {
                int y = area.Y + rng.Next(area.Height);
                int h = rng.Next(1, heavyNoise ? 4 : 3);
                using (SolidBrush b = new SolidBrush(Color.FromArgb(heavyNoise ? 130 : 95, 210, 210, 210)))
                    g.FillRectangle(b, area.X, y, area.Width, h);
            }
        }

        private void DrawWorkbenchPlantSprite(Graphics g, PlantDef def, int centerX, int bottomY, float scale, int eyeLevel)
        {
            int targetHeight = (int)(165 * scale);
            if (targetHeight < 48) targetHeight = 48;

            int drawH = targetHeight;
            int drawW = 160;

            if (def != null && SpriteManager.TryGetPlantSprite(def.Id, out Image sprite) && sprite != null)
            {
                float ratio = (float)sprite.Width / Math.Max(1, sprite.Height);
                drawW = (int)(drawH * ratio);
                int maxW = 240;
                if (drawW > maxW)
                {
                    drawW = maxW;
                    drawH = (int)(drawW / Math.Max(0.01f, ratio));
                }

                int x = centerX - drawW / 2;
                int y = bottomY - drawH;
                Rectangle destRect = new Rectangle(x, y, drawW, drawH);

                g.FillEllipse(GdiCache.Shadow90, centerX - drawW / 3, 318, (drawW * 2) / 3, 14);

                // LV2+: KHÔNG render hoa, chỉ nhiễu
                if (eyeLevel >= 2)
                {
                    int noiseSeed = selectedSlot * 131 + (Environment.TickCount / 140);
                    DrawEyeNoiseOverlay(g, destRect, noiseSeed, heavyNoise: true);
                    return;
                }

                // LV1: đen trắng sắc nét + hiệu ứng rè nhẹ
                if (eyeLevel == 1)
                {
                    using (var attrs = new ImageAttributes())
                    {
                        attrs.SetColorMatrix(ColorAdjustment.MakeSaturationMatrix(0f));
                        SpriteManager.DrawPixelImage(g, sprite, destRect, attrs);
                    }
                    int lv1Seed = selectedSlot * 131 + (Environment.TickCount / 180);
                    DrawEyeLv1StaticOverlay(g, destRect, lv1Seed);
                    return;
                }

                SpriteManager.DrawPixelImage(g, sprite, destRect);
                return;
            }

            Rectangle fallbackRect = new Rectangle(centerX - 75, bottomY - 150, 150, 150);
            if (eyeLevel >= 2)
            {
                int noiseSeed = selectedSlot * 131 + (Environment.TickCount / 140);
                DrawEyeNoiseOverlay(g, fallbackRect, noiseSeed, heavyNoise: true);
                return;
            }

            SetupHighQualityGraphics(g);
            DrawDetailedPlant(g, def, centerX, bottomY, scale, eyeLevel);
            if (eyeLevel == 1)
            {
                int lv1Seed = selectedSlot * 131 + (Environment.TickCount / 180);
                DrawEyeLv1StaticOverlay(g, fallbackRect, lv1Seed);
            }
        }

        private void PicWorkbench_Paint(object sender, PaintEventArgs e)
        {
            BeginPerfMeasure();
            Graphics g = e.Graphics;
            SetupHighQualityGraphics(g);
            int w = picWorkbench.Width, h = picWorkbench.Height;

            Color woodTop = dimColorPenalty ? Color.FromArgb(34, 30, 28) : Color.FromArgb(52, 34, 24);
            Color woodBot = dimColorPenalty ? Color.FromArgb(24, 22, 20) : Color.FromArgb(32, 20, 14);
            using (LinearGradientBrush woodBrush = new LinearGradientBrush(new Rectangle(0, 0, w, h), woodTop, woodBot, LinearGradientMode.Vertical))
                g.FillRectangle(woodBrush, 0, 0, w, h);

            using (Pen grainPen = new Pen(Color.FromArgb(24, 15, 10), 1.5f))
            {
                for (int y = 26; y < h; y += 34)
                    g.DrawBezier(grainPen, 0, y, w * 0.33f, y - 5, w * 0.66f, y + 6, w, y - 2);
            }

            if (currentPhase == DayPhase.MerchantEvening)
            {
                Rectangle nightBox = new Rectangle(125, 36, 350, 96);
                using (SolidBrush nightBg = new SolidBrush(Color.FromArgb(24, 22, 28)))
                    g.FillRectangle(nightBg, nightBox);
                g.DrawRectangle(GdiCache.BorderGold1, nightBox);
                g.DrawString("BÀN LÀM VIỆC ĐÃ THU DỌN", GdiCache.Consolas11Bold, Brushes.Gold, 195, 52);
                g.DrawString("Trao đổi xong với Lão Thương Nhân,\nhãy bấm nút bên dưới để nghỉ ngơi.", GdiCache.Segoe9Regular, Brushes.Silver, 178, 80);
                EndPerfMeasure();
                return;
            }

            Rectangle cloth = new Rectangle(115, 128, 325, 228);
            g.FillRectangle(GdiCache.ClothBrush, cloth);
            g.DrawRectangle(GdiCache.ClothBorderPen, cloth);
            g.DrawRectangle(GdiCache.ClothStitchPen, cloth.X + 8, cloth.Y + 8, cloth.Width - 16, cloth.Height - 16);

            if (selectedSlot >= 0 && selectedSlot < DailyShelfPlants.Count)
            {
                var inst = DailyShelfPlants[selectedSlot];
                int effectiveEye = GetEffectiveEyeLevel(true);
                DrawWorkbenchPlantSprite(g, inst.Def, 277, 352, 1.15f, effectiveEye);

                string slotTag = $"CHẬU #{selectedSlot + 1}";
                g.DrawString(slotTag, GdiCache.Consolas95Bold, Brushes.Gold, 128, 140);
            }
            else
            {
                g.DrawString("Khăn vải trống\n(Mở tủ CÂY để chọn chậu)", GdiCache.Consolas95Italic, GdiCache.InkDark, 185, 215);
            }

            Rectangle noteStripRect = new Rectangle(12, 10, w - 24, 48);
            using (SolidBrush stripBg = new SolidBrush(Color.FromArgb(228, 216, 190)))
                g.FillRectangle(stripBg, noteStripRect);
            g.DrawRectangle(GdiCache.BorderGold1, noteStripRect);

            string bannerText = string.IsNullOrWhiteSpace(currentInspectNote)
                ? ((selectedSlot >= 0 && selectedSlot < DailyShelfPlants.Count)
                    ? GetEyeInspectBanner(selectedSlot, GetEffectiveEyeLevel(true))
                    : "Bàn làm việc trống.")
                : currentInspectNote;

            g.DrawString(bannerText, GdiCache.Segoe86Bold, GdiCache.InkDark, new RectangleF(noteStripRect.X + 8, noteStripRect.Y + 6, noteStripRect.Width - 16, noteStripRect.Height - 10));
            EndPerfMeasure();
        }

        private void DrawDetailedPlant(Graphics g, PlantDef p, int cx, int baseY, float scale, int eyeLevel)
        {
            Color col = p.FlowerColor;
            if (eyeLevel >= 1 || dimColorPenalty)
            {
                int gray = (int)(col.R * 0.3 + col.G * 0.59 + col.B * 0.11);
                col = Color.FromArgb(gray, gray, gray);
            }

            Color potCol = p.PotType == "terracotta" ? Color.FromArgb(168, 78, 48)
                : (p.PotType == "porcelain" ? Color.FromArgb(158, 166, 174) : Color.FromArgb(52, 52, 58));

            if (eyeLevel >= 2 || dimColorPenalty)
            {
                int pg = (int)(potCol.R * 0.3 + potCol.G * 0.59 + potCol.B * 0.11);
                potCol = Color.FromArgb(pg, pg, pg);
            }

            int pw = (int)(54 * scale), ph = (int)(44 * scale);
            Point[] potPts =
            {
                new Point(cx - pw / 2, baseY - ph),
                new Point(cx + pw / 2, baseY - ph),
                new Point(cx + (int)(pw * 0.38f), baseY),
                new Point(cx - (int)(pw * 0.38f), baseY)
            };

            g.FillEllipse(GdiCache.Shadow90, cx - pw / 2 - 4, baseY - 6, pw + 8, 12);
            using (SolidBrush pb = new SolidBrush(potCol))
                g.FillPolygon(pb, potPts);
            g.DrawPolygon(Pens.Black, potPts);
            g.FillRectangle(Brushes.Black, cx - pw / 2 - 3, baseY - ph - 4, pw + 6, (int)(6 * scale));

            int stemTopY = baseY - ph - (int)(62 * scale);
            using (Pen stemPen = new Pen(eyeLevel >= 1 ? Color.DimGray : Color.FromArgb(54, 88, 46), 3.2f * scale))
                g.DrawLine(stemPen, cx, baseY - ph, cx, stemTopY + 10);

            using (SolidBrush fb = new SolidBrush(col))
            {
                if (p.Id == "ChuongMu" || p.Id == "LeBiec")
                {
                    Point[] bell = { new Point(cx, stemTopY), new Point(cx - (int)(18 * scale), stemTopY + (int)(28 * scale)), new Point(cx + (int)(18 * scale), stemTopY + (int)(28 * scale)) };
                    g.FillPolygon(fb, bell);
                    g.DrawPolygon(Pens.Black, bell);
                }
                else if (p.Id == "ThuyTinh" || p.Id == "BangTam")
                {
                    Point[] crystal = { new Point(cx, stemTopY - (int)(12 * scale)), new Point(cx + (int)(16 * scale), stemTopY + (int)(10 * scale)), new Point(cx, stemTopY + (int)(32 * scale)), new Point(cx - (int)(16 * scale), stemTopY + (int)(10 * scale)) };
                    g.FillPolygon(fb, crystal);
                    g.DrawPolygon(Pens.Black, crystal);
                    g.DrawLine(Pens.White, cx, stemTopY - (int)(8 * scale), cx, stemTopY + (int)(28 * scale));
                }
                else if (p.Id == "HongDai" || p.Id == "VongUu")
                {
                    for (int layer = 3; layer >= 1; layer--)
                    {
                        int r = (int)(layer * 7.5f * scale);
                        g.FillEllipse(fb, cx - r, stemTopY + 8 - r, r * 2, r * 2);
                        g.DrawEllipse(Pens.Black, cx - r, stemTopY + 8 - r, r * 2, r * 2);
                    }
                }
                else if (p.Id == "GaiMatMeo" || p.Id == "HuyetDu")
                {
                    for (int a = 0; a < 6; a++)
                    {
                        double rad = a * Math.PI / 3.0;
                        int px = cx + (int)(Math.Cos(rad) * 16 * scale);
                        int py = stemTopY + 8 + (int)(Math.Sin(rad) * 16 * scale);
                        g.FillEllipse(fb, px - (int)(7 * scale), py - (int)(7 * scale), (int)(14 * scale), (int)(14 * scale));
                        g.DrawEllipse(Pens.Black, px - (int)(7 * scale), py - (int)(7 * scale), (int)(14 * scale), (int)(14 * scale));
                    }
                    g.FillEllipse(Brushes.DarkGoldenrod, cx - (int)(6 * scale), stemTopY + 2, (int)(12 * scale), (int)(12 * scale));
                }
                else
                {
                    int r = (int)(11 * scale);
                    g.FillEllipse(fb, cx - r - 6, stemTopY, r * 2, r * 2);
                    g.FillEllipse(fb, cx - r + 6, stemTopY, r * 2, r * 2);
                    g.FillEllipse(fb, cx - r, stemTopY - 6, r * 2, r * 2);
                    g.FillEllipse(fb, cx - r, stemTopY + 6, r * 2, r * 2);
                    g.DrawEllipse(Pens.Black, cx - r, stemTopY, r * 2, r * 2);
                }
            }

            if (eyeLevel >= 2)
            {
                int approxSize = (int)(120 * scale);
                Rectangle noiseArea = new Rectangle(cx - approxSize / 2, stemTopY - (int)(20 * scale), approxSize, baseY - stemTopY + (int)(20 * scale));
                int noiseSeed = selectedSlot * 131 + (Environment.TickCount / 140);
                DrawEyeNoiseOverlay(g, noiseArea, noiseSeed, heavyNoise: true);
            }
        }
    }
}