using System;
using System.Drawing;

namespace RitualFlowerShop_V5
{
    partial class Form1
    {
        private void ToggleShelfOverlay()
        {
            if (currentPhase == DayPhase.MerchantEvening) return;
            isShelfOpen = !isShelfOpen;
            pnlShelfOverlay.Visible = isShelfOpen;
            SoundManager.PlayShelf();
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

            currentInspectNote = $"Đã đặt [Chậu #{idx + 1}] lên khăn vải. Dùng XEM / NGỬI / CHẠM / NGHE để kiểm tra.";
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
                    string newText = shelfEye >= 3 ? $"Chậu #{i + 1} [Mờ]" : tag;
                    if (shelfSlotButtons[i].Text != newText)
                        shelfSlotButtons[i].Text = newText;
                }
            }
            pnlShelfOverlay.ResumeLayout(true);
        }

        private void DrawMiniPotOnShelf(Graphics g, int idx, int w, int h)
        {
            if (idx < 0 || idx >= DailyShelfPlants.Count) return;
            int shelfEye = GetEffectiveEyeLevel(false);

            var def = DailyShelfPlants[idx].Def;
            if (def != null && GameDatabase.TryGetPlantSprite(def.Id, out Image sprite))
            {
                int size = Math.Min(w, h) - 34;
                if (size < 16) size = 16;
                int x = (w - size) / 2;
                int y = h - size - 24;
                GameDatabase.DrawPixelImage(g, sprite, new Rectangle(x, y, size, size));

                if (shelfEye >= 3)
                {
                    using (var veil = new SolidBrush(Color.FromArgb(135, 20, 20, 24)))
                    {
                        g.FillRectangle(veil, x, y, size, size);
                    }
                }
                return;
            }

            if (shelfEye >= 3)
            {
                g.DrawString("?", GdiCache.Consolas14Bold, Brushes.DimGray, w / 2 - 10, h / 2 - 22);
                return;
            }

            SetupHighQualityGraphics(g);
            DrawDetailedPlant(g, def, w / 2, h - 26, 0.72f, shelfEye);
        }
    }
}