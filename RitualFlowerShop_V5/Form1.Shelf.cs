using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace RitualFlowerShop_V5
{
    partial class Form1
    {
        private void ToggleShelfOverlay()
        {
            if (currentPhase == DayPhase.MerchantEvening) return;
            isShelfOpen = !isShelfOpen;
            SoundManager.PlayShelf();
            pnlShelfOverlay.Visible = isShelfOpen;
            if (isShelfOpen)
            {
                RefreshShelfSlotTexts();
                pnlShelfOverlay.BringToFront();
            }
            UpdateLiveDebugInfo(force: true);
        }

        private void OnShelfSlotClicked(int idx)
        {
            if (idx < 0 || idx >= DailyShelfPlants.Count) return;
            SoundManager.PlayChooseFlower();

            selectedSlot = idx;
            txtNoteBox.Text = DailyShelfPlants[idx].PlayerNote;
            isShelfOpen = false;
            pnlShelfOverlay.Visible = false;

            tempPrismBoost = false;
            tempSmellBoost = false;
            tempSoundBoost = false;
            tempOilBoost = false;

            currentInspectNote = $"Đã đặt [Chậu #{idx + 1}] lên khăn vải. So sánh hình dáng với Dược Điển và dùng NGỬI / CHẠM / NGHE.";
            UpdateWorkbenchControlsVisibility();
            picWorkbench.Invalidate();
            UpdateLiveDebugInfo(force: true);
        }

        private void RefreshShelfSlotTexts()
        {
            int shelfEye = GetEffectiveEyeLevel(false);
            pnlShelfOverlay.SuspendLayout();
            for (int i = 0; i < shelfSlotButtons.Count; i++)
            {
                if (i < DailyShelfPlants.Count)
                {
                    var inst = DailyShelfPlants[i];
                    string tag = string.IsNullOrWhiteSpace(inst.PlayerNote) ? $"Chậu #{i + 1}" : $"#{i + 1}: {inst.PlayerNote}";
                    string newText = shelfEye >= 2 ? $"Chậu #{i + 1} [Mờ]" : tag;
                    if (shelfSlotButtons[i].Text != newText)
                        shelfSlotButtons[i].Text = newText;
                }
            }
            pnlShelfOverlay.ResumeLayout(true);
        }

        private Rectangle GetShelfCellSourceRect(int idx, Image shelfImg)
        {
            const int cols = 4;
            const int rows = 2;
            int col = idx % cols;
            int row = idx / cols;

            int padX = (int)(shelfImg.Width * 0.068f);
            int padTop = (int)(shelfImg.Height * 0.095f);
            int padBottom = (int)(shelfImg.Height * 0.085f);

            int innerW = shelfImg.Width - padX * 2;
            int innerH = shelfImg.Height - padTop - padBottom;

            int cellW = innerW / cols;
            int cellH = innerH / rows;

            int inset = 2;
            return new Rectangle(
                padX + col * cellW + inset,
                padTop + row * cellH + inset,
                Math.Max(1, cellW - inset * 2),
                Math.Max(1, cellH - inset * 2)
            );
        }

        private void DrawMiniPotOnShelf(Graphics g, int idx, int w, int h)
        {
            if (idx < 0 || idx >= DailyShelfPlants.Count) return;
            int shelfEye = GetEffectiveEyeLevel(false);

            if (SpriteManager.TryGetShelfSprite(out Image shelfImg) && shelfImg != null)
            {
                Rectangle srcRect = GetShelfCellSourceRect(idx, shelfImg);
                Rectangle dstRect = new Rectangle(2, 2, Math.Max(1, w - 4), Math.Max(1, h - 22));

                var oldInterp = g.InterpolationMode;
                var oldOffset = g.PixelOffsetMode;
                var oldSmooth = g.SmoothingMode;

                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = PixelOffsetMode.Half;
                g.SmoothingMode = SmoothingMode.None;
                g.DrawImage(shelfImg, dstRect, srcRect, GraphicsUnit.Pixel);

                g.InterpolationMode = oldInterp;
                g.PixelOffsetMode = oldOffset;
                g.SmoothingMode = oldSmooth;
            }

            var def = DailyShelfPlants[idx].Def;
            if (def != null && SpriteManager.TryGetPlantSprite(def.Id, out Image sprite))
            {
                int size = Math.Min(w, h) - 42;
                if (size < 16) size = 16;
                int x = (w - size) / 2;
                int y = h - size - 28;

                if (shelfEye == 1)
                {
                    using (var attrs = new ImageAttributes())
                    {
                        attrs.SetColorMatrix(ColorAdjustment.MakeSaturationMatrix(0));
                        SpriteManager.DrawPixelImage(g, sprite, new Rectangle(x, y, size, size), attrs);
                    }
                    using (var veil = new SolidBrush(Color.FromArgb(95, 20, 20, 100)))
                    {
                        g.FillRectangle(veil, x, y, size, size);
                    }
                }
                else if (shelfEye >= 2)
                {
                    using (var veil = new SolidBrush(Color.FromArgb(220, 38, 34, 36)))
                    {
                        g.FillRectangle(veil, x, y, size, size);
                    }
                }
                else
                {
                    SpriteManager.DrawPixelImage(g, sprite, new Rectangle(x, y, size, size));
                }
                return;
            }

            if (shelfEye >= 2)
            {
                g.DrawString("?", GdiCache.Consolas14Bold, Brushes.DimGray, w / 2 - 10, h / 2 - 22);
                return;
            }

            SetupHighQualityGraphics(g);
            DrawDetailedPlant(g, def, w / 2, h - 28, 0.72f, shelfEye);
        }
    }
}