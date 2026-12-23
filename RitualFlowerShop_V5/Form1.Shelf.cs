using System;
using System.Drawing;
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
                

                if (shelfEye == 1)
                {
                    using (var veil = new SolidBrush(System.Drawing.Color.FromArgb(135, 20, 20, 100)))
                    {                      
                        using (var attrs = new ImageAttributes())
                        {
                            attrs.SetColorMatrix(ColorAdjustment.MakeSaturationMatrix(0));
                            GameDatabase.DrawPixelImage(g, sprite, new Rectangle(x, y, size, size), attrs);
                        }
                    }
                }
                else if (shelfEye >=2)
                {
                    using (var veil = new SolidBrush(System.Drawing.Color.FromArgb(255, 45, 45, 50)))
                    {
                        g.FillRectangle(veil, x, y, size, size);
                    }
                }
                else
                {
                    GameDatabase.DrawPixelImage(g, sprite, new Rectangle(x, y, size, size));
                }   
                return;
            }

            if (shelfEye >= 2)
            {
                g.DrawString("?", GdiCache.Consolas14Bold, Brushes.DimGray, w / 2 - 10, h / 2 - 22);
                return;
            }

            SetupHighQualityGraphics(g);
            DrawDetailedPlant(g, def, w / 2, h - 26, 0.72f, shelfEye);
        }
    }
}