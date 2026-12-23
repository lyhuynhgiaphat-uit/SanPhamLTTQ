using System;
using System.Drawing;
using System.Windows.Forms;

namespace RitualFlowerShop_V5
{
    partial class Form1
    {
        private bool isMerchantShopOpen = false;

        private bool IsDay3MerchantFinaleBlocked()
        {
            return isDay3MerchantFinale || currentDay >= MAX_DEMO_DAYS;
        }

        private void DisposeControlsRecursive(Control parent)
        {
            if (parent == null) return;
            for (int i = parent.Controls.Count - 1; i >= 0; i--)
            {
                Control child = parent.Controls[i];
                parent.Controls.RemoveAt(i);
                DisposeControlsRecursive(child);
                child.Dispose();
            }
        }

        private void EnterMerchantEvening(bool saveOnEnter = true)
        {
            if (!isSessionActive) return;

            if (IsDay3MerchantFinaleBlocked())
            {
                EnterDay3MerchantFinale();
                return;
            }

            ClearSpeechOverride();
            currentPhase = DayPhase.MerchantEvening;
            isMerchantShopOpen = true;
            btnDoorLetter.Visible = false;
            btnSkipPrep.Visible = false;

            if (pnlDay3KeyShopPanel != null) pnlDay3KeyShopPanel.Visible = false;
            if (btnCloseShopForEnding != null) btnCloseShopForEnding.Visible = false;

            BuildMerchantShopCards();
            pnlMerchantShopOverlay.Visible = true;
            pnlMerchantShopOverlay.BringToFront();

            UpdateWorkbenchControlsVisibility();
            InvalidateAllGameplayCanvases();
            if (saveOnEnter)
                AutoSaveGame($"[Auto-Saved V5: Đêm Thương Nhân Ngày {currentDay}]");
            UpdateLiveDebugInfo(force: true);
        }

        private void OpenMerchantShop()
        {
            if (!isSessionActive || IsDay3MerchantFinaleBlocked())
            {
                CloseMerchantShop();
                return;
            }

            isMerchantShopOpen = true;
            BuildMerchantShopCards();
            if (pnlMerchantShopOverlay != null)
            {
                pnlMerchantShopOverlay.Visible = true;
                pnlMerchantShopOverlay.BringToFront();
            }
        }

        private void CloseMerchantShop()
        {
            isMerchantShopOpen = false;
            if (pnlMerchantShopOverlay != null)
                pnlMerchantShopOverlay.Visible = false;
        }

        private void ToggleMerchantShopByHotkey()
        {
            if (IsDay3MerchantFinaleBlocked())
            {
                CloseMerchantShop();
                return;
            }

            if (isMerchantShopOpen)
                CloseMerchantShop();
            else
                OpenMerchantShop();
        }

        private void BuildMerchantShopCards()
        {
            if (pnlMerchantShopOverlay == null) return;

            pnlMerchantShopOverlay.SuspendLayout();
            DisposeControlsRecursive(pnlMerchantShopOverlay);

            if (IsDay3MerchantFinaleBlocked())
            {
                pnlMerchantShopOverlay.Visible = false;
                pnlMerchantShopOverlay.ResumeLayout(false);
                return;
            }

            Label lblTitle = new Label
            {
                Text = $"GIAN HÀNG ĐÊM KHUYA — TÚI TIỀN: {coins} XU",
                Location = new Point(16, 12),
                AutoSize = true,
                ForeColor = System.Drawing.Color.Gold,
                Font = GdiCache.Consolas105Bold
            };

            Button btnDoneShopping = new Button
            {
                Text = "Xong giao dịch (Đóng sạp)",
                Location = new Point(382, 8),
                Size = new Size(202, 28),
                BackColor = System.Drawing.Color.FromArgb(65, 88, 68),
                ForeColor = System.Drawing.Color.White,
                Font = GdiCache.Consolas85Bold,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnDoneShopping.Click += (s, e) =>
            {
                CloseMerchantShop();
                AutoSaveGame();
                UpdateLiveDebugInfo(force: true);
            };

            pnlMerchantShopOverlay.Controls.AddRange(new Control[] { lblTitle, btnDoneShopping });

            int cardIdx = 0;
            foreach (var item in SubItems)
            {
                if (item.Price <= 0 && item.Id != "BrassChime") continue;
                int actualPrice = item.Id == "BrassChime" ? 18 : item.Price;
                if (!item.IsConsumable && item.IsOwned) continue;

                Panel card = new Panel
                {
                    Location = new Point(16, 46 + cardIdx * 78),
                    Size = new Size(568, 70),
                    BackColor = System.Drawing.Color.FromArgb(40, 32, 42),
                    BorderStyle = BorderStyle.FixedSingle
                };

                string qtyLabel = item.IsConsumable ? $" (Đang có: {item.StockCount})" : " (Vĩnh viễn)";
                Label lblName = new Label
                {
                    Text = $"{item.Name}{qtyLabel} — {actualPrice} Xu",
                    Location = new Point(10, 6),
                    AutoSize = true,
                    ForeColor = System.Drawing.Color.Wheat,
                    Font = GdiCache.Consolas95Bold
                };

                Label lblDesc = new Label
                {
                    Text = item.MerchantPitch,
                    Location = new Point(10, 27),
                    Size = new Size(430, 36),
                    ForeColor = System.Drawing.Color.Silver,
                    Font = GdiCache.Segoe85Regular
                };

                Button btnBuy = new Button
                {
                    Text = coins >= actualPrice ? "MUA" : "THIẾU XU",
                    Location = new Point(452, 16),
                    Size = new Size(102, 36),
                    BackColor = coins >= actualPrice ? System.Drawing.Color.FromArgb(52, 108, 68) : System.Drawing.Color.FromArgb(62, 52, 52),
                    ForeColor = System.Drawing.Color.White,
                    Font = GdiCache.Consolas9Bold,
                    FlatStyle = FlatStyle.Flat,
                    Enabled = coins >= actualPrice,
                    Cursor = Cursors.Hand
                };
                btnBuy.Click += (s, e) =>
                {
                    if (coins < actualPrice) return;
                    coins -= actualPrice;
                    item.IsOwned = true;
                    if (item.IsConsumable) item.StockCount++;
                    else if (item.DailyChargesMax > 0) item.DailyChargesLeft = item.DailyChargesMax;

                    RefreshItemButtons();
                    picPlayerCard.Invalidate();
                    BuildMerchantShopCards();
                    AutoSaveGame();
                    UpdateLiveDebugInfo(force: true);
                };

                card.Controls.AddRange(new Control[] { lblName, lblDesc, btnBuy });
                pnlMerchantShopOverlay.Controls.Add(card);
                cardIdx++;
            }

            if (cardIdx == 0)
            {
                Label lblEmpty = new Label
                {
                    Text = "Bạn đã mua toàn bộ bảo vật đặc biệt của Lão Thương Nhân!",
                    Location = new Point(95, 165),
                    AutoSize = true,
                    ForeColor = System.Drawing.Color.MediumAquamarine,
                    Font = GdiCache.Consolas10Bold
                };
                pnlMerchantShopOverlay.Controls.Add(lblEmpty);
            }

            pnlMerchantShopOverlay.ResumeLayout(true);
        }
    }
}