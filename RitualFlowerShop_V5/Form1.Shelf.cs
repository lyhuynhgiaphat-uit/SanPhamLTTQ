using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace RitualFlowerShop_V5
{
    partial class Form1
    {
        private bool isUpdatingNoteBox = false;

        private void SetNoteBoxTextSafe(string text)
        {
            isUpdatingNoteBox = true;
            try
            {
                string safeText = text ?? string.Empty;
                txtNoteBox.Text = safeText;
                txtNoteBox.SelectionStart = safeText.Length;
                txtNoteBox.SelectionLength = 0;
                txtNoteBox.ScrollToCaret();
            }
            finally
            {
                isUpdatingNoteBox = false;
                txtNoteBox.Invalidate();
            }
        }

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
            SetNoteBoxTextSafe(DailyShelfPlants[idx].PlayerNote);
            isShelfOpen = false;
            pnlShelfOverlay.Visible = false;

            tempPrismBoost = false;
            tempSmellBoost = false;
            tempSoundBoost = false;
            tempOilBoost = false;

            int effectiveEye = GetEffectiveEyeLevel(true);
            currentInspectNote = GetEyeInspectBanner(idx, effectiveEye);
            UpdateWorkbenchControlsVisibility();
            picWorkbench.Invalidate();
            UpdateLiveDebugInfo(force: true);
        }

        private void RefreshShelfSlotTexts()
        {
            pnlShelfOverlay.SuspendLayout();
            for (int i = 0; i < shelfSlotButtons.Count; i++)
            {
                if (i < DailyShelfPlants.Count)
                {
                    var inst = DailyShelfPlants[i];
                    string note = inst.PlayerNote ?? string.Empty;
                    string newText = string.IsNullOrWhiteSpace(note)
                        ? $"Chậu #{i + 1}"
                        : $"#{i + 1}: {note}";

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
            int shelfEye = tempPrismBoost ? 0 : GetEffectiveEyeLevel(false);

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
            if (def != null && SpriteManager.TryGetPlantSprite(def.Id, out Image sprite) && sprite != null)
            {
                int size = Math.Min(w, h) - 42;
                if (size < 16) size = 16;
                int x = (w - size) / 2;
                int y = h - size - 28;
                Rectangle potRect = new Rectangle(x, y, size, size);

                // LV2: Không vẽ cây, phủ nhiễu nặng (mất hình dạng)
                if (shelfEye >= 2)
                {
                    int noiseSeed = idx * 97 + (Environment.TickCount / 140);
                    DrawEyeNoiseOverlay(g, potRect, noiseSeed, heavyNoise: true);
                    return;
                }

                // LV1: Sprite đen trắng sắc nét + hiệu ứng rè nhẹ
                if (shelfEye == 1)
                {
                    using (var attrs = new ImageAttributes())
                    {
                        attrs.SetColorMatrix(ColorAdjustment.MakeSaturationMatrix(0f));
                        SpriteManager.DrawPixelImage(g, sprite, potRect, attrs);
                    }

                    int lv1Seed = idx * 97 + (Environment.TickCount / 180);
                    DrawEyeLv1StaticOverlay(g, potRect, lv1Seed);
                    return;
                }

                // LV0: Sprite gốc
                SpriteManager.DrawPixelImage(g, sprite, potRect);
                return;
            }

            if (shelfEye >= 2)
            {
                Rectangle fallbackRect = new Rectangle(w / 2 - 28, h - 76, 56, 56);
                int noiseSeed = idx * 97 + (Environment.TickCount / 140);
                DrawEyeNoiseOverlay(g, fallbackRect, noiseSeed, heavyNoise: true);
                return;
            }

            SetupHighQualityGraphics(g);
            DrawDetailedPlant(g, def, w / 2, h - 28, 0.72f, shelfEye);

            if (shelfEye == 1)
            {
                Rectangle fallbackRect = new Rectangle(w / 2 - 28, h - 76, 56, 56);
                int lv1Seed = idx * 97 + (Environment.TickCount / 180);
                DrawEyeLv1StaticOverlay(g, fallbackRect, lv1Seed);
            }
        }
    }
}