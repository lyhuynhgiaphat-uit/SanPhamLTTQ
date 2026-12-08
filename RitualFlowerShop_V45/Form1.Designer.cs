using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace RitualFlowerShop_V45
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private ToolTip mainToolTip;
        private Timer uiMainTimer;

        private BufferedPanel pnlStartScreen;
        private BufferedPanel pnlSaveSelectBox;
        private BufferedPanel pnlSettingsOverlay;
        private Button btnStartOpenSaves;
        private Button btnStartQuickContinue;
        private Button btnStartExit;
        private Label lblAutoSaveBanner;

        private BufferedPanel pnlTopStatus;
        private BufferedPanel pnlAdminPanel;
        private BufferedPanel pnlLiveDebugPanel;
        private BufferedPanel pnlMerchantShopOverlay;
        private BufferedPanel pnlShelfOverlay;
        private BufferedPanel pnlItemsBox;

        private TextBox txtLiveDebugConsole;
        private TextBox txtNoteBox;
        private Label lblNoteTag;
        private Label lblItemHeader;
        private Label lblShelfTitle;

        private Button btnToolShelf;
        private Button btnToolLook;
        private Button btnToolSmell;
        private Button btnToolTouch;
        private Button btnToolListen;

        private Button btnPackageAction;
        private Button btnSleepAction;
        private Button btnSkipPrep;
        private Button btnOpenSettings;
        private Button btnDoorLetter;
        private Button btnCloseShelf;

        private Button btnBookPrev;
        private Button btnBookToc;
        private Button btnBookNext;
        private Button btnBookClose;

        private PictureBox picWorkbench;
        private PictureBox picCustomerWindow;
        private PictureBox picBookCanvas;
        private PictureBox picPlayerCard;

        private List<Button> shelfSlotButtons = new List<Button>();
        private List<Button> itemSlotButtons = new List<Button>();

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                uiMainTimer?.Stop();
                uiMainTimer?.Dispose();
                mainToolTip?.Dispose();
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.mainToolTip = new ToolTip(this.components);
            this.uiMainTimer = new Timer(this.components) { Interval = 1000 };

            this.SuspendLayout();

            this.Text = "Tiệm Hoa Bên Bờ Quên Lãng - V4.5";
            this.ClientSize = new Size(1264, 726);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(18, 15, 18);
            this.KeyPreview = true;

            this.pnlTopStatus = new BufferedPanel
            {
                Location = new Point(10, 6),
                Size = new Size(1244, 34),
                BackColor = Color.FromArgb(26, 22, 26)
            };

            this.lblAutoSaveBanner = new Label
            {
                Text = "[Auto-Save V4.5 Sẵn Sàng]",
                Location = new Point(12, 9),
                AutoSize = true,
                ForeColor = Color.MediumAquamarine,
                Font = GdiCache.Consolas85Italic
            };

            this.btnSkipPrep = new Button
            {
                Text = "Mở cửa đón khách",
                Location = new Point(925, 3),
                Size = new Size(185, 28),
                BackColor = Color.FromArgb(65, 95, 70),
                ForeColor = Color.White,
                Font = GdiCache.Consolas9Bold,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            this.btnSkipPrep.Click += (s, e) => { if (currentPhase == DayPhase.PrepTime) StartCustomerPhase(); };

            this.btnOpenSettings = new Button
            {
                Text = "CÀI ĐẶT",
                Location = new Point(1120, 3),
                Size = new Size(112, 28),
                BackColor = Color.FromArgb(68, 52, 62),
                ForeColor = Color.Gold,
                Font = GdiCache.Consolas9Bold,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            this.btnOpenSettings.FlatAppearance.BorderColor = Color.FromArgb(145, 110, 65);
            this.btnOpenSettings.Click += (s, e) => OpenSettingsMenu();

            this.pnlTopStatus.Controls.AddRange(new Control[] { this.lblAutoSaveBanner, this.btnSkipPrep, this.btnOpenSettings });
            this.pnlTopStatus.Paint += PnlTopStatus_Paint;
            this.Controls.Add(this.pnlTopStatus);

            int toolX = 12, toolY = 48, toolSize = 68, toolGap = 8;
            this.btnToolShelf = CreateSideToolBtn("CÂY", new Point(toolX, toolY), toolSize, () => ToggleShelfOverlay());
            this.btnToolLook = CreateSideToolBtn("XEM", new Point(toolX, toolY + (toolSize + toolGap) * 1), toolSize, () => PerformInspect("look"));
            this.btnToolSmell = CreateSideToolBtn("NGỬI", new Point(toolX, toolY + (toolSize + toolGap) * 2), toolSize, () => PerformInspect("smell"));
            this.btnToolTouch = CreateSideToolBtn("CHẠM", new Point(toolX, toolY + (toolSize + toolGap) * 3), toolSize, () => PerformInspect("touch"));
            this.btnToolListen = CreateSideToolBtn("NGHE", new Point(toolX, toolY + (toolSize + toolGap) * 4), toolSize, () => PerformInspect("listen"));
            this.Controls.AddRange(new Control[] { this.btnToolShelf, this.btnToolLook, this.btnToolSmell, this.btnToolTouch, this.btnToolListen });

            this.picWorkbench = new PictureBox
            {
                Location = new Point(88, 48),
                Size = new Size(600, 370),
                BackColor = Color.FromArgb(38, 26, 20),
                BorderStyle = BorderStyle.FixedSingle
            };
            this.picWorkbench.Paint += PicWorkbench_Paint;

            this.lblNoteTag = new Label
            {
                Text = "GHI CHÚ CHẬU:",
                Location = new Point(458, 145),
                AutoSize = true,
                BackColor = Color.FromArgb(35, 25, 20),
                ForeColor = Color.Wheat,
                Font = GdiCache.Consolas85Bold
            };

            this.txtNoteBox = new TextBox
            {
                Location = new Point(458, 165),
                Size = new Size(128, 85),
                Multiline = true,
                BackColor = Color.FromArgb(235, 224, 198),
                ForeColor = Color.FromArgb(30, 22, 18),
                Font = GdiCache.Consolas9Regular,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.txtNoteBox.TextChanged += (s, e) =>
            {
                if (selectedSlot >= 0 && selectedSlot < DailyShelfPlants.Count)
                {
                    DailyShelfPlants[selectedSlot].PlayerNote = txtNoteBox.Text;
                    RefreshShelfSlotTexts();
                    UpdateLiveDebugInfo();
                }
            };

            this.btnPackageAction = new Button
            {
                Text = "ĐÓNG\nGÓI",
                Location = new Point(458, 262),
                Size = new Size(128, 92),
                BackColor = Color.FromArgb(52, 105, 68),
                ForeColor = Color.White,
                Font = GdiCache.Consolas11Bold,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            this.btnPackageAction.FlatAppearance.BorderColor = Color.FromArgb(212, 163, 89);
            this.btnPackageAction.Click += BtnPackageAction_Click;

            this.btnSleepAction = new Button
            {
                Text = "Khép cửa tiệm\n& Nghỉ ngơi",
                Location = new Point(175, 150),
                Size = new Size(250, 74),
                BackColor = Color.FromArgb(52, 85, 115),
                ForeColor = Color.White,
                Font = GdiCache.Consolas105Bold,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Visible = false
            };
            this.btnSleepAction.FlatAppearance.BorderColor = Color.FromArgb(180, 195, 215);
            this.btnSleepAction.Click += (s, e) =>
            {
                isMerchantShopOpen = false;
                pnlMerchantShopOverlay.Visible = false;
                StartNewDay(currentDay + 1);
            };

            this.picWorkbench.Controls.AddRange(new Control[] { this.lblNoteTag, this.txtNoteBox, this.btnPackageAction, this.btnSleepAction });
            this.Controls.Add(this.picWorkbench);

            this.pnlShelfOverlay = new BufferedPanel
            {
                Location = new Point(98, 58),
                Size = new Size(580, 350),
                BackColor = Color.FromArgb(34, 22, 16),
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false
            };

            this.lblShelfTitle = new Label
            {
                Text = "TỦ KÍNH CHỨA HOA (Chọn chậu đặt lên bàn)",
                Location = new Point(14, 10),
                AutoSize = true,
                ForeColor = Color.Gold,
                Font = GdiCache.Consolas10Bold
            };

            this.btnCloseShelf = new Button
            {
                Text = "Đóng tủ",
                Location = new Point(475, 6),
                Size = new Size(92, 28),
                BackColor = Color.DarkRed,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            this.btnCloseShelf.Click += (s, e) => { isShelfOpen = false; pnlShelfOverlay.Visible = false; UpdateLiveDebugInfo(); };
            this.pnlShelfOverlay.Controls.AddRange(new Control[] { this.lblShelfTitle, this.btnCloseShelf });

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
                    Font = GdiCache.Consolas85Bold,
                    TextAlign = ContentAlignment.BottomCenter,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                slotBtn.FlatAppearance.BorderColor = Color.FromArgb(130, 95, 55);
                slotBtn.Paint += (s, e) => DrawMiniPotOnShelf(e.Graphics, idx, slotBtn.Width, slotBtn.Height);
                slotBtn.Click += (s, e) => OnShelfSlotClicked(idx);
                this.shelfSlotButtons.Add(slotBtn);
                this.pnlShelfOverlay.Controls.Add(slotBtn);
            }
            this.Controls.Add(this.pnlShelfOverlay);

            this.pnlMerchantShopOverlay = new BufferedPanel
            {
                Location = new Point(88, 48),
                Size = new Size(600, 370),
                BackColor = Color.FromArgb(30, 22, 28),
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false
            };
            this.Controls.Add(this.pnlMerchantShopOverlay);

            this.picCustomerWindow = new PictureBox
            {
                Location = new Point(700, 48),
                Size = new Size(554, 370),
                BackColor = Color.FromArgb(22, 24, 32),
                BorderStyle = BorderStyle.FixedSingle
            };
            this.picCustomerWindow.Paint += PicCustomerWindow_Paint;
            this.picCustomerWindow.MouseClick += PicCustomerWindow_MouseClick;
            this.picCustomerWindow.MouseMove += PicCustomerWindow_MouseMove;

            this.btnDoorLetter = new Button
            {
                Text = "Thư dán ở cửa",
                Location = new Point(16, 14),
                Size = new Size(185, 34),
                BackColor = Color.FromArgb(228, 212, 178),
                ForeColor = Color.FromArgb(45, 28, 18),
                Font = GdiCache.Consolas95Bold,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            this.btnDoorLetter.FlatAppearance.BorderColor = Color.SaddleBrown;
            this.btnDoorLetter.Click += BtnDoorLetter_Click;
            this.picCustomerWindow.Controls.Add(this.btnDoorLetter);
            this.Controls.Add(this.picCustomerWindow);

            this.picBookCanvas = new PictureBox
            {
                Location = new Point(12, 430),
                Size = new Size(676, 285),
                BackColor = Color.FromArgb(34, 24, 18),
                Cursor = Cursors.Hand
            };
            this.picBookCanvas.Paint += PicBookCanvas_Paint;
            this.picBookCanvas.MouseClick += PicBookCanvas_MouseClick;

            this.btnBookPrev = new Button { Text = "< Lật trước", Location = new Point(16, 250), Size = new Size(105, 26), BackColor = Color.FromArgb(65, 48, 38), ForeColor = Color.Wheat, FlatStyle = FlatStyle.Flat, Font = GdiCache.Consolas85Bold, Visible = false };
            this.btnBookToc = new Button { Text = "Mục Lục", Location = new Point(220, 250), Size = new Size(105, 26), BackColor = Color.FromArgb(85, 62, 42), ForeColor = Color.Gold, FlatStyle = FlatStyle.Flat, Font = GdiCache.Consolas85Bold, Visible = false };
            this.btnBookClose = new Button { Text = "Gấp sách", Location = new Point(345, 250), Size = new Size(105, 26), BackColor = Color.FromArgb(95, 45, 40), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = GdiCache.Consolas85Bold, Visible = false };
            this.btnBookNext = new Button { Text = "Lật sau >", Location = new Point(555, 250), Size = new Size(105, 26), BackColor = Color.FromArgb(65, 48, 38), ForeColor = Color.Wheat, FlatStyle = FlatStyle.Flat, Font = GdiCache.Consolas85Bold, Visible = false };

            this.btnBookPrev.Click += (s, e) => { if (bookSpread > 0) { bookSpread--; picBookCanvas.Invalidate(); UpdateLiveDebugInfo(); } };
            this.btnBookToc.Click += (s, e) => { bookSpread = 0; picBookCanvas.Invalidate(); UpdateLiveDebugInfo(); };
            this.btnBookNext.Click += (s, e) => { if (bookSpread < 7) { bookSpread++; picBookCanvas.Invalidate(); UpdateLiveDebugInfo(); } };
            this.btnBookClose.Click += (s, e) => { isBookOpen = false; UpdateBookButtons(); picBookCanvas.Invalidate(); UpdateLiveDebugInfo(); };

            this.picBookCanvas.Controls.AddRange(new Control[] { this.btnBookPrev, this.btnBookToc, this.btnBookClose, this.btnBookNext });
            this.Controls.Add(this.picBookCanvas);

            this.picPlayerCard = new PictureBox
            {
                Location = new Point(700, 430),
                Size = new Size(310, 285),
                BackColor = Color.FromArgb(28, 24, 30),
                BorderStyle = BorderStyle.FixedSingle
            };
            this.picPlayerCard.Paint += PicPlayerCard_Paint;
            this.picPlayerCard.MouseMove += PicPlayerCard_MouseMove;
            this.Controls.Add(this.picPlayerCard);

            this.pnlItemsBox = new BufferedPanel
            {
                Location = new Point(1022, 430),
                Size = new Size(232, 285),
                BackColor = Color.FromArgb(28, 24, 30),
                BorderStyle = BorderStyle.FixedSingle
            };
            this.lblItemHeader = new Label { Text = "VẬT PHẨM HỖ TRỢ", Location = new Point(12, 6), AutoSize = true, ForeColor = Color.FromArgb(212, 163, 89), Font = GdiCache.Consolas95Bold };
            this.pnlItemsBox.Controls.Add(this.lblItemHeader);

            for (int i = 0; i < 6; i++)
            {
                int idx = i;
                Button btnIt = new Button
                {
                    Location = new Point(10, 28 + i * 41),
                    Size = new Size(210, 37),
                    BackColor = Color.FromArgb(44, 38, 48),
                    ForeColor = Color.White,
                    Font = GdiCache.Consolas85Bold,
                    TextAlign = ContentAlignment.TopCenter,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                btnIt.FlatAppearance.BorderColor = Color.FromArgb(95, 80, 105);
                btnIt.Paint += (s, e) => DrawItemCooldownBar(e.Graphics, btnIt, SubItems[idx]);
                btnIt.Click += (s, e) => UseSubItem(SubItems[idx]);
                this.itemSlotButtons.Add(btnIt);
                this.pnlItemsBox.Controls.Add(btnIt);
            }
            this.Controls.Add(this.pnlItemsBox);

            this.pnlAdminPanel = new BufferedPanel { Size = new Size(340, 270), Location = new Point(470, 50), BackColor = Color.FromArgb(20, 20, 28), BorderStyle = BorderStyle.FixedSingle, Visible = false };
            this.pnlLiveDebugPanel = new BufferedPanel { Size = new Size(495, 535), Location = new Point(760, 46), BackColor = Color.FromArgb(14, 20, 18), BorderStyle = BorderStyle.FixedSingle, Visible = false };
            this.txtLiveDebugConsole = new TextBox
            {
                Location = new Point(10, 32),
                Size = new Size(472, 492),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.FromArgb(10, 15, 14),
                ForeColor = Color.PaleGreen,
                Font = GdiCache.Consolas8Regular,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(this.pnlAdminPanel);
            this.Controls.Add(this.pnlLiveDebugPanel);

            this.pnlStartScreen = new BufferedPanel
            {
                Location = new Point(0, 0),
                Size = new Size(1280, 765),
                BackColor = Color.FromArgb(16, 13, 18)
            };
            this.pnlStartScreen.Paint += PnlStartScreen_Paint;

            this.btnStartOpenSaves = new Button
            {
                Text = "BẮT ĐẦU (CHỌN Ô SAVE V4.5)",
                Location = new Point(470, 250),
                Size = new Size(320, 52),
                BackColor = Color.FromArgb(48, 88, 62),
                ForeColor = Color.White,
                Font = GdiCache.Consolas11Bold,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            this.btnStartOpenSaves.FlatAppearance.BorderColor = Color.Gold;
            this.btnStartOpenSaves.Click += (s, e) => OpenSaveSlotsPanel();

            this.btnStartQuickContinue = new Button
            {
                Text = "TIẾP TỤC LẦN CHƠI GẦN NHẤT",
                Location = new Point(470, 318),
                Size = new Size(320, 48),
                BackColor = Color.FromArgb(58, 48, 74),
                ForeColor = Color.Wheat,
                Font = GdiCache.Consolas105Bold,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            this.btnStartQuickContinue.FlatAppearance.BorderColor = Color.FromArgb(145, 115, 75);
            this.btnStartQuickContinue.Click += (s, e) =>
            {
                int latest = FindLatestSaveSlot();
                if (latest > 0) LoadGameFromSlot(latest);
            };

            this.btnStartExit = new Button
            {
                Text = "THOÁT TRÒ CHƠI (EXIT)",
                Location = new Point(470, 382),
                Size = new Size(320, 48),
                BackColor = Color.FromArgb(88, 38, 40),
                ForeColor = Color.White,
                Font = GdiCache.Consolas105Bold,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            this.btnStartExit.FlatAppearance.BorderColor = Color.IndianRed;
            this.btnStartExit.Click += (s, e) => Application.Exit();

            this.pnlSaveSelectBox = new BufferedPanel
            {
                Location = new Point(340, 225),
                Size = new Size(580, 385),
                BackColor = Color.FromArgb(26, 20, 25),
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false
            };

            this.pnlStartScreen.Controls.AddRange(new Control[] { this.btnStartOpenSaves, this.btnStartQuickContinue, this.btnStartExit, this.pnlSaveSelectBox });
            this.Controls.Add(this.pnlStartScreen);

            this.pnlSettingsOverlay = new BufferedPanel
            {
                Location = new Point(450, 165),
                Size = new Size(380, 355),
                BackColor = Color.FromArgb(24, 20, 26),
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false
            };
            this.Controls.Add(this.pnlSettingsOverlay);

            this.KeyDown += Form1_KeyDown;
            this.uiMainTimer.Tick += UiMainTimer_Tick;

            this.ResumeLayout(false);
        }

        private Button CreateSideToolBtn(string text, Point loc, int size, System.Action onClick)
        {
            Button b = new Button
            {
                Text = text,
                Location = loc,
                Size = new Size(size, size),
                BackColor = Color.FromArgb(42, 34, 40),
                ForeColor = Color.Wheat,
                Font = GdiCache.Consolas95Bold,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderColor = Color.FromArgb(110, 85, 65);
            b.Click += (s, e) => onClick();
            return b;
        }
    }
}