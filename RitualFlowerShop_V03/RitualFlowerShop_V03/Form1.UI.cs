using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace RitualFlowerShop_V03
{
    public partial class Form1
    {
        private void BuildLayout()
        {
            this.Text = "Tiệm Hoa Bên Bờ Quên Lãng - V0.6.3";
            this.Size = new Size(1280, 765);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(18, 15, 18);
            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.F12)
                {
                    pnlAdminPanel.Visible = !pnlAdminPanel.Visible;
                    pnlAdminPanel.BringToFront();
                }
            };

            // 1. TOP STATUS BAR
            pnlTopStatus = new Panel { Location = new Point(10, 6), Size = new Size(1244, 34), BackColor = Color.FromArgb(26, 22, 26) };
            btnSkipPrep = new Button
            {
                Text = "Mở cửa đón khách ngay",
                Location = new Point(1015, 3),
                Size = new Size(215, 28),
                BackColor = Color.FromArgb(65, 95, 70),
                ForeColor = Color.White,
                Font = new Font("Consolas", 9f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSkipPrep.Click += (s, e) => { if (currentPhase == DayPhase.PrepTime) StartCustomerPhase(); };
            pnlTopStatus.Controls.Add(btnSkipPrep);
            pnlTopStatus.Paint += PnlTopStatus_Paint;
            this.Controls.Add(pnlTopStatus);

            // 2. CỘT CÔNG CỤ BÊN TRÁI
            int toolX = 12, toolY = 48, toolSize = 68, toolGap = 8;
            btnToolShelf = CreateSideToolBtn("CÂY", new Point(toolX, toolY), toolSize, () => ToggleShelfOverlay());
            btnToolLook = CreateSideToolBtn("XEM", new Point(toolX, toolY + (toolSize + toolGap) * 1), toolSize, () => PerformInspect("look"));
            btnToolSmell = CreateSideToolBtn("NGỬI", new Point(toolX, toolY + (toolSize + toolGap) * 2), toolSize, () => PerformInspect("smell"));
            btnToolTouch = CreateSideToolBtn("CHẠM", new Point(toolX, toolY + (toolSize + toolGap) * 3), toolSize, () => PerformInspect("touch"));
            btnToolListen = CreateSideToolBtn("NGHE", new Point(toolX, toolY + (toolSize + toolGap) * 4), toolSize, () => PerformInspect("listen"));
            this.Controls.AddRange(new Control[] { btnToolShelf, btnToolLook, btnToolSmell, btnToolTouch, btnToolListen });

            // 3. KHUNG BÀN LÀM VIỆC (Trên - Trái)
            picWorkbench = new PictureBox
            {
                Location = new Point(88, 48),
                Size = new Size(600, 370),
                BackColor = Color.FromArgb(38, 26, 20),
                BorderStyle = BorderStyle.FixedSingle
            };
            picWorkbench.Paint += PicWorkbench_Paint;

            lblNoteTag = new Label { Text = "GHI CHÚ CHẬU:", Location = new Point(458, 145), AutoSize = true, BackColor = Color.FromArgb(35, 25, 20), ForeColor = Color.Wheat, Font = new Font("Consolas", 8.5f, FontStyle.Bold) };
            txtNoteBox = new TextBox
            {
                Location = new Point(458, 165),
                Size = new Size(128, 85),
                Multiline = true,
                BackColor = Color.FromArgb(235, 224, 198),
                ForeColor = Color.FromArgb(30, 22, 18),
                Font = new Font("Consolas", 9f),
                BorderStyle = BorderStyle.FixedSingle
            };
            txtNoteBox.TextChanged += (s, e) =>
            {
                if (selectedSlot >= 0 && selectedSlot < DailyShelfPlants.Count)
                {
                    DailyShelfPlants[selectedSlot].PlayerNote = txtNoteBox.Text;
                    RefreshShelfSlotTexts();
                }
            };

            btnPackageAction = new Button
            {
                Text = "ĐÓNG\nGÓI",
                Location = new Point(458, 262),
                Size = new Size(128, 92),
                BackColor = Color.FromArgb(52, 105, 68),
                ForeColor = Color.White,
                Font = new Font("Consolas", 11f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnPackageAction.FlatAppearance.BorderColor = Color.FromArgb(212, 163, 89);
            btnPackageAction.Click += BtnPackageAction_Click;

            // Nút đóng cửa tiệm để đi ngủ (hiện trên bàn vào cuối ngày khi thương nhân tới)
            btnSleepAction = new Button
            {
                Text = "Đóng cửa tiệm\n& Đi ngủ",
                Location = new Point(175, 150),
                Size = new Size(250, 74),
                BackColor = Color.FromArgb(52, 85, 115),
                ForeColor = Color.White,
                Font = new Font("Consolas", 10.5f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Visible = false
            };
            btnSleepAction.FlatAppearance.BorderColor = Color.FromArgb(180, 195, 215);
            btnSleepAction.Click += (s, e) =>
            {
                isMerchantShopOpen = false;
                pnlMerchantShopOverlay.Visible = false;
                SaveProgress();
                StartNewDay(currentDay + 1);
            };

            picWorkbench.Controls.AddRange(new Control[] { lblNoteTag, txtNoteBox, btnPackageAction, btnSleepAction });
            this.Controls.Add(picWorkbench);

            BuildShelfOverlay();
            BuildMerchantShopOverlay();

            // 4. KHUNG CỬA SỔ KHÁCH HÀNG & THƯ DÁN CỬA (Trên - Phải)
            picCustomerWindow = new PictureBox
            {
                Location = new Point(700, 48),
                Size = new Size(554, 370),
                BackColor = Color.FromArgb(22, 24, 32),
                BorderStyle = BorderStyle.FixedSingle
            };
            picCustomerWindow.Paint += PicCustomerWindow_Paint;
            picCustomerWindow.MouseClick += PicCustomerWindow_MouseClick;
            picCustomerWindow.MouseMove += PicCustomerWindow_MouseMove;

            btnDoorLetter = new Button
            {
                Text = "Thư dán ở cửa",
                Location = new Point(16, 14),
                Size = new Size(185, 34),
                BackColor = Color.FromArgb(228, 212, 178),
                ForeColor = Color.FromArgb(45, 28, 18),
                Font = new Font("Consolas", 9.5f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnDoorLetter.FlatAppearance.BorderColor = Color.SaddleBrown;
            btnDoorLetter.Click += BtnDoorLetter_Click;
            picCustomerWindow.Controls.Add(btnDoorLetter);
            this.Controls.Add(picCustomerWindow);

            // 5. KHU VỰC BÀN ĐỌC SÁCH & XẤP THƯ BÊN TRÁI CUỐN SÁCH (Dưới - Trái)
            picBookCanvas = new PictureBox
            {
                Location = new Point(12, 430),
                Size = new Size(676, 285),
                BackColor = Color.FromArgb(34, 24, 18),
                Cursor = Cursors.Hand
            };
            picBookCanvas.Paint += PicBookCanvas_Paint;
            picBookCanvas.MouseClick += PicBookCanvas_MouseClick;

            btnBookPrev = new Button { Text = "< Lật trước", Location = new Point(16, 250), Size = new Size(105, 26), BackColor = Color.FromArgb(65, 48, 38), ForeColor = Color.Wheat, FlatStyle = FlatStyle.Flat, Font = new Font("Consolas", 8.5f, FontStyle.Bold), Visible = false };
            btnBookToc = new Button { Text = "Mục Lục", Location = new Point(220, 250), Size = new Size(105, 26), BackColor = Color.FromArgb(85, 62, 42), ForeColor = Color.Gold, FlatStyle = FlatStyle.Flat, Font = new Font("Consolas", 8.5f, FontStyle.Bold), Visible = false };
            btnBookClose = new Button { Text = "Gấp sách", Location = new Point(345, 250), Size = new Size(105, 26), BackColor = Color.FromArgb(95, 45, 40), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Consolas", 8.5f, FontStyle.Bold), Visible = false };
            btnBookNext = new Button { Text = "Lật sau >", Location = new Point(555, 250), Size = new Size(105, 26), BackColor = Color.FromArgb(65, 48, 38), ForeColor = Color.Wheat, FlatStyle = FlatStyle.Flat, Font = new Font("Consolas", 8.5f, FontStyle.Bold), Visible = false };

            btnBookPrev.Click += (s, e) => { if (bookSpread > 0) { bookSpread--; picBookCanvas.Invalidate(); } };
            btnBookToc.Click += (s, e) => { bookSpread = 0; picBookCanvas.Invalidate(); };
            btnBookNext.Click += (s, e) => { if (bookSpread < 7) { bookSpread++; picBookCanvas.Invalidate(); } };
            btnBookClose.Click += (s, e) => { isBookOpen = false; UpdateBookButtons(); picBookCanvas.Invalidate(); };

            picBookCanvas.Controls.AddRange(new Control[] { btnBookPrev, btnBookToc, btnBookClose, btnBookNext });
            this.Controls.Add(picBookCanvas);

            // 6. KHUNG NGƯỜI CHƠI (Dưới - Giữa)
            picPlayerCard = new PictureBox
            {
                Location = new Point(700, 430),
                Size = new Size(310, 285),
                BackColor = Color.FromArgb(28, 24, 30),
                BorderStyle = BorderStyle.FixedSingle
            };
            picPlayerCard.Paint += PicPlayerCard_Paint;
            picPlayerCard.MouseMove += PicPlayerCard_MouseMove;
            this.Controls.Add(picPlayerCard);

            // 7. CỘT VẬT PHẨM HỖ TRỢ DỌC (Dưới - Phải)
            Panel pnlItemsBox = new Panel
            {
                Location = new Point(1022, 430),
                Size = new Size(232, 285),
                BackColor = Color.FromArgb(28, 24, 30),
                BorderStyle = BorderStyle.FixedSingle
            };
            Label lblItemHeader = new Label { Text = "VẬT PHẨM HỖ TRỢ", Location = new Point(12, 6), AutoSize = true, ForeColor = Color.FromArgb(212, 163, 89), Font = new Font("Consolas", 9.5f, FontStyle.Bold) };
            pnlItemsBox.Controls.Add(lblItemHeader);

            for (int i = 0; i < 6; i++)
            {
                int idx = i;
                Button btnIt = new Button
                {
                    Location = new Point(10, 28 + i * 41),
                    Size = new Size(210, 37),
                    BackColor = Color.FromArgb(44, 38, 48),
                    ForeColor = Color.White,
                    Font = new Font("Consolas", 8.5f, FontStyle.Bold),
                    TextAlign = ContentAlignment.TopCenter,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                btnIt.FlatAppearance.BorderColor = Color.FromArgb(95, 80, 105);
                btnIt.Paint += (s, e) => DrawItemCooldownBar(e.Graphics, btnIt, SubItems[idx]);
                btnIt.Click += (s, e) => UseSubItem(SubItems[idx]);
                itemSlotButtons.Add(btnIt);
                pnlItemsBox.Controls.Add(btnIt);
            }
            this.Controls.Add(pnlItemsBox);

            BuildAdminPanel();
            uiMainTimer = new Timer { Interval = 1000 };
            uiMainTimer.Tick += UiMainTimer_Tick;
        }

        private Button CreateSideToolBtn(string text, Point loc, int size, Action onClick)
        {
            Button b = new Button
            {
                Text = text,
                Location = loc,
                Size = new Size(size, size),
                BackColor = Color.FromArgb(42, 34, 40),
                ForeColor = Color.Wheat,
                Font = new Font("Consolas", 9.5f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderColor = Color.FromArgb(110, 85, 65);
            b.Click += (s, e) => onClick();
            return b;
        }

        private void BuildShelfOverlay()
        {
            pnlShelfOverlay = new Panel
            {
                Location = new Point(98, 58),
                Size = new Size(580, 350),
                BackColor = Color.FromArgb(34, 22, 16),
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false
            };

            Label lblTitle = new Label { Text = "TỦ KÍNH CHỨA HOA (Chọn chậu đặt lên bàn)", Location = new Point(14, 10), AutoSize = true, ForeColor = Color.Gold, Font = new Font("Consolas", 10f, FontStyle.Bold) };
            Button btnCloseShelf = new Button { Text = "Đóng tủ", Location = new Point(475, 6), Size = new Size(92, 28), BackColor = Color.DarkRed, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnCloseShelf.Click += (s, e) => { isShelfOpen = false; pnlShelfOverlay.Visible = false; };
            pnlShelfOverlay.Controls.AddRange(new Control[] { lblTitle, btnCloseShelf });

            for (int i = 0; i < 8; i++)
            {
                int idx = i;
                int col = i % 4, row = i / 4;
                Button slotBtn = new Button
                {
                    Location = new Point(16 + col * 138, 46 + row * 145),
                    Size = new Size(130, 135),
                    BackColor = Color.FromArgb(48, 32, 24),
                    ForeColor = Color.Wheat,
                    Font = new Font("Consolas", 8.5f, FontStyle.Bold),
                    TextAlign = ContentAlignment.BottomCenter,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                slotBtn.FlatAppearance.BorderColor = Color.FromArgb(130, 95, 55);
                slotBtn.Paint += (s, e) => DrawMiniPotOnShelf(e.Graphics, idx, slotBtn.Width, slotBtn.Height);
                slotBtn.Click += (s, e) =>
                {
                    selectedSlot = idx;
                    tempPrismBoost = false;
                    tempMintBoost = false;
                    tempOilBoost = false;
                    txtNoteBox.Text = DailyShelfPlants[selectedSlot].PlayerNote;
                    currentInspectNote = $"Đã đặt Chậu #{selectedSlot + 1} lên khăn vải.";
                    isShelfOpen = false;
                    pnlShelfOverlay.Visible = false;
                    UpdateWorkbenchControlsVisibility();
                    picWorkbench.Invalidate();
                };
                shelfSlotButtons.Add(slotBtn);
                pnlShelfOverlay.Controls.Add(slotBtn);
            }
            this.Controls.Add(pnlShelfOverlay);
        }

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

        private void UpdateWorkbenchControlsVisibility()
        {
            bool isEvening = (currentPhase == DayPhase.MerchantEvening);
            bool hasPlantOnTable = (!isEvening && selectedSlot >= 0 && selectedSlot < DailyShelfPlants.Count);

            lblNoteTag.Visible = hasPlantOnTable;
            txtNoteBox.Visible = hasPlantOnTable;
            btnPackageAction.Visible = hasPlantOnTable;
            btnSleepAction.Visible = isEvening;
        }

        private void ToggleShelfOverlay()
        {
            if (currentPhase == DayPhase.MerchantEvening) return;
            isShelfOpen = !isShelfOpen;
            pnlShelfOverlay.Visible = isShelfOpen;
            if (isShelfOpen) { RefreshShelfSlotTexts(); pnlShelfOverlay.BringToFront(); }
        }

        private void RefreshShelfSlotTexts()
        {
            for (int i = 0; i < 8; i++)
            {
                if (i < DailyShelfPlants.Count)
                {
                    shelfSlotButtons[i].Visible = true;
                    string n = string.IsNullOrWhiteSpace(DailyShelfPlants[i].PlayerNote) ? "" : $"\n[{DailyShelfPlants[i].PlayerNote.Trim()}]";
                    shelfSlotButtons[i].Text = $"Chậu #{i + 1}{n}";
                    shelfSlotButtons[i].Invalidate();
                }
                else shelfSlotButtons[i].Visible = false;
            }
        }

        private void BuildAdminPanel()
        {
            pnlAdminPanel = new Panel { Size = new Size(340, 245), Location = new Point(470, 50), BackColor = Color.FromArgb(20, 20, 28), BorderStyle = BorderStyle.FixedSingle, Visible = false };
            Label lblAdm = new Label { Text = "ADMIN DEBUG PANEL (F12)", ForeColor = Color.Cyan, Font = new Font("Consolas", 10, FontStyle.Bold), Location = new Point(10, 10), AutoSize = true };

            Button bReveal = new Button { Text = "Soi đáp án chậu đang chọn", Location = new Point(10, 40), Size = new Size(315, 28), BackColor = Color.DarkSlateBlue, ForeColor = Color.White };
            bReveal.Click += (s, e) =>
            {
                if (selectedSlot < 0) { MessageBox.Show("Chưa đặt chậu nào lên bàn!"); return; }
                var p = DailyShelfPlants[selectedSlot].Def;
                MessageBox.Show($"Chậu #{selectedSlot + 1}: {p.Name}\nCông dụng: {p.Purpose}", "Admin Reveal");
            };

            Button bShopNow = new Button { Text = "Gọi Thương Nhân ngay (Cuối ngày)", Location = new Point(10, 75), Size = new Size(315, 28), BackColor = Color.DarkGreen, ForeColor = Color.White };
            bShopNow.Click += (s, e) => { uiMainTimer.Stop(); coins += 30; pnlTopStatus.Invalidate(); EnterMerchantEvening(); };

            Button bItems = new Button { Text = "Mở khóa & Thêm số lượng toàn bộ Item", Location = new Point(10, 110), Size = new Size(315, 28), BackColor = Color.Teal, ForeColor = Color.White };
            bItems.Click += (s, e) =>
            {
                foreach (var it in SubItems)
                {
                    it.IsOwned = true;
                    it.CurrentCooldown = 0;
                    it.DailyChargesLeft = it.DailyChargesMax;
                    if (it.IsConsumable) it.StockCount += 3;
                }
                RefreshItemButtons();
            };

            Button bTime = new Button { Text = "+60 giây đồng hồ", Location = new Point(10, 145), Size = new Size(315, 28), BackColor = Color.DarkGoldenrod, ForeColor = Color.White };
            bTime.Click += (s, e) => { timeLeft += 60; pnlTopStatus.Invalidate(); };

            Button bClear = new Button { Text = "Hồi phục nhân dạng & Xóa Debuff", Location = new Point(10, 180), Size = new Size(315, 28), BackColor = Color.DarkRed, ForeColor = Color.White };
            bClear.Click += (s, e) =>
            {
                debuffColorBlind = debuffNoSmell = debuffNoSound = debuffNoTouch = debuffLangVisual = dimColorPenalty = false;
                dailyMistakes = 0;
                foreach (var pl in AllEncyclopediaPlants) pl.IsTextCorrupted = false;
                picPlayerCard.Invalidate(); picWorkbench.Invalidate(); picBookCanvas.Invalidate();
            };

            pnlAdminPanel.Controls.AddRange(new Control[] { lblAdm, bReveal, bShopNow, bItems, bTime, bClear });
            this.Controls.Add(pnlAdminPanel);
            pnlAdminPanel.BringToFront();
        }
    }
}
