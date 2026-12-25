using System.Drawing;
using System.Windows.Forms;

namespace RitualFlowerShop_V5
{
    partial class Form1
    {
        private void PerformInspect(string sense)
        {
            if (currentPhase == DayPhase.MerchantEvening) return;
            if (selectedSlot < 0 || selectedSlot >= DailyShelfPlants.Count)
            {
                currentInspectNote = "Chưa có chậu hoa nào trên khăn vải. Hãy bấm nút CÂY để chọn chậu.";
                picWorkbench.Invalidate();
                return;
            }
            var plant = DailyShelfPlants[selectedSlot].Def;
            int effectiveEye = GetEffectiveEyeLevel(true);

            switch (sense)
            {
                case "look":
                case "view":
                    if (effectiveEye >= 2)
                    {
                        currentInspectNote = $"[Chậu #{selectedSlot + 1} - MẮT LV2]: Bạn không thể nhận ra hình dáng của cây.";
                    }
                    else if (effectiveEye == 1)
                    {
                        currentInspectNote = $"[Chậu #{selectedSlot + 1} - MẮT LV1]: Bạn chỉ mơ hồ nhìn thấy bóng dáng của cây hoa. ({plant.LookDesc})";
                    }
                    else
                    {
                        currentInspectNote = $"[XEM]: {plant.LookDesc}";
                    }
                    break;
                case "smell":
                    bool isNoseBlocked = debuffNoSmell && !tempSmellBoost;
                    currentInspectNote = isNoseBlocked
                        ? $"[Chậu #{selectedSlot + 1} - MẤT KHỨU GIÁC]: Không ngửi thấy mùi gì! (Dùng Thuốc Nhỏ Bạc Hà để thông mũi)"
                        : $"[NGỬI]: {plant.SmellDesc}";
                    break;
                case "listen":
                    bool isEarBlocked = debuffNoSound && !tempSoundBoost;
                    currentInspectNote = isEarBlocked
                        ? $"[Chậu #{selectedSlot + 1} - Ù TAI]: Không nghe rõ tiếng động! (Dùng Thuốc Nhỏ Bạc Hà để thông tai)"
                        : $"[NGHE]: {plant.SoundDesc}";
                    break;
                case "touch":
                    bool isHandBlocked = debuffNoTouch && !tempOilBoost;
                    currentInspectNote = isHandBlocked
                        ? $"[Chậu #{selectedSlot + 1} - TÊ TAY]: Đầu ngón tay mất cảm giác! (Dùng Dầu Gió để hồi phục xúc giác)"
                        : $"[CHẠM]: {plant.TouchDesc}";
                    break;
            }
            picWorkbench.Invalidate();
        }

        private void RefreshItemButtons()
        {
            for (int i = 0; i < SubItems.Count; i++)
            {
                var it = SubItems[i];
                if (!it.IsOwned && (!it.IsConsumable || it.StockCount <= 0))
                {
                    itemSlotButtons[i].Visible = false;
                    continue;
                }

                itemSlotButtons[i].Visible = true;
                bool ready;
                if (it.IsConsumable)
                {
                    ready = it.StockCount > 0;
                    itemSlotButtons[i].Text = $"{it.Name} (x{it.StockCount})";
                }
                else
                {
                    ready = it.CooldownMax > 0 ? (it.CurrentCooldown == 0) : (it.DailyChargesLeft > 0);
                    itemSlotButtons[i].Text = it.Name;
                }

                itemSlotButtons[i].Enabled = ready;
                itemSlotButtons[i].BackColor = ready ? System.Drawing.Color.FromArgb(48, 42, 54) : System.Drawing.Color.FromArgb(30, 28, 32);
                itemSlotButtons[i].Invalidate();

                string tip = it.Id == "QuillPen"
                    ? "Viết ghi chú vĩnh viễn vào trang cuối Dược Điển (không bao giờ bị mực đen xóa)."
                    : it.HoverShortTip;
                mainToolTip.SetToolTip(itemSlotButtons[i], tip);
            }
        }

        private void DrawItemCooldownBar(Graphics g, Button btn, SubItemDef it)
        {
            if (!it.IsOwned) return;
            Rectangle barBg = new Rectangle(12, btn.Height - 9, btn.Width - 24, 5);
            using (SolidBrush bgB = new SolidBrush(System.Drawing.Color.FromArgb(20, 18, 22)))
                g.FillRectangle(bgB, barBg);

            float ratio = 1f;
            System.Drawing.Color barCol = System.Drawing.Color.FromArgb(85, 185, 110);

            if (it.IsConsumable)
            {
                ratio = it.StockCount > 0 ? 1f : 0f;
                barCol = it.StockCount > 0 ? System.Drawing.Color.FromArgb(185, 155, 75) : System.Drawing.Color.DimGray;
            }
            else if (it.CooldownMax > 0 && it.CurrentCooldown > 0)
            {
                ratio = (float)it.CurrentCooldown / it.CooldownMax;
                barCol = System.Drawing.Color.FromArgb(215, 145, 55);
            }
            else if (it.DailyChargesMax > 0)
            {
                ratio = (float)it.DailyChargesLeft / it.DailyChargesMax;
                barCol = ratio > 0 ? System.Drawing.Color.FromArgb(90, 165, 220) : System.Drawing.Color.DimGray;
            }

            int fillW = (int)(barBg.Width * ratio);
            if (fillW > 0)
            {
                using (SolidBrush fillB = new SolidBrush(barCol))
                    g.FillRectangle(fillB, barBg.X, barBg.Y, fillW, barBg.Height);
            }
        }

