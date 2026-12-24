using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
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

            currentInspectNote = $"Đã đặt [Chậu #{idx + 1}] lên khăn vải. So sánh hình dáng với Dược Điển và dùng NGỬI / CHẠM / NGHE.";
            UpdateWorkbenchControlsVisibility();
            picWorkbench.Invalidate();
            UpdateLiveDebugInfo(force: true);
        }

        private void BtnPasteNote_Click(object sender, EventArgs e)
        {
            if (selectedSlot < 0 || selectedSlot >= DailyShelfPlants.Count) return;

            string pasted;
            try
            {
                if (!Clipboard.ContainsText()) return;
                pasted = (Clipboard.GetText() ?? string.Empty)
                    .Replace("\r", " ")
                    .Replace("\n", " ")
                    .Trim();
            }
            catch (ExternalException)
            {
                return;
            }

            if (string.IsNullOrEmpty(pasted)) return;

            int start = txtNoteBox.SelectionStart;
            int len = txtNoteBox.SelectionLength;
            string current = txtNoteBox.Text ?? string.Empty;
            string merged = current.Remove(start, len).Insert(start, pasted);

            isUpdatingNoteBox = true;
            try
            {
                txtNoteBox.Text = merged;
                txtNoteBox.SelectionStart = start + pasted.Length;
                txtNoteBox.SelectionLength = 0;
                txtNoteBox.ScrollToCaret();
            }
            finally
            {
                isUpdatingNoteBox = false;
                txtNoteBox.Invalidate();
            }

            txtNoteBox.Focus();

            DailyShelfPlants[selectedSlot].PlayerNote = merged;
            RefreshShelfSlotTexts();
            AutoSaveGame();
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

                if (shelfEye >= 1)
                {
                    // Cấp 1 & 2 đều vẽ sprite đen trắng
                    using (var attrs = new ImageAttributes())
                    {
                        attrs.SetColorMatrix(ColorAdjustment.MakeSaturationMatrix(0f));
                        SpriteManager.DrawPixelImage(g, sprite, potRect, attrs);
                    }

                    if (shelfEye == 1)
                    {
                        using (var veil = new SolidBrush(Color.FromArgb(95, 20, 20, 100)))
                        {
                            g.FillRectangle(veil, potRect);
                        }
                    }
                    else
                    {
                        // Cấp 2 trở lên: làm nhiễu (static noise + glitch) thay vì che kín
                        int noiseSeed = idx * 97 + (Environment.TickCount / 180);
                        DrawEyeNoiseOverlay(g, potRect, noiseSeed);
                    }
                }
                else
                {
                    SpriteManager.DrawPixelImage(g, sprite, potRect);
                }
                return;
            }

            SetupHighQualityGraphics(g);
            DrawDetailedPlant(g, def, w / 2, h - 28, 0.72f, shelfEye);
        }
    }
}