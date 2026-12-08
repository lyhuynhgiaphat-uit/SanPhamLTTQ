using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace RitualFlowerShop_V5
{
    partial class Form1
    {
        private static readonly Regex PlantColorRegex = new Regex(@"\b(trắng ngà|trắng bạc|trắng đục|vàng nhạt|vàng|xám tro|đỏ thẫm|đỏ tươi|đỏ cam|đỏ san hô|đỏ|xanh lam|trong suốt|cháy đen)\b", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex PotColorRegex = new Regex(@"\b(đất nung đỏ|đất nung|sứ xám lạnh|sứ xám|đá đen thô|đá đen)\b", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private string GetVisualInspectText(PlantDef plant, int effectiveEye)
        {
            if (effectiveEye <= 0)
                return $"[XEM]: {plant.LookDesc}";

            if (effectiveEye >= 3)
                return "[MÙ HÌNH DÁNG]: Làn sương nhiễu đặc quánh che khuất hoàn toàn hình dáng lẫn màu sắc của cây! (Dùng Kính Lọc Quang Phổ)";

            string text = PlantColorRegex.Replace(plant.LookDesc, "[xám mờ]");

            if (effectiveEye == 1)
                return $"[XEM - MẤT MÀU CÂY]: {text}";

            text = PotColorRegex.Replace(text, "[chậu xám]");
            return $"[XEM - MẤT MÀU CÂY & CHẬU]: {text}";
        }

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

            switch (sense)
            {
                case "look":
                    int effectiveEye = GetEffectiveEyeLevel(true);
                    currentInspectNote = GetVisualInspectText(plant, effectiveEye);
                    break;
                case "smell":
                    bool isNoseBlocked = debuffNoSmell && !tempSmellBoost;
                    currentInspectNote = isNoseBlocked
                        ? "[MẤT KHỨU GIÁC]: Không ngửi thấy mùi gì! (Dùng Thuốc Nhỏ Bạc Hà để thông mũi)"
                        : $"[NGỬI]: {plant.SmellDesc}";
                    break;
                case "listen":
                    bool isEarBlocked = debuffNoSound && !tempSoundBoost;
                    currentInspectNote = isEarBlocked
                        ? "[Ù TAI]: Không nghe rõ tiếng động! (Dùng Thuốc Nhỏ Bạc Hà để thông tai)"
                        : $"[NGHE]: {plant.SoundDesc}";
                    break;
                case "touch":
                    bool isHandBlocked = debuffNoTouch && !tempOilBoost;
                    currentInspectNote = isHandBlocked
                        ? "[TÊ TAY]: Đầu ngón tay mất cảm giác! (Dùng Dầu Gió để hồi phục xúc giác)"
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
                itemSlotButtons[i].BackColor = ready ? Color.FromArgb(48, 42, 54) : Color.FromArgb(30, 28, 32);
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
            using (SolidBrush bgB = new SolidBrush(Color.FromArgb(20, 18, 22)))
                g.FillRectangle(bgB, barBg);

            float ratio = 1f;
            Color barCol = Color.FromArgb(85, 185, 110);

            if (it.IsConsumable)
            {
                ratio = it.StockCount > 0 ? 1f : 0f;
                barCol = it.StockCount > 0 ? Color.FromArgb(185, 155, 75) : Color.DimGray;
            }
            else if (it.CooldownMax > 0 && it.CurrentCooldown > 0)
            {
                ratio = (float)it.CurrentCooldown / it.CooldownMax;
                barCol = Color.FromArgb(215, 145, 55);
            }
            else if (it.DailyChargesMax > 0)
            {
                ratio = (float)it.DailyChargesLeft / it.DailyChargesMax;
                barCol = ratio > 0 ? Color.FromArgb(90, 165, 220) : Color.DimGray;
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
                tempPrismBoost = true;
                item.CurrentCooldown = item.CooldownMax;
                currentInspectNote = "Đã đưa chậu hoa qua Kính Lọc Quang Phổ — hình dáng và màu sắc thật hiện rõ.";
                picWorkbench.Invalidate();
            }
            else if (item.Id == "MintDrops")
            {
                string targetSense = "";
                foreach (var s in smellSoundDebuffOrder)
                {
                    if (s == "sound" && debuffNoSound && !tempSoundBoost) { targetSense = "sound"; break; }
                    if (s == "smell" && debuffNoSmell && !tempSmellBoost) { targetSense = "smell"; break; }
                }

                if (targetSense == "sound")
                {
                    tempSoundBoost = true;
                    currentInspectNote = "Đã nhỏ Thuốc Nhỏ Bạc Hà vào tai — thính giác bị ù trước đó đã thông rõ.";
                }
                else if (targetSense == "smell")
                {
                    tempSmellBoost = true;
                    currentInspectNote = "Đã nhỏ Thuốc Nhỏ Bạc Hà vào mũi — khứu giác bị mất trước đó đã phục hồi.";
                }
                else
                {
                    tempSoundBoost = true;
                    tempSmellBoost = true;
                    currentInspectNote = "Đã dùng Thuốc Nhỏ Bạc Hà — mũi và tai đều thông thoáng.";
                }

                item.StockCount--;
                picWorkbench.Invalidate();
            }
            else if (item.Id == "MedicatedOil")
            {
                tempOilBoost = true;
                item.StockCount--;
                currentInspectNote = "Đã thoa Dầu Gió — đầu ngón tay ấm nóng trở lại, xúc giác đã hồi phục.";
                picWorkbench.Invalidate();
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
                currentInspectNote = "Đã dùng Giấy Thấm Mực Cổ — vết mực đen trên trang sách đã được hút sạch.";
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
                BackColor = Color.FromArgb(32, 26, 30),
                ForeColor = Color.Wheat,
                MaximizeBox = false,
                MinimizeBox = false
            })
            {
                Label textLabel = new Label() { Left = 14, Top = 14, Width = 380, Height = 35, Text = text, Font = GdiCache.Segoe9Regular };
                TextBox textBox = new TextBox() { Left = 14, Top = 54, Width = 375, BackColor = Color.FromArgb(235, 224, 198), ForeColor = Color.Black, Font = GdiCache.Consolas95Regular };
                Button confirmation = new Button() { Text = "Chép vào sổ", Left = 270, Width = 118, Top = 88, Height = 30, BackColor = Color.FromArgb(52, 105, 68), FlatStyle = FlatStyle.Flat, DialogResult = DialogResult.OK };
                prompt.Controls.AddRange(new Control[] { textLabel, textBox, confirmation });
                prompt.AcceptButton = confirmation;
                return prompt.ShowDialog(this) == DialogResult.OK ? textBox.Text : "";
            }
        }
    }
}