        private void UseSubItem(SubItemDef item)
        {
            if (!item.IsOwned) return;
            if (item.IsConsumable && item.StockCount <= 0) return;

            if (item.Id == "PrismLens")
            {
                eyeDebuffLevel = 0;
                tempPrismBoost = true;
                item.CurrentCooldown = item.CooldownMax;
                currentInspectNote = "Đã đưa chậu hoa qua Kính Lọc Quang Phổ — Mắt đã trở về Rõ.";
                RefreshShelfSlotTexts();
                picWorkbench.Invalidate();
                picPlayerCard.Invalidate();
            }
            else if (item.Id == "MintDrops")
            {
                bool hadSmellDebuff = debuffNoSmell && !tempSmellBoost;
                bool hadSoundDebuff = debuffNoSound && !tempSoundBoost;

                debuffNoSmell = false;
                debuffNoSound = false;
                tempSmellBoost = true;
                tempSoundBoost = true;

                if (hadSmellDebuff && hadSoundDebuff)
                    currentInspectNote = "Đã dùng Thuốc Nhỏ Bạc Hà — cả Mũi và Tai đều đã trở về Tốt.";
                else if (hadSmellDebuff)
                    currentInspectNote = "Đã dùng Thuốc Nhỏ Bạc Hà — Mũi đã trở về Tốt (Tai vẫn Tốt).";
                else if (hadSoundDebuff)
                    currentInspectNote = "Đã dùng Thuốc Nhỏ Bạc Hà — Tai đã trở về Tốt (Mũi vẫn Tốt).";
                else
                    currentInspectNote = "Đã dùng Thuốc Nhỏ Bạc Hà — Mũi và Tai đều Tốt.";

                item.StockCount--;
                picWorkbench.Invalidate();
                picPlayerCard.Invalidate();
            }
            else if (item.Id == "MedicatedOil")
            {
                debuffNoTouch = false;
                tempOilBoost = true;
                item.StockCount--;
                currentInspectNote = "Đã thoa Dầu Gió — Tay đã trở về Tốt.";
                picWorkbench.Invalidate();
                picPlayerCard.Invalidate();
            }
            else if (item.Id == "BlottingPaper")
            {
                if (!isBookOpen || bookSpread < 1 || bookSpread > 6)
                {
                    MessageBox.Show("Hãy mở Dược Điển tới cặp trang hoa bị mực đen che chữ trước khi dùng Giấy Thấm Mực Cổ.");
                    return;
                }
                int idx = (bookSpread - 1) * 2;
                AllEncyclopediaPlants[idx].IsTextCorrupted = false;
                AllEncyclopediaPlants[idx + 1].IsTextCorrupted = false;
                debuffLangVisual = false;
                item.StockCount--;
                currentInspectNote = "Đã dùng Giấy Thấm Mực Cổ — Sổ đã trở về Rõ.";
                picBookCanvas.Invalidate();
                picPlayerCard.Invalidate();
            }
            else if (item.Id == "BrassChime")
            {
                if (currentPhase != DayPhase.CustomerWaiting)
                {
                    MessageBox.Show("Chỉ có thể rung Chuông Gió Đồng Thau khi đang tiếp khách.");
                    return;
                }
                DailyCustomers[customerIndex].IsDialogueRestored = true;
                dimColorPenalty = true;
                item.DailyChargesLeft--;
                currentInspectNote = "Tiếng chuông ngân vang — vị khách đã nói rõ tên loài cây và nghi thức cần tìm.";
                RefreshShelfSlotTexts();
                picCustomerWindow.Invalidate();
                picWorkbench.Invalidate();
                picPlayerCard.Invalidate();
            }
            else if (item.Id == "QuillPen")
            {
                string input = PromptInputDialog("Bút Lông Ngỗng — Viết ghi chú vĩnh viễn vào lề sổ (Không bao giờ bị mực đen ăn mòn):", "Bút Lông Ngỗng");
                if (!string.IsNullOrWhiteSpace(input))
                {
                    PermanentQuillNotes.Add($"[Ngày {currentDay}] {input.Trim()}");
                    item.DailyChargesLeft--;
                    isBookOpen = true;
                    bookSpread = 7;
                    UpdateBookButtons();
                    picBookCanvas.Invalidate();
                }
            }

            RefreshItemButtons();
            AutoSaveGame();
            UpdateLiveDebugInfo(force: true);
        }

        private string PromptInputDialog(string text, string caption)
        {
            using (Form prompt = new Form()
            {
                Width = 420,
                Height = 165,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = caption,
                StartPosition = FormStartPosition.CenterParent,
                BackColor = System.Drawing.Color.FromArgb(32, 26, 30),
                ForeColor = System.Drawing.Color.Wheat,
                MaximizeBox = false,
                MinimizeBox = false
            })
            {
                Label textLabel = new Label() { Left = 14, Top = 14, Width = 380, Height = 35, Text = text, Font = GdiCache.Segoe9Regular };
                TextBox textBox = new TextBox() { Left = 14, Top = 54, Width = 375, BackColor = System.Drawing.Color.FromArgb(235, 224, 198), ForeColor = System.Drawing.Color.Black, Font = GdiCache.Consolas95Regular };
                Button confirmation = new Button() { Text = "Chép vào sổ", Left = 270, Width = 118, Top = 88, Height = 30, BackColor = System.Drawing.Color.FromArgb(52, 105, 68), FlatStyle = FlatStyle.Flat, DialogResult = DialogResult.OK };
                prompt.Controls.AddRange(new Control[] { textLabel, textBox, confirmation });
                prompt.AcceptButton = confirmation;
                return prompt.ShowDialog(this) == DialogResult.OK ? textBox.Text : "";
            }
        }
    }
}