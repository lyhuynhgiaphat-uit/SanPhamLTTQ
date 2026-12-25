using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace RitualFlowerShop_V5
{
    public partial class Form1
    {
        private Timer uiMainTimer;
        private bool isUserScrollingDebug = false;
        private string lastDebugSnapshot = "";

        private ToolTip mainToolTip;

        private GamePanel pnlStartScreen;
        private GamePanel pnlSaveSelectBox;
        private GamePanel pnlSettingsOverlay;
        private Button btnStartOpenSaves;
        private Button btnStartQuickContinue;
        private Button btnStartExit;
        private GameLabel lblAutoSaveBanner;

        private GamePanel pnlTopStatus;
        private GamePanel pnlAdminPanel;
        private GamePanel pnlLiveDebugPanel;
        private GamePanel pnlMerchantShopOverlay;
        private GamePanel pnlShelfOverlay;
        private GamePanel pnlItemsBox;
        private AlphaPanel pnlDebuff;

        private TextBox txtLiveDebugConsole;

        private TextBox txtNoteBox;
        private GameLabel lblNoteTag;
        private GameLabel lblItemHeader;
        private GameLabel lblShelfTitle;

        private GameButton btnToolShelf;
        private GameButton btnToolLook;
        private GameButton btnToolSmell;
        private GameButton btnToolTouch;
        private GameButton btnToolListen;

        private GameButton btnPackageAction;
        private Button btnSleepAction;
        private GameButton btnSkipPrep;
        private GameButton btnOpenSettings;
        private Button btnDoorLetter;
        private Button btnCloseShelf;

        private GameButton btnBookPrev;
        private GameButton btnBookToc;
        private GameButton btnBookNext;
        private GameButton btnBookClose;

        private void SetSaturation(float val)
        {
            if (picBookCanvas != null) picBookCanvas.Saturation = val;
            if (picCustomerWindow != null) picCustomerWindow.Saturation = val;
            if (picPlayerCard != null) picPlayerCard.Saturation = val;
            if (picWorkbench != null) picWorkbench.Saturation = val;
            if (pnlItemsBox != null) pnlItemsBox.Saturation = val;
            if (pnlTopStatus != null) pnlTopStatus.Saturation = val;
            if (pnlShelfOverlay != null) pnlShelfOverlay.Saturation = val;
            if (pnlMerchantShopOverlay != null) pnlMerchantShopOverlay.Saturation = val;

            // Giữ menu Cài đặt luôn rõ màu để tránh bị mất nét khi đang có debuff
            if (pnlSettingsOverlay != null) pnlSettingsOverlay.Saturation = 1f;

            if (btnOpenSettings != null) btnOpenSettings.Saturation = val;
            if (btnToolListen != null) btnToolListen.Saturation = val;
            if (btnToolShelf != null) btnToolShelf.Saturation = val;
            if (btnToolLook != null) btnToolLook.Saturation = val;
            if (btnToolSmell != null) btnToolSmell.Saturation = val;
            if (btnToolTouch != null) btnToolTouch.Saturation = val;
            if (btnSkipPrep != null) btnSkipPrep.Saturation = val;
            if (btnPackageAction != null) btnPackageAction.Saturation = val;

            if (btnBookClose != null) btnBookClose.Saturation = val;
            if (btnBookNext != null) btnBookNext.Saturation = val;
            if (btnBookPrev != null) btnBookPrev.Saturation = val;
            if (btnBookToc != null) btnBookToc.Saturation = val;

            if (lblItemHeader != null) lblItemHeader.Saturation = val;
            if (lblNoteTag != null) lblNoteTag.Saturation = val;
            if (lblShelfTitle != null) lblShelfTitle.Saturation = val;
            if (lblAutoSaveBanner != null) lblAutoSaveBanner.Saturation = val;

            if (btnCloseShelf is GameButton gbClose) gbClose.Saturation = val;

            if (txtNoteBox != null)
            {
                txtNoteBox.BackColor = val <= 0.05f
                    ? System.Drawing.Color.FromArgb(225, 225, 225)
                    : System.Drawing.Color.FromArgb(245, 235, 210);
                txtNoteBox.Invalidate();
            }

            foreach (GameButton item in itemSlotButtons)
            {
                if (item != null) item.Saturation = val;
            }

            foreach (Button slotBtn in shelfSlotButtons)
            {
                if (slotBtn is GameButton gbSlot) gbSlot.Saturation = val;
            }
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.mainToolTip = new ToolTip(this.components);

            this.uiMainTimer = new Timer(this.components);
            this.uiMainTimer.Interval = 1000;
            this.uiMainTimer.Tick += UiMainTimer_Tick;

            this.SuspendLayout();

            this.Text = "Tiệm Hoa Bên Bờ Quên Lãng - V5";
            this.ClientSize = new Size(1264, 726);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.FromArgb(18, 15, 18);
            this.KeyPreview = true;

            this.pnlTopStatus = new GamePanel
            {
                Location = new Point(10, 6),
                Size = new Size(1244, 34),
                BackColor = System.Drawing.Color.FromArgb(26, 22, 26)
            };

            this.lblAutoSaveBanner = new GameLabel
            {
                Text = "[Auto-Save V5 Sẵn Sàng]",
                Location = new Point(12, 9),
                AutoSize = true,
                ForeColor = System.Drawing.Color.MediumAquamarine,
                Font = GdiCache.Consolas85Italic
            };

            this.btnSkipPrep = new GameButton
            {
                Text = "Hãy đọc thư trước",
                Location = new Point(925, 3),
                Size = new Size(185, 28),
                BackColor = System.Drawing.Color.FromArgb(65, 95, 70),
                ForeColor = System.Drawing.Color.White,
                Font = GdiCache.Consolas9Bold,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Enabled = false
            };
            this.btnSkipPrep.Click += (s, e) =>
            {
                if (!hasOpenedDailyLetter)
                {
                    MessageBox.Show("Hãy mở cuộn thư trên bàn trước khi đón khách!", "Chưa Đọc Thư");
                    return;
                }
                if (currentPhase == DayPhase.PrepTime)
                    StartCustomerPhase();
            };

            this.btnOpenSettings = new GameButton
            {
                Text = "CÀI ĐẶT",
                Location = new Point(1120, 3),
                Size = new Size(112, 28),
                BackColor = System.Drawing.Color.FromArgb(68, 52, 62),
                ForeColor = System.Drawing.Color.Gold,
                Font = GdiCache.Consolas9Bold,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            this.btnOpenSettings.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(145, 110, 65);
            this.btnOpenSettings.Click += (s, e) => OpenSettingsMenu();

            this.pnlTopStatus.Controls.AddRange(new Control[] { this.lblAutoSaveBanner, this.btnSkipPrep, this.btnOpenSettings });
            this.pnlTopStatus.Paint += PnlTopStatus_Paint;
            this.Controls.Add(this.pnlTopStatus);

            int toolX = 12, toolY = 48, toolSize = 64, toolGap = 10;
            this.btnToolShelf = CreateSideToolBtn("CÂY", new Point(toolX, toolY), toolSize, () => ToggleShelfOverlay());
            this.btnToolLook = CreateSideToolBtn("XEM", new Point(toolX, toolY + (toolSize + toolGap) * 1), toolSize, () => PerformInspect("look"));
            this.btnToolSmell = CreateSideToolBtn("NGỬI", new Point(toolX, toolY + (toolSize + toolGap) * 2), toolSize, () => PerformInspect("smell"));
            this.btnToolTouch = CreateSideToolBtn("CHẠM", new Point(toolX, toolY + (toolSize + toolGap) * 3), toolSize, () => PerformInspect("touch"));
            this.btnToolListen = CreateSideToolBtn("NGHE", new Point(toolX, toolY + (toolSize + toolGap) * 4), toolSize, () => PerformInspect("listen"));
            this.Controls.AddRange(new Control[] { this.btnToolShelf, this.btnToolLook, this.btnToolSmell, this.btnToolTouch, this.btnToolListen });

            this.picWorkbench = new GameBox
            {
                Location = new Point(88, 48),
                Size = new Size(600, 370),
                BackColor = System.Drawing.Color.FromArgb(38, 26, 20),
                BorderStyle = BorderStyle.FixedSingle
            };
            this.picWorkbench.Paint += PicWorkbench_Paint;

            this.lblNoteTag = new GameLabel
            {
                Text = "GHI CHÚ CHẬU:",
                Location = new Point(458, 128),
                AutoSize = true,
                BackColor = System.Drawing.Color.FromArgb(35, 25, 20),
                ForeColor = System.Drawing.Color.Wheat,
                Font = GdiCache.Consolas85Bold
            };

            this.txtNoteBox = new TextBox
            {
                Location = new Point(458, 148),
                Size = new Size(128, 106),
                Multiline = true,
                WordWrap = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = System.Drawing.Color.FromArgb(245, 235, 210),
                ForeColor = System.Drawing.Color.FromArgb(30, 22, 18),
                Font = GdiCache.Consolas9Regular,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.txtNoteBox.TextChanged += (s, e) =>
            {
                if (isUpdatingNoteBox) return;
                if (selectedSlot >= 0 && selectedSlot < DailyShelfPlants.Count)
                {
                    DailyShelfPlants[selectedSlot].PlayerNote = txtNoteBox.Text ?? string.Empty;
                    RefreshShelfSlotTexts();
                    UpdateLiveDebugInfo();
                }
            };
            this.txtNoteBox.GotFocus += (s, e) => { txtNoteBox.ScrollToCaret(); txtNoteBox.Invalidate(); };

            this.btnPackageAction = new GameButton
            {
                Text = "ĐÓNG\nGÓI",
                Location = new Point(458, 264),
                Size = new Size(128, 90),
                BackColor = System.Drawing.Color.FromArgb(52, 105, 68),
                ForeColor = System.Drawing.Color.White,
                Font = GdiCache.Consolas11Bold,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            this.btnPackageAction.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(212, 163, 89);
            this.btnPackageAction.Click += BtnPackageAction_Click;

            this.btnSleepAction = new Button
            {
                Text = "Khép cửa tiệm\n& Nghỉ ngơi",
                Location = new Point(175, 150),
                Size = new Size(250, 74),
                BackColor = System.Drawing.Color.FromArgb(52, 85, 115),
                ForeColor = System.Drawing.Color.White,
                Font = GdiCache.Consolas105Bold,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Visible = false
            };
            this.btnSleepAction.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(180, 195, 215);
            this.btnSleepAction.Click += (s, e) =>
            {
                isMerchantShopOpen = false;
                pnlMerchantShopOverlay.Visible = false;
                StartNewDay(currentDay + 1);
            };

            this.picWorkbench.Controls.AddRange(new Control[]
            {
                this.lblNoteTag,
                this.txtNoteBox,
                this.btnPackageAction,
                this.btnSleepAction
            });
            this.Controls.Add(this.picWorkbench);

            this.pnlShelfOverlay = new GamePanel
            {
                Location = new Point(98, 58),
                Size = new Size(580, 350),
                BackColor = System.Drawing.Color.FromArgb(34, 22, 16),
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false
            };

            this.lblShelfTitle = new GameLabel
            {
                Text = "TỦ KÍNH CHỨA HOA (Chọn chậu đặt lên bàn)",
                Location = new Point(14, 10),
                AutoSize = true,
                ForeColor = System.Drawing.Color.Gold,
                Font = GdiCache.Consolas10Bold
            };

            this.btnCloseShelf = new Button
            {
                Text = "Đóng tủ",
                Location = new Point(475, 6),
                Size = new Size(92, 28),
                BackColor = System.Drawing.Color.DarkRed,
                ForeColor = System.Drawing.Color.White,
                FlatStyle = FlatStyle.Flat
            };
            this.btnCloseShelf.Click += (s, e) => { isShelfOpen = false; pnlShelfOverlay.Visible = false; SoundManager.PlayShelf(); UpdateLiveDebugInfo(); };
            this.pnlShelfOverlay.Controls.AddRange(new Control[] { this.lblShelfTitle, this.btnCloseShelf });

            for (int i = 0; i < 8; i++)
            {
                int idx = i;
                int col = i % 4, row = i / 4;
                Button slotBtn = new Button
                {
                    Location = new Point(16 + col * 138, 46 + row * 145),
                    Size = new Size(130, 135),
                    BackColor = System.Drawing.Color.FromArgb(48, 32, 24),
                    ForeColor = System.Drawing.Color.Wheat,
                    Font = GdiCache.Consolas85Bold,
                    TextAlign = ContentAlignment.BottomCenter,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                slotBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(130, 95, 55);
                slotBtn.Paint += (s, e) => DrawMiniPotOnShelf(e.Graphics, idx, slotBtn.Width, slotBtn.Height);
                slotBtn.Click += (s, e) => OnShelfSlotClicked(idx);
                this.shelfSlotButtons.Add(slotBtn);
                this.pnlShelfOverlay.Controls.Add(slotBtn);
            }
            this.Controls.Add(this.pnlShelfOverlay);

            this.pnlMerchantShopOverlay = new GamePanel
            {
                Location = new Point(88, 48),
                Size = new Size(600, 370),
                BackColor = System.Drawing.Color.FromArgb(30, 22, 28),
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false
            };
            this.Controls.Add(this.pnlMerchantShopOverlay);

            this.picCustomerWindow = new GameBox
            {
                Location = new Point(700, 48),
                Size = new Size(554, 370),
                BackColor = System.Drawing.Color.FromArgb(22, 24, 32),
                BorderStyle = BorderStyle.FixedSingle
            };

            this.picCustomerWindow.Paint += PicCustomerWindow_Paint;
            this.picCustomerWindow.MouseClick += PicCustomerWindow_MouseClick;
            this.picCustomerWindow.MouseMove += PicCustomerWindow_MouseMove;

            this.btnDoorLetter = new Button
            {
                Text = "",
                Location = new Point((554 - 54) / 2, 232),
                Size = new Size(54, 18),
                Visible = false
            };
            this.picCustomerWindow.Controls.Add(this.btnDoorLetter);
            this.Controls.Add(this.picCustomerWindow);

            this.picBookCanvas = new GameBox
            {
                Location = new Point(12, 430),
                Size = new Size(676, 285),
                BackColor = System.Drawing.Color.FromArgb(34, 24, 18),
                Cursor = Cursors.Hand
            };
            this.picBookCanvas.Paint += PicBookCanvas_Paint;
            this.picBookCanvas.MouseClick += PicBookCanvas_MouseClick;

            this.btnBookPrev = new GameButton { Text = "< Lật trước", Location = new Point(16, 250), Size = new Size(105, 26), BackColor = System.Drawing.Color.FromArgb(65, 48, 38), ForeColor = System.Drawing.Color.Wheat, FlatStyle = FlatStyle.Flat, Font = GdiCache.Consolas85Bold, Visible = false };
            this.btnBookToc = new GameButton { Text = "Mục Lục", Location = new Point(220, 250), Size = new Size(105, 26), BackColor = System.Drawing.Color.FromArgb(85, 62, 42), ForeColor = System.Drawing.Color.Gold, FlatStyle = FlatStyle.Flat, Font = GdiCache.Consolas85Bold, Visible = false };
            this.btnBookClose = new GameButton { Text = "Gấp sách", Location = new Point(345, 250), Size = new Size(105, 26), BackColor = System.Drawing.Color.FromArgb(95, 45, 40), ForeColor = System.Drawing.Color.White, FlatStyle = FlatStyle.Flat, Font = GdiCache.Consolas85Bold, Visible = false };
            this.btnBookNext = new GameButton { Text = "Lật sau >", Location = new Point(555, 250), Size = new Size(105, 26), BackColor = System.Drawing.Color.FromArgb(65, 48, 38), ForeColor = System.Drawing.Color.Wheat, FlatStyle = FlatStyle.Flat, Font = GdiCache.Consolas85Bold, Visible = false };

            this.btnBookPrev.Click += (s, e) => { if (bookSpread > 0) { SoundManager.PlayPageFlip(); bookSpread--; UpdateBookButtons(); picBookCanvas.Invalidate(); UpdateLiveDebugInfo(); } };
            this.btnBookToc.Click += (s, e) => { SoundManager.PlayPageFlip(); bookSpread = 0; UpdateBookButtons(); picBookCanvas.Invalidate(); UpdateLiveDebugInfo(); };
            this.btnBookNext.Click += (s, e) => { if (bookSpread < 7) { SoundManager.PlayPageFlip(); bookSpread++; UpdateBookButtons(); picBookCanvas.Invalidate(); UpdateLiveDebugInfo(); } };
            this.btnBookClose.Click += (s, e) => { isBookOpen = false; UpdateBookButtons(); SoundManager.PlayPageFlip(); picBookCanvas.Invalidate(); UpdateLiveDebugInfo(); };

            this.picBookCanvas.Controls.AddRange(new Control[] { this.btnBookPrev, this.btnBookToc, this.btnBookClose, this.btnBookNext });
            this.Controls.Add(this.picBookCanvas);

            this.picPlayerCard = new GameBox
            {
                Location = new Point(700, 430),
                Size = new Size(310, 285),
                BackColor = System.Drawing.Color.FromArgb(28, 24, 30),
                BorderStyle = BorderStyle.FixedSingle
            };
            this.picPlayerCard.Paint += PicPlayerCard_Paint;
            this.picPlayerCard.MouseMove += PicPlayerCard_MouseMove;
            this.Controls.Add(this.picPlayerCard);

            this.pnlItemsBox = new GamePanel
            {
                Location = new Point(1022, 430),
                Size = new Size(232, 285),
                BackColor = System.Drawing.Color.FromArgb(28, 24, 30),
                BorderStyle = BorderStyle.FixedSingle
            };
            this.lblItemHeader = new GameLabel { Text = "VẬT PHẨM HỖ TRỢ", Location = new Point(12, 6), AutoSize = true, ForeColor = System.Drawing.Color.FromArgb(212, 163, 89), Font = GdiCache.Consolas95Bold };
            this.pnlItemsBox.Controls.Add(this.lblItemHeader);

            for (int i = 0; i < 6; i++)
            {
                int idx = i;
                GameButton btnIt = new GameButton
                {
                    Location = new Point(10, 28 + i * 41),
                    Size = new Size(210, 37),
                    BackColor = System.Drawing.Color.FromArgb(44, 38, 48),
                    ForeColor = System.Drawing.Color.White,
                    Font = GdiCache.Consolas85Bold,
                    TextAlign = ContentAlignment.TopCenter,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                btnIt.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(95, 80, 105);
                btnIt.Paint += (s, e) => DrawItemCooldownBar(e.Graphics, btnIt, SubItems[idx]);
                btnIt.Click += (s, e) => UseSubItem(SubItems[idx]);
                this.itemSlotButtons.Add(btnIt);
                this.pnlItemsBox.Controls.Add(btnIt);
            }
            this.Controls.Add(this.pnlItemsBox);

            this.pnlAdminPanel = new GamePanel { Size = new Size(340, 270), Location = new Point(470, 50), BackColor = System.Drawing.Color.FromArgb(20, 20, 28), BorderStyle = BorderStyle.FixedSingle, Visible = false };
            this.pnlLiveDebugPanel = new GamePanel { Size = new Size(495, 535), Location = new Point(760, 46), BackColor = System.Drawing.Color.FromArgb(14, 20, 18), BorderStyle = BorderStyle.FixedSingle, Visible = false };
            this.txtLiveDebugConsole = new TextBox
            {
                Location = new Point(10, 32),
                Size = new Size(472, 492),
                Multiline = true,
                ReadOnly = true,
                WordWrap = false,
                ScrollBars = ScrollBars.Vertical,
                BackColor = System.Drawing.Color.FromArgb(10, 15, 14),
                ForeColor = System.Drawing.Color.PaleGreen,
                Font = GdiCache.Consolas8Regular,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.txtLiveDebugConsole.MouseDown += (s, e) => isUserScrollingDebug = true;
            this.txtLiveDebugConsole.MouseUp += (s, e) => isUserScrollingDebug = false;
            this.txtLiveDebugConsole.MouseLeave += (s, e) => isUserScrollingDebug = false;

            this.Controls.Add(this.pnlAdminPanel);
            this.Controls.Add(this.pnlLiveDebugPanel);

            this.pnlStartScreen = new GamePanel
            {
                Location = new Point(0, 0),
                Size = new Size(1280, 765),
                BackColor = System.Drawing.Color.FromArgb(16, 13, 18)
            };
            this.pnlStartScreen.Paint += PnlStartScreen_Paint;

            this.btnStartOpenSaves = new Button
            {
                Text = "BẮT ĐẦU (CHỌN Ô SAVE V5)",
                Location = new Point(470, 250),
                Size = new Size(320, 52),
                BackColor = System.Drawing.Color.FromArgb(48, 88, 62),
                ForeColor = System.Drawing.Color.White,
                Font = GdiCache.Consolas11Bold,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            this.btnStartOpenSaves.FlatAppearance.BorderColor = System.Drawing.Color.Gold;
            this.btnStartOpenSaves.Click += (s, e) => OpenSaveSlotsPanel();

            this.btnStartQuickContinue = new Button
            {
                Text = "TIẾP TỤC LẦN CHƠI GẦN NHẤT",
                Location = new Point(470, 318),
                Size = new Size(320, 48),
                BackColor = System.Drawing.Color.FromArgb(58, 48, 74),
                ForeColor = System.Drawing.Color.Wheat,
                Font = GdiCache.Consolas105Bold,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            this.btnStartQuickContinue.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(145, 115, 75);
            this.btnStartQuickContinue.Click += (s, e) =>
            {
                int latest = SaveManager.FindLatestSaveSlot();
                if (latest > 0) LoadGameFromSlot(latest);
            };

            this.btnStartExit = new Button
            {
                Text = "THOÁT TRÒ CHƠI (EXIT)",
                Location = new Point(470, 382),
                Size = new Size(320, 48),
                BackColor = System.Drawing.Color.FromArgb(88, 38, 40),
                ForeColor = System.Drawing.Color.White,
                Font = GdiCache.Consolas105Bold,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            this.btnStartExit.FlatAppearance.BorderColor = System.Drawing.Color.IndianRed;
            this.btnStartExit.Click += (s, e) => Application.Exit();

            this.pnlSaveSelectBox = new GamePanel
            {
                Location = new Point(340, 225),
                Size = new Size(580, 385),
                BackColor = System.Drawing.Color.FromArgb(26, 20, 25),
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false
            };

            this.pnlStartScreen.Controls.AddRange(new Control[] { this.btnStartOpenSaves, this.btnStartQuickContinue, this.btnStartExit, this.pnlSaveSelectBox });
            this.Controls.Add(this.pnlStartScreen);

            this.pnlSettingsOverlay = new GamePanel
            {
                Location = new Point(450, 145),
                Size = new Size(380, 410),
                BackColor = System.Drawing.Color.FromArgb(24, 20, 26),
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false
            };
            this.Controls.Add(this.pnlSettingsOverlay);

            this.KeyDown += Form1_KeyDown;

            this.pnlDebuff = new AlphaPanel
            {
                Location = new Point(0, 0),
                Size = ClientSize,
                Visible = false
            };
            this.pnlDebuff.Paint += DrawDebuffIcon;
            this.Controls.Add(pnlDebuff);

            this.ResumeLayout(false);
        }
    }
}