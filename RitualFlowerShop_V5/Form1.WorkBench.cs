using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace RitualFlowerShop_V5
{
    partial class Form1
    {
        private void ClearWorkbenchSelection(string statusBanner)
        {
            selectedSlot = -1;
            txtNoteBox.Text = "";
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

            lblNoteTag.Visible = hasPlantOnTable;
            txtNoteBox.Visible = hasPlantOnTable;
            btnPackageAction.Visible = hasPlantOnTable;
            btnSleepAction.Visible = isEvening;
        }

        private void BtnPackageAction_Click(object sender, EventArgs e)
        {
            if (currentPhase != DayPhase.CustomerWaiting) return;
            if (selectedSlot < 0 || selectedSlot >= DailyShelfPlants.Count) return;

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
            btnPackageAction.Text = "ĐANG\nTHỬ...";
            picCustomerWindow.Invalidate();
            UpdateLiveDebugInfo(force: true);
        }

        private void DrawWorkbenchPlantSprite(Graphics g, PlantDef def, int centerX, int bottomY, float scale, int eyeLevel)
        {
            if (def != null && GameDatabase.TryGetPlantSprite(def.Id, out Image sprite) && sprite != null)
            {
                int targetHeight = (int)(165 * scale);
                if (targetHeight < 48) targetHeight = 48;

                float ratio = (float)sprite.Width / Math.Max(1, sprite.Height);
                int drawH = targetHeight;
                int drawW = (int)(drawH * ratio);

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
                GameDatabase.DrawPixelImage(g, sprite, destRect);

                if (eyeLevel == 1)
                {
                    using (var veil = new SolidBrush(System.Drawing.Color.FromArgb(135, 20, 20, 100)))
                    {
                        using (var attrs = new ImageAttributes())
                        {
                            attrs.SetColorMatrix(ColorAdjustment.MakeSaturationMatrix(0));
                            GameDatabase.DrawPixelImage(g, sprite, new Rectangle(x, y, drawW, drawH), attrs);
                        }
                    }
                }
                else if (eyeLevel >= 2)
                {
                    using (var veil = new SolidBrush(System.Drawing.Color.FromArgb(255, 45, 45, 50)))
                    {
                        g.FillRectangle(veil, x, y, drawW, drawH);
                    }
                }
                else
                {
                    GameDatabase.DrawPixelImage(g, sprite, new Rectangle(x, y, drawW, drawH));
                }
            return;
            }

            SetupHighQualityGraphics(g);
            DrawDetailedPlant(g, def, centerX, bottomY, scale, eyeLevel);
        }

        private void PicWorkbench_Paint(object sender, PaintEventArgs e)
        {
            BeginPerfMeasure();
            Graphics g = e.Graphics;
            SetupHighQualityGraphics(g);
            int w = picWorkbench.Width, h = picWorkbench.Height;

            System.Drawing.Color woodTop = dimColorPenalty ? System.Drawing.Color.FromArgb(34, 30, 28) : System.Drawing.Color.FromArgb(52, 34, 24);
            System.Drawing.Color woodBot = dimColorPenalty ? System.Drawing.Color.FromArgb(24, 22, 20) : System.Drawing.Color.FromArgb(32, 20, 14);
            using (LinearGradientBrush woodBrush = new LinearGradientBrush(new Rectangle(0, 0, w, h), woodTop, woodBot, LinearGradientMode.Vertical))
                g.FillRectangle(woodBrush, 0, 0, w, h);

            using (Pen grainPen = new Pen(System.Drawing.Color.FromArgb(24, 15, 10), 1.5f))
            {
                for (int y = 26; y < h; y += 34)
                    g.DrawBezier(grainPen, 0, y, w * 0.33f, y - 5, w * 0.66f, y + 6, w, y - 2);
            }

            if (currentPhase == DayPhase.MerchantEvening)
            {
                Rectangle nightBox = new Rectangle(125, 36, 350, 96);
                using (SolidBrush nightBg = new SolidBrush(System.Drawing.Color.FromArgb(24, 22, 28)))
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

                if (effectiveEye >= 3)
                {
                    using (GraphicsPath fogPath = new GraphicsPath())
                    {
                        fogPath.AddEllipse(195, 130, 165, 210);
                        using (PathGradientBrush pgb = new PathGradientBrush(fogPath))
                        {
                            pgb.CenterColor = System.Drawing.Color.FromArgb(215, 95, 95, 102);
                            pgb.SurroundColors = new[] { System.Drawing.Color.FromArgb(0, 95, 95, 102) };
                            g.FillPath(pgb, fogPath);
                        }
                    }
                    g.DrawString("[SƯƠNG MÙ CHE KHUẤT]", GdiCache.Consolas9Bold, Brushes.LightGray, 204, 222);
                }
                else
                {
                    DrawWorkbenchPlantSprite(g, inst.Def, 277, 352, 1.15f, effectiveEye);
                }

                string slotTag = $"CHẬU #{selectedSlot + 1}";
                g.DrawString(slotTag, GdiCache.Consolas95Bold, Brushes.Gold, 128, 140);
            }
            else
            {
                g.DrawString("Khăn vải trống\n(Mở tủ CÂY để chọn chậu)", GdiCache.Consolas95Italic, GdiCache.InkDark, 185, 215);
            }

            Rectangle noteStripRect = new Rectangle(12, 10, w - 24, 48);
            using (SolidBrush stripBg = new SolidBrush(System.Drawing.Color.FromArgb(228, 216, 190)))
                g.FillRectangle(stripBg, noteStripRect);
            g.DrawRectangle(GdiCache.BorderGold1, noteStripRect);
            g.DrawString(currentInspectNote, GdiCache.Segoe86Bold, GdiCache.InkDark, new RectangleF(noteStripRect.X + 8, noteStripRect.Y + 6, noteStripRect.Width - 16, noteStripRect.Height - 10));
            EndPerfMeasure();
        }

        private void DrawDetailedPlant(Graphics g, PlantDef p, int cx, int baseY, float scale, int eyeLevel)
        {
            System.Drawing.Color col = p.FlowerColor;
            if (eyeLevel >= 1 || dimColorPenalty)
            {
                int gray = (int)(col.R * 0.3 + col.G * 0.59 + col.B * 0.11);
                col = System.Drawing.Color.FromArgb(gray, gray, gray);
            }

            System.Drawing.Color potCol = p.PotType == "terracotta" ? System.Drawing.Color.FromArgb(168, 78, 48)
                : (p.PotType == "porcelain" ? System.Drawing.Color.FromArgb(158, 166, 174) : System.Drawing.Color.FromArgb(52, 52, 58));

            if (eyeLevel >= 2 || dimColorPenalty)
            {
                int pg = (int)(potCol.R * 0.3 + potCol.G * 0.59 + potCol.B * 0.11);
                potCol = System.Drawing.Color.FromArgb(pg, pg, pg);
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
            using (Pen stemPen = new Pen(eyeLevel >= 1 ? System.Drawing.Color.DimGray : System.Drawing.Color.FromArgb(54, 88, 46), 3.2f * scale))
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
        }
    }
}