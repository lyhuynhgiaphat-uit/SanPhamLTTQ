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
            if (isShelfOpen)
            {
                SoundManager.PlayShelf();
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
            for (int i = 0; i < shelfSlotButtons.Count; i++)
            {
                if (i < DailyShelfPlants.Count)
                {
                    var inst = DailyShelfPlants[i];
                    string tag = string.IsNullOrWhiteSpace(inst.PlayerNote) ? $"Chậu #{i + 1}" : $"#{i + 1}: {inst.PlayerNote}";
                    shelfSlotButtons[i].Text = shelfEye >= 3 ? $"Chậu #{i + 1} [Mờ]" : tag;
                    shelfSlotButtons[i].Invalidate();
                }
            }
        }

        private void DrawMiniPotOnShelf(Graphics g, int idx, int w, int h)
        {
            if (idx >= DailyShelfPlants.Count) return;
            SetupHighQualityGraphics(g);
            int shelfEye = GetEffectiveEyeLevel(false);

            if (shelfEye >= 3)
            {
                g.DrawString("?", GdiCache.Consolas14Bold, Brushes.DimGray, w / 2 - 10, h / 2 - 22);
                return;
            }
            DrawDetailedPlant(g, DailyShelfPlants[idx].Def, w / 2, h - 26, 0.72f, shelfEye);
        }
    }
}