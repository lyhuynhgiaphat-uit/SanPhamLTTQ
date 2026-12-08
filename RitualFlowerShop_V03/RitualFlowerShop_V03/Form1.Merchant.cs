using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RitualFlowerShop_V03
{
    public partial class Form1
    {
        private void BuildMerchantShopOverlay()
        {
            pnlMerchantShopOverlay = new Panel
            {
                Location = new Point(88, 48),
                Size = new Size(600, 370),
                BackColor = Color.FromArgb(30, 22, 28),
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false
            };
            this.Controls.Add(pnlMerchantShopOverlay);
        }

        // Thương nhân tới cuối ngày: Bàn trống không hiện cây, chỉ hiện nút đi ngủ; bấm vào Thương nhân mới mở quầy hàng
        private void EnterMerchantEvening()
        {
            currentPhase = DayPhase.MerchantEvening;
            isMerchantShopOpen = false;
            isShelfOpen = false;
            selectedSlot = -1;
            pnlShelfOverlay.Visible = false;
            pnlMerchantShopOverlay.Visible = false;
            btnSkipPrep.Visible = false;
            btnDoorLetter.Visible = false;

            merchantDialogue = currentDay == 1
                ? "\"Chào cậu chủ tiệm... Đêm sương xuống lạnh rồi, cửa tiệm hôm nay vẫn yên ổn chứ?\""
                : "\"Lại gặp nhau rồi... Gió đêm nay độc hơn hôm qua nhiều, ta vừa nhập thêm vài thứ hàng mới trong bọc hành lý đây.\"";

            UpdateWorkbenchControlsVisibility();
            picWorkbench.Invalidate();
            picCustomerWindow.Invalidate();
            pnlTopStatus.Invalidate();
        }

        private void OpenMerchantShopWindow()
        {
            isMerchantShopOpen = true;
            pnlMerchantShopOverlay.Controls.Clear();

            Label lblShopHeader = new Label
            {
                Text = "QUẦY HÀNG LỮ HÀNH ĐÊM",
                Location = new Point(18, 14),
                AutoSize = true,
                ForeColor = Color.Gold,
                Font = new Font("Consolas", 10.5f, FontStyle.Bold)
            };
            Button btnCloseShop = new Button
            {
                Text = "Rời quầy hàng",
                Location = new Point(445, 10),
                Size = new Size(135, 28),
                BackColor = Color.FromArgb(75, 42, 42),
                ForeColor = Color.Wheat,
                Font = new Font("Consolas", 8.5f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCloseShop.Click += (s, e) =>
            {
                isMerchantShopOpen = false;
                pnlMerchantShopOverlay.Visible = false;
                picWorkbench.Invalidate();
            };
            pnlMerchantShopOverlay.Controls.AddRange(new Control[] { lblShopHeader, btnCloseShop });

            List<string> shopPoolIds = new List<string> { "MintDrops", "MedicatedOil" };
            if (currentDay >= 2) shopPoolIds.Add("BlottingPaper");

            int cardY = 54;
            foreach (string id in shopPoolIds)
            {
                var item = SubItems.First(x => x.Id == id);
                Button btnBuy = new Button
                {
                    Location = new Point(22, cardY),
                    Size = new Size(552, 66),
                    BackColor = Color.FromArgb(48, 36, 46),
                    ForeColor = Color.Wheat,
                    Font = new Font("Consolas", 10.5f, FontStyle.Bold),
                    Text = $"{item.Name}  —  {item.Price} Xu  (Đang giữ: {item.StockCount})",
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                btnBuy.FlatAppearance.BorderColor = Color.FromArgb(145, 110, 65);

                btnBuy.MouseEnter += (s, e) =>
                {
                    merchantDialogue = $"\"{item.MerchantPitch}\"";
                    picCustomerWindow.Invalidate();
                };

                btnBuy.Click += (s, e) =>
                {
                    if (coins < item.Price)
                    {
                        merchantDialogue = $"\"Túi ngươi chỉ còn {coins} Xu, chưa đủ {item.Price} Xu cho món này đâu.\"";
                        picCustomerWindow.Invalidate();
                        return;
                    }
                    coins -= item.Price;
                    item.IsOwned = true;
                    item.StockCount++;
                    btnBuy.Text = $"{item.Name}  —  {item.Price} Xu  (Đang giữ: {item.StockCount})";
                    merchantDialogue = "\"Giao dịch sòng phẳng. Cứ giữ lấy mà phòng thân.\"";
                    RefreshItemButtons();
                    pnlTopStatus.Invalidate();
                    picCustomerWindow.Invalidate();
                };

                pnlMerchantShopOverlay.Controls.Add(btnBuy);
                cardY += 76;
            }

            pnlMerchantShopOverlay.Visible = true;
            pnlMerchantShopOverlay.BringToFront();
        }

    }
}
