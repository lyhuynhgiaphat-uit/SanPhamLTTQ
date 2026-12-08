using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace RitualFlowerShop_V03
{
    public partial class Form1 : Form
    {
        private List<PlantDef> AllEncyclopediaPlants;
        private List<PottedInstance> DailyShelfPlants = new List<PottedInstance>();
        private List<CustomerDef> DailyCustomers = new List<CustomerDef>();
        private List<SubItemDef> SubItems;
        private List<string> PermanentQuillNotes = new List<string>();
        private List<SavedLetter> DeskLetters = new List<SavedLetter>();

        private enum DayPhase { PrepTime, CustomerWaiting, Testing5Sec, MerchantEvening }
        private DayPhase currentPhase = DayPhase.PrepTime;

        private int currentDay = 1;
        private int customerIndex = 0;
        private int timeLeft = 180;
        private int testDelayCounter = 0;
        private bool pendingAnswerCorrect = false;
        private PlantDef pendingChosenPlant = null;

        // selectedSlot = -1 nghĩa là trên khăn vải chưa đặt chậu nào (lúc mới vào đầu ngày)
        private int selectedSlot = -1;
        private bool isShelfOpen = false;
        private bool isBookOpen = false;
        private int bookSpread = 0;
        private string currentInspectNote = "";

        private int dailyMistakes = 0;
        private const int MAX_DAILY_MISTAKES = 3;
        private int coins = 15;

        // Debuff giác quan & ngôn ngữ
        private bool debuffColorBlind = false;
        private bool debuffNoSmell = false;
        private bool debuffNoSound = false;
        private bool debuffNoTouch = false;
        private bool debuffLangVisual = false;
        private bool dimColorPenalty = false;

        // Buff tạm thời cho chậu hiện tại
        private bool tempPrismBoost = false;
        private bool tempMintBoost = false;
        private bool tempOilBoost = false;

        // Cửa hàng Thương nhân & Thư
        private string merchantDialogue = "";
        private bool isMerchantShopOpen = false;
        private bool day3GiftOpened = false;
        private Rectangle merchantFigureRect = new Rectangle(115, 48, 100, 242);
        private Rectangle customerFigureRect = new Rectangle(140, 85, 90, 205);

        private Random rng = new Random();
        private Timer uiMainTimer;
        private ToolTip mainToolTip = new ToolTip();

        private Panel pnlTopStatus, pnlAdminPanel, pnlMerchantShopOverlay, pnlShelfOverlay;
        private Button btnToolShelf, btnToolLook, btnToolSmell, btnToolTouch, btnToolListen;
        private PictureBox picWorkbench, picCustomerWindow, picBookCanvas, picPlayerCard;
        private Label lblNoteTag;
        private TextBox txtNoteBox;
        private Button btnPackageAction, btnSleepAction, btnSkipPrep, btnDoorLetter, btnBookPrev, btnBookToc, btnBookNext, btnBookClose;
        private List<Button> shelfSlotButtons = new List<Button>();
        private List<Button> itemSlotButtons = new List<Button>();
        private List<(Rectangle Rect, int TargetSpread)> tocHitboxes = new List<(Rectangle, int)>();
        private List<(Rectangle Rect, SavedLetter Letter)> deskLetterHitboxes = new List<(Rectangle, SavedLetter)>();

        public Form1()
        {
            InitializeComponent();
            AllEncyclopediaPlants = GameDatabase.GetAllPlants();
            SubItems = GameDatabase.GetDefaultSubItems();
            BuildLayout();
            StartNewDay(1);
        }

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

        // ================= LUỒNG NGÀY & THƯ TAY XẾP TRÊN BÀN =================

        private void StartNewDay(int day)
        {
            currentDay = day;
            customerIndex = 0;
            isBookOpen = false;
            bookSpread = 0;
            isMerchantShopOpen = false;
            pnlMerchantShopOverlay.Visible = false;
            UpdateBookButtons();

            dailyMistakes = 0;
            debuffColorBlind = debuffNoSmell = debuffNoSound = debuffNoTouch = debuffLangVisual = dimColorPenalty = false;

            foreach (var item in SubItems)
            {
                if (item.DailyChargesMax > 0)
                    item.DailyChargesLeft = item.DailyChargesMax;
                item.CurrentCooldown = 0;
            }
            RefreshItemButtons();

            btnDoorLetter.Visible = true;
            if (currentDay == 1)
            {
                btnDoorLetter.Text = "Thư dán ở cửa";
                btnDoorLetter.BackColor = Color.FromArgb(235, 215, 165);
            }
            else if (currentDay == 2)
            {
                btnDoorLetter.Text = "Thư dán ở cửa";
                btnDoorLetter.BackColor = Color.FromArgb(235, 215, 165);
            }
            else if (currentDay == 3 && !day3GiftOpened)
            {
                btnDoorLetter.Text = "Hộp quà & Thư đính kèm";
                btnDoorLetter.BackColor = Color.FromArgb(215, 165, 95);
            }
            else
            {
                btnDoorLetter.Visible = false;
            }

            var shuffled = AllEncyclopediaPlants.OrderBy(x => rng.Next()).ToList();
            DailyCustomers = new List<CustomerDef>
            {
                CreateCustomer("Bà Lão Bán Bánh", shuffled[0], Color.FromArgb(115, 105, 115)),
                CreateCustomer("Anh Thợ Rèn", shuffled[1], Color.FromArgb(105, 78, 65)),
                CreateCustomer("Người Phụ Nữ Áo Mưa", shuffled[2], Color.FromArgb(65, 100, 82))
            };

            int shelfCount = rng.Next(6, 9);
            var shelfPool = new List<PlantDef> { shuffled[0], shuffled[1], shuffled[2] };
            shelfPool.AddRange(shuffled.Skip(3).Take(shelfCount - 3));
            shelfPool = shelfPool.OrderBy(x => rng.Next()).ToList();

            DailyShelfPlants.Clear();
            for (int i = 0; i < shelfPool.Count; i++)
                DailyShelfPlants.Add(new PottedInstance { SlotIndex = i, Def = shelfPool[i] });

            // Lúc mới vào đầu ngày: Chưa bày sẵn cây lên bàn
            selectedSlot = -1;
            txtNoteBox.Text = "";
            RefreshShelfSlotTexts();

            currentPhase = DayPhase.PrepTime;
            timeLeft = 180;
            btnSkipPrep.Visible = true;
            btnPackageAction.Enabled = false;
            btnPackageAction.Text = "CHỜ\nKHÁCH";
            currentInspectNote = "Bàn làm việc đang trống. Mở tủ CÂY bên trái để chọn chậu đặt lên.";

            UpdateWorkbenchControlsVisibility();
            picWorkbench.Invalidate();
            picCustomerWindow.Invalidate();
            picPlayerCard.Invalidate();
            picBookCanvas.Invalidate();
            pnlTopStatus.Invalidate();

            uiMainTimer.Stop();
            uiMainTimer.Start();
        }

        private void AddOrUpdateDeskLetter(string shortLabel, string title, string content)
        {
            if (!DeskLetters.Any(x => x.Title == title))
            {
                DeskLetters.Add(new SavedLetter { ShortLabel = shortLabel, Title = title, Content = content });
                picBookCanvas.Invalidate();
            }
        }

        private void BtnDoorLetter_Click(object sender, EventArgs e)
        {
            if (currentDay == 1)
            {
                string title = "Lá Thư Dán Ở Cửa (Ngày 1)";
                string body =
                    "Gửi người tiếp quản tiệm hoa,\n\n" +
                    "Khi cậu đọc được những dòng này, chắc hẳn tôi đã rời khỏi vùng biên giới đầy sương mù này rồi. Những loài cây trong tủ kính kia không phải cỏ hoa thông thường — mỗi chậu đều giữ một mảnh ký ức hoặc lời thề cổ xưa. Đừng bao giờ giao nhầm cây cho khách; hãy soi kỹ từng cánh hoa, ngửi mùi nhựa, lắng nghe tiếng vang trong thân cây và đối chiếu với cuốn Dược Điển cũ trên bàn.\n\n" +
                    "Nhưng tôi phải dặn cậu điều này trước khi mở cửa: ở nơi này, không có nghi lễ nào là miễn phí. Mỗi lần cắt cành trao cho khách, làn sương của tiệm sẽ đòi một phần nhận thức làm thuế. Ban đầu, nó chỉ lấy đi sắc màu trong đôi mắt cậu, khiến mọi loài hoa hóa thành một màu xám tro cho đến khi cậu chợp mắt qua đêm. Đừng hoảng sợ — tôi đã để lại chiếc Kính Lọc Quang Phổ trên bàn, đưa chậu cây qua thấu kính ấy cậu sẽ thấy lại màu thật của nó.\n\n" +
                    "Bên cạnh chiếc kính còn có cây Bút Lông Ngỗng. Nếu sợ bóng tối trong cuốn Dược Điển nuốt mất mặt chữ, hãy dùng nó chép lại những đặc điểm quan trọng vào trang cuối của sổ; mực ngỗng trời không bao giờ bị phai nhòa.\n\n" +
                    "Và hãy luôn để mắt tới tấm gương nhỏ trước mặt mình. Nếu cậu làm sai nghi lễ, khí độc phản tác dụng sẽ ăn mòn dần nhân dạng của cậu trong gương. Một lần sai thì đường nét khuôn mặt mờ nhòa biến mất, hai lần sai thì nửa dung mạo bị xóa rỗng... đến lần thứ ba, cậu sẽ hoàn toàn đánh mất chính mình và trở thành một bóng ma vô danh khác trong tiệm này.\n\n" +
                    "Bảo trọng nhé,\nNgười trông tiệm cũ.";

                MessageBox.Show(body, title);
                btnDoorLetter.Visible = false;
                AddOrUpdateDeskLetter("Thư Ngày 1", title, body);
            }
            else if (currentDay == 2)
            {
                string title = "Mẩu Giấy Dưới Khe Cửa (Ngày 2)";
                string body =
                    "Gửi người ở lại,\n\n" +
                    "Sương ngoài phố hôm nay đặc quánh hơn hôm qua nhiều, chứng tỏ ranh giới của tiệm đang bắt đầu rung chuyển. Từ hôm nay, khoản thuế sau mỗi nghi lễ sẽ không còn nhẹ nhàng dừng lại ở đôi mắt nữa — nó sẽ lần lượt khóa chặt khứu giác, làm ù đặc đôi tai và khiến các đầu ngón tay cậu tê cứng mất hết cảm giác.\n\n" +
                    "Nếu lỡ trao nhầm hoa, dòng mực đen trong Dược Điển cũng sẽ trào ngược lên, nuốt chửng từng dòng ghi chép của loài cây đó.\n\n" +
                    "Hãy cố giữ lại từng đồng xu khách trả. Cuối đêm nay gã thương nhân áo choàng sẽ ghé qua; thứ thuốc nhỏ bạc hà và dầu gió của lão tuy đắt đỏ nhưng là cách duy nhất để đánh thức các giác quan đang ngủ mê của cậu.\n\n" +
                    "Đừng để khuôn mặt trong gương bị ăn mòn thêm nữa.";

                MessageBox.Show(body, title);
                btnDoorLetter.Visible = false;
                AddOrUpdateDeskLetter("Thư Ngày 2", title, body);
            }
            else if (currentDay == 3)
            {
                if (!day3GiftOpened)
                {
                    day3GiftOpened = true;
                    var chime = SubItems.First(x => x.Id == "BrassChime");
                    chime.IsOwned = true;
                    chime.DailyChargesLeft = chime.DailyChargesMax;
                    RefreshItemButtons();
                }

                string title = "Thư Đính Kèm Hộp Quà (Ngày 3)";
                string body =
                    "Bên trong chiếc hộp gỗ cũ kỹ đặt trước thềm cửa là một chiếc Chuông Gió Đồng Thau phủ đầy rêu xanh, đi kèm một phong thư sờn mép:\n\n" +
                    "\"Nếu cậu vẫn còn giữ được nhân dạng của mình tới ngày thứ ba, món đồ này thuộc về cậu.\n\n" +
                    "Khi màn sương chạm tới tầng sâu nhất của tâm trí, thứ bị đem ra đóng thuế sẽ là chính ngôn ngữ của con người. Lời của những vị khách bước vào tiệm có thể đứt quãng thành những khoảng trống vô nghĩa, và mặt chữ trong Dược Điển cũng sẽ nhòe đi như bị nước mưa làm ướt.\n\n" +
                    "Mỗi ngày một lần, khi đứng trước một vị khách mà cậu không tài nào hiểu nổi họ đang tìm kiếm điều gì, hãy khẽ rung chiếc chuông đồng này. Tiếng ngân của nó sẽ xua tan sự hỗn loạn trong câu chữ của họ — dù cái giá phải trả là thế giới quanh cậu sẽ hơi nhạt màu đi đôi chút.\n\n" +
                    "Chúc cậu bình an qua đêm nay.\"";

                MessageBox.Show(body, title);
                btnDoorLetter.Visible = false;
                AddOrUpdateDeskLetter("Thư Ngày 3", title, body);
            }
        }

        private CustomerDef CreateCustomer(string name, PlantDef targetPlant, Color coat)
        {
            // Bỏ phần giải thích trong ngoặc đơn khi khách nói chuyện
            int parenIdx = targetPlant.Purpose.IndexOf('(');
            string cleanPurpose = parenIdx > 0
                ? targetPlant.Purpose.Substring(0, parenIdx).Trim().TrimEnd('.') + "."
                : targetPlant.Purpose;

            string full = $"\"Xin hãy giúp tôi... Tôi đang tìm loài cây có công dụng: {cleanPurpose}\"";
            string[] words = cleanPurpose.Split(' ');
            if (words.Length > 3)
            {
                words[1] = "[...]";
                words[words.Length - 2] = "[...]";
            }
            string corrupted = $"\"Xin hãy giúp tôi... Tôi đang tìm loài cây có công dụng: {string.Join(" ", words)}\"";

            string statusDesc = "";
            string itemDesc = "";
            switch (targetPlant.Id)
            {
                case "DangTieu":
                    statusDesc = "Ánh mắt lơ đễnh, thỉnh thoảng lẩm bẩm một cái tên cũ như đang cố níu giữ điều gì sắp quên.";
                    itemDesc = "Một chiếc lồng đèn giấy đã tắt lửa và tấm ảnh chân dung mờ nhòe.";
                    break;
                case "ChuongMu":
                    statusDesc = "Trán lấm tấm mồ hôi lạnh, tay ôm chặt lấy bả vai đang run lên từng cơn.";
                    itemDesc = "Cuộn băng vải thấm máu khô và một bình nước nhỏ.";
                    break;
                case "NgaiTro":
                    statusDesc = "Liên tục ngoái nhìn ra sau lưng với vẻ hoảng hốt, dưới gấu áo dính đầy tro bụi.";
                    itemDesc = "Một lá bùa giấy đã cháy xém một góc.";
                    break;
                case "TuyetMu":
                    statusDesc = "Hai gò má đỏ bừng vì sốt cao nhưng hàm răng lại đánh vào nhau lập cập vì rét.";
                    itemDesc = "Chiếc khăn choàng len ướt đẫm sương đêm.";
                    break;
                case "GaiMatMeo":
                    statusDesc = "Ánh mắt sắc lạnh nhưng đầy nghi kỵ, liên tục bóp chặt thái dương như đang chống lại ảo ảnh.";
                    itemDesc = "Một chiếc gương đồng nhỏ bị nứt đôi và túi tiền da.";
                    break;
                case "HongDai":
                    statusDesc = "Quầng mắt thâm sâu trũng xuống, bước đi lảo đảo vì nhiều đêm liền không chợp mắt.";
                    itemDesc = "Một chiếc gối nhỏ thêu hoa văn cũ kỹ.";
                    break;
                case "VongUu":
                    statusDesc = "Đôi vai trĩu nặng, giọng nói khản đặc như vừa trải qua một mất mát không thể nguôi ngoai.";
                    itemDesc = "Một chiếc nhẫn bạc cũ bọc trong mảnh lụa đen.";
                    break;
                case "LeBiec":
                    statusDesc = "Gương mặt cứng đờ vô cảm, lồng ngực phập phồng nghẹn ứ nhưng khóe mắt khô khốc.";
                    itemDesc = "Một bức thư chưa từng được gửi đi.";
                    break;
                case "ThuyTinh":
                    statusDesc = "Vẻ mặt bình thản lạ thường, ánh nhìn hướng về khoảng không bên cạnh như đang đi cùng ai đó.";
                    itemDesc = "Một chiếc đồng hồ quả quýt đã ngừng chạy.";
                    break;
                case "BangTam":
                    statusDesc = "Hơi thở gấp gáp, bàn tay run rẩy bám chặt lấy mép bậu cửa sổ.";
                    itemDesc = "Một chùm chìa khóa sắt leng keng.";
                    break;
                case "TanTro":
                    statusDesc = "Môi tím tái, quần áo phủ một lớp băng mỏng như vừa vượt qua dãy núi tuyết.";
                    itemDesc = "Một hộp diêm ẩm ướt và chiếc bi đông rỗng.";
                    break;
                default:
                    statusDesc = "Cánh tay phải quấn chặt lớp vải thô đang rỉ máu tươi.";
                    itemDesc = "Một chiếc búa rèn nhỏ đeo bên thắt lưng.";
                    break;
            }

            return new CustomerDef
            {
                Name = name,
                RequiredPlantId = targetPlant.Id,
                HintPurpose = cleanPurpose,
                FullDialogue = full,
                CorruptedDialogue = corrupted,
                IsDialogueCorrupted = false,
                InspectStatus = statusDesc,
                CarriedItem = itemDesc,
                CoatColor = coat
            };
        }

        private void StartCustomerPhase()
        {
            if (customerIndex >= DailyCustomers.Count)
            {
                uiMainTimer.Stop();
                if (currentDay <= 2)
                {
                    EnterMerchantEvening();
                }
                else
                {
                    SaveProgress();
                    MessageBox.Show($"Bạn đã hoàn thành Ngày {currentDay} và đi ngủ qua đêm.", "Kết Thúc Ngày");
                    StartNewDay(currentDay + 1);
                }
                return;
            }

            foreach (var it in SubItems)
            {
                if (it.IsOwned && !it.IsConsumable && it.CooldownMax > 0 && it.CurrentCooldown > 0)
                    it.CurrentCooldown--;
            }
            tempPrismBoost = false;
            tempMintBoost = false;
            tempOilBoost = false;
            RefreshItemButtons();

            currentPhase = DayPhase.CustomerWaiting;
            timeLeft = rng.Next(150, 181);
            btnSkipPrep.Visible = false;
            btnPackageAction.Enabled = true;
            btnPackageAction.Text = "ĐÓNG\nGÓI";

            UpdateWorkbenchControlsVisibility();
            picCustomerWindow.Invalidate();
            pnlTopStatus.Invalidate();
        }

        private void UiMainTimer_Tick(object sender, EventArgs e)
        {
            if (currentPhase == DayPhase.PrepTime)
            {
                timeLeft--;
                pnlTopStatus.Invalidate();
                if (timeLeft <= 0) StartCustomerPhase();
            }
            else if (currentPhase == DayPhase.CustomerWaiting)
            {
                timeLeft--;
                pnlTopStatus.Invalidate();
                if (timeLeft <= 0)
                {
                    uiMainTimer.Stop();
                    TriggerRitualBacklash("Hết giờ! Vị khách rời đi vì chờ quá lâu.");
                    customerIndex++;
                    StartCustomerPhase();
                    uiMainTimer.Start();
                }
            }
            else if (currentPhase == DayPhase.Testing5Sec)
            {
                testDelayCounter--;
                picCustomerWindow.Invalidate();
                pnlTopStatus.Invalidate();

                if (testDelayCounter <= 0)
                {
                    uiMainTimer.Stop();

                    string taxMsg = ApplyPerceptualTaxByDay();

                    if (pendingAnswerCorrect)
                    {
                        coins += 12;
                        currentPhase = DayPhase.CustomerWaiting;
                        picCustomerWindow.Invalidate();
                        MessageBox.Show(
                            $"Nghi thức thành công! Khách hài lòng với {pendingChosenPlant.Name} (+12 Xu).\n\n" +
                            $"Thuế Nhận Thức: {taxMsg}",
                            "Hoàn Thành Nghi Lễ");
                    }
                    else
                    {
                        picCustomerWindow.Invalidate();
                        TriggerRitualBacklash(
                            $"Nghi thức phản tác dụng với {pendingChosenPlant.Name}! Khách không trả tiền.\n" +
                            $"Thuế Nhận Thức: {taxMsg}");
                    }

                    customerIndex++;
                    StartCustomerPhase();
                    uiMainTimer.Start();
                }
            }
        }

        private string ApplyPerceptualTaxByDay()
        {
            picPlayerCard.Invalidate();
            picWorkbench.Invalidate();

            if (currentDay == 1)
            {
                debuffColorBlind = true;
                return "Sương mù phủ lên thị giác: Màu sắc các loài hoa biến thành xám xịt.";
            }
            else if (currentDay == 2)
            {
                List<int> senses = new List<int>();
                if (!debuffNoSmell) senses.Add(0);
                if (!debuffNoSound) senses.Add(1);
                if (!debuffNoTouch) senses.Add(2);

                if (senses.Count == 0) return "Cả khứu giác, thính giác và xúc giác của bạn đều đã tê liệt.";
                int pick = senses[rng.Next(senses.Count)];
                if (pick == 0) { debuffNoSmell = true; return "Mất Khứu Giác: Không còn ngửi thấy mùi hương của cây."; }
                if (pick == 1) { debuffNoSound = true; return "Ù Tai: Không còn nghe được âm thanh từ chậu cây."; }
                debuffNoTouch = true;
                return "Tê Liệt Xúc Giác: Đầu ngón tay mất cảm giác khi chạm vào hoa.";
            }
            else
            {
                int nextCustIdx = customerIndex + 1;
                if (rng.Next(2) == 0 && nextCustIdx < DailyCustomers.Count)
                {
                    DailyCustomers[nextCustIdx].IsDialogueCorrupted = true;
                    return "Thuế Ngôn Ngữ (Nghe): Lời của vị khách tiếp theo sẽ bị khuyết mất từ khóa.";
                }
                else
                {
                    debuffLangVisual = true;
                    picBookCanvas.Invalidate();
                    return "Thuế Ngôn Ngữ (Nhìn): Mặt chữ trong Dược Điển bắt đầu nhòe đi khó đọc.";
                }
            }
        }

        private void TriggerRitualBacklash(string baseReason)
        {
            dailyMistakes++;
            string extraPenalty = "";

            if (rng.Next(2) == 0)
            {
                var cleanPlants = AllEncyclopediaPlants.Where(p => !p.IsTextCorrupted).ToList();
                if (cleanPlants.Count > 0)
                {
                    var victim = cleanPlants[rng.Next(cleanPlants.Count)];
                    victim.IsTextCorrupted = true;
                    extraPenalty = $"Khí độc trào ngược: Mực đen đã ăn mòn từ khóa của [{victim.Name}] trong Dược Điển.";
                }
                else extraPenalty = ApplyPerceptualTaxByDay();
            }
            else
            {
                extraPenalty = "Sự mất nghĩa trào ngược làm bạn chịu thêm Thuế Nhận Thức: " + ApplyPerceptualTaxByDay();
            }

            picPlayerCard.Invalidate();
            picBookCanvas.Invalidate();

            string identityWarning = dailyMistakes == 1
                ? "Đường nét khuôn mặt bạn trong gương bắt đầu bị ăn mòn mờ nhòa..."
                : (dailyMistakes == 2
                    ? "Hơn nửa khuôn mặt bạn trong gương đã bị xóa rỗng! Sai thêm một lần nữa, bạn sẽ hoàn toàn đánh mất chính mình."
                    : "Nhân dạng của bạn trong gương đã hoàn toàn biến mất...");

            MessageBox.Show(
                $"{baseReason}\n\nPhản tác dụng: {extraPenalty}\n\n{identityWarning}",
                "Nghi Thức Phản Tác Dụng",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            if (dailyMistakes >= MAX_DAILY_MISTAKES)
            {
                MessageBox.Show(
                    "Hình hài và ký ức của bạn đã bị ăn mòn hoàn toàn. Bạn không còn nhớ mình là ai nữa...\nTrò chơi sẽ bắt đầu lại từ Ngày 1.",
                    "Đánh Mất Chính Mình");
                foreach (var p in AllEncyclopediaPlants) p.IsTextCorrupted = false;
                PermanentQuillNotes.Clear();
                DeskLetters.Clear();
                StartNewDay(1);
            }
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
                    bool isBlindNow = debuffColorBlind && !tempPrismBoost;
                    currentInspectNote = isBlindNow
                        ? "[MÙ MÀU]: Màu sắc chậu hoa bị phủ xám xịt! (Dùng Kính Lọc Quang Phổ để khôi phục)"
                        : $"[XEM]: {plant.LookDesc}";
                    break;
                case "smell":
                    bool isNoseBlocked = debuffNoSmell && !tempMintBoost;
                    currentInspectNote = isNoseBlocked
                        ? "[MẤT KHỨU GIÁC]: Không ngửi thấy mùi gì! (Dùng Thuốc Nhỏ Bạc Hà để thông mũi)"
                        : $"[NGỬI]: {plant.SmellDesc}";
                    break;
                case "listen":
                    bool isEarBlocked = debuffNoSound && !tempMintBoost;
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

        private void BtnPackageAction_Click(object sender, EventArgs e)
        {
            if (currentPhase != DayPhase.CustomerWaiting) return;
            if (selectedSlot < 0 || selectedSlot >= DailyShelfPlants.Count) return;

            var chosen = DailyShelfPlants[selectedSlot].Def;
            var cust = DailyCustomers[customerIndex];

            DialogResult confirm = MessageBox.Show(
                $"Bó hoa [Chậu #{selectedSlot + 1}] và trao cho {cust.Name}?",
                "Xác Nhận Trao Hoa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            pendingChosenPlant = chosen;
            pendingAnswerCorrect = (chosen.Id == cust.RequiredPlantId);
            testDelayCounter = 5;
            currentPhase = DayPhase.Testing5Sec;
            btnPackageAction.Enabled = false;
            btnPackageAction.Text = "ĐANG\nTHỬ...";
            picCustomerWindow.Invalidate();
        }

        // ================= VẬT PHẨM HỖ TRỢ =================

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

                mainToolTip.SetToolTip(itemSlotButtons[i], it.HoverShortTip);
            }
        }

        private void DrawItemCooldownBar(Graphics g, Button btn, SubItemDef it)
        {
            if (!it.IsOwned) return;
            Rectangle barBg = new Rectangle(12, btn.Height - 9, btn.Width - 24, 5);
            g.FillRectangle(new SolidBrush(Color.FromArgb(20, 18, 22)), barBg);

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
                g.FillRectangle(new SolidBrush(barCol), barBg.X, barBg.Y, fillW, barBg.Height);
        }

        private void UseSubItem(SubItemDef item)
        {
            if (!item.IsOwned) return;
            if (item.IsConsumable && item.StockCount <= 0) return;

            if (item.Id == "PrismLens")
            {
                tempPrismBoost = true;
                item.CurrentCooldown = item.CooldownMax;
                currentInspectNote = "Đã đưa chậu hoa qua Kính Lọc Quang Phổ — màu sắc thật hiện rõ.";
                picWorkbench.Invalidate();
            }
            else if (item.Id == "MintDrops")
            {
                tempMintBoost = true;
                item.StockCount--;
                currentInspectNote = "Đã nhỏ Thuốc Nhỏ Bạc Hà — mũi và tai đã thông thoáng trở lại.";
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
                currentInspectNote = "Tiếng chuông ngân vang, khôi phục lại những từ khóa bị mất trong lời khách.";
                picCustomerWindow.Invalidate();
                picWorkbench.Invalidate();
            }
            else if (item.Id == "QuillPen")
            {
                string input = PromptInputDialog("Bút Lông Ngỗng — Viết ghi chú tay vào lề sổ (Không bao giờ bị mực đen ăn mòn):", "Bút Lông Ngỗng");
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
        }

        private string PromptInputDialog(string text, string caption)
        {
            Form prompt = new Form()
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
            };
            Label textLabel = new Label() { Left = 14, Top = 14, Width = 380, Height = 35, Text = text, Font = new Font("Segoe UI", 9f) };
            TextBox textBox = new TextBox() { Left = 14, Top = 54, Width = 375, BackColor = Color.FromArgb(235, 224, 198), ForeColor = Color.Black, Font = new Font("Consolas", 9.5f) };
            Button confirmation = new Button() { Text = "Chép vào sổ", Left = 270, Width = 118, Top = 88, Height = 30, BackColor = Color.FromArgb(52, 105, 68), FlatStyle = FlatStyle.Flat, DialogResult = DialogResult.OK };
            prompt.Controls.AddRange(new Control[] { textLabel, textBox, confirmation });
            prompt.AcceptButton = confirmation;
            return prompt.ShowDialog(this) == DialogResult.OK ? textBox.Text : "";
        }

        private void SaveProgress()
        {
            try { File.WriteAllText("save_v063.txt", $"Day={currentDay};Coins={coins};Notes={PermanentQuillNotes.Count}"); } catch { }
        }

        // ================= VẼ BÀN LÀM VIỆC (Bỏ bong bóng nói, dùng thẻ ghi chép phẳng) =================

        private void PnlTopStatus_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            string phaseText = currentPhase == DayPhase.PrepTime
                ? $"NGÀY {currentDay}  |  CHUẨN BỊ: {timeLeft / 60:D2}:{timeLeft % 60:D2}"
                : (currentPhase == DayPhase.MerchantEvening
                    ? $"ĐÊM NGÀY {currentDay}  |  LÃO THƯƠNG NHÂN GHÉ TIỆM"
                    : (currentPhase == DayPhase.Testing5Sec
                        ? $"NGÀY {currentDay}  |  KHÁCH ĐANG THỬ HOA... ({testDelayCounter}s)"
                        : $"NGÀY {currentDay}  |  KHÁCH {customerIndex + 1}/{DailyCustomers.Count}  |  ĐỢI: {timeLeft / 60:D2}:{timeLeft % 60:D2}"));

            Brush timeBrush = (timeLeft <= 30 && currentPhase == DayPhase.CustomerWaiting) ? Brushes.OrangeRed : Brushes.Wheat;
            g.DrawString(phaseText, new Font("Consolas", 10.5f, FontStyle.Bold), timeBrush, 14, 8);
            g.DrawString($"XU: {coins}", new Font("Consolas", 10.5f, FontStyle.Bold), Brushes.Gold, 620, 8);
        }

        private void PicWorkbench_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int w = picWorkbench.Width, h = picWorkbench.Height;

            g.Clear(dimColorPenalty ? Color.FromArgb(36, 32, 30) : Color.FromArgb(46, 30, 22));
            for (int y = 0; y < h; y += 28)
                g.DrawLine(new Pen(Color.FromArgb(32, 20, 14), 2), 0, y, w, y);

            // Nếu là cuối ngày (Thương nhân tới): Không bày cây, chỉ hiển thị bàn đóng cửa đi ngủ
            if (currentPhase == DayPhase.MerchantEvening)
            {
                g.DrawString("Cửa tiệm đã vắng khách. Bấm vào Lão Thương Nhân bên cửa sổ để xem hàng, hoặc đóng cửa đi ngủ.",
                    new Font("Segoe UI", 9.5f, FontStyle.Italic), Brushes.Wheat, new RectangleF(45, 75, 510, 50));
                return;
            }

            // Khăn vải lót chậu
            Rectangle clothRect = new Rectangle(115, 42, 315, 215);
            g.FillRectangle(new SolidBrush(Color.FromArgb(118, 114, 110)), clothRect);
            g.DrawRectangle(new Pen(Color.FromArgb(75, 72, 68), 3), clothRect);

            if (selectedSlot >= 0 && selectedSlot < DailyShelfPlants.Count)
            {
                var p = DailyShelfPlants[selectedSlot].Def;
                bool showGrey = (debuffColorBlind && !tempPrismBoost) || dimColorPenalty;
                DrawDetailedPlant(g, p, 272, 180, showGrey);
                g.DrawString($"[Chậu #{selectedSlot + 1}]", new Font("Consolas", 9.5f, FontStyle.Bold), Brushes.Gold, 235, 12);
            }
            else
            {
                g.DrawString("(Chưa đặt chậu hoa lên bàn)", new Font("Consolas", 9f, FontStyle.Italic), Brushes.LightGray, 178, 140);
            }

            // Thẻ giấy ghi nhận cảm quan nằm phẳng ở đáy bàn (thay cho bong bóng thoại nhọn chỉ vào cây)
            Rectangle noteStripRect = new Rectangle(14, 272, 430, 82);
            g.FillRectangle(new SolidBrush(Color.FromArgb(234, 224, 200)), noteStripRect);
            g.DrawRectangle(new Pen(Color.FromArgb(95, 72, 48), 2), noteStripRect);
            g.DrawString("GHI NHẬN CẢM QUAN:", new Font("Consolas", 8f, FontStyle.Bold), Brushes.SaddleBrown, noteStripRect.X + 8, noteStripRect.Y + 5);
            g.DrawString(currentInspectNote, new Font("Segoe UI", 8.6f, FontStyle.Bold), new SolidBrush(Color.FromArgb(30, 22, 18)), new RectangleF(noteStripRect.X + 8, noteStripRect.Y + 22, noteStripRect.Width - 16, 54));
        }

        private void DrawDetailedPlant(Graphics g, PlantDef p, int cx, int baseY, bool desaturated)
        {
            Color fCol = desaturated ? Color.FromArgb(135, 135, 142) : p.FlowerColor;
            g.FillRectangle(new SolidBrush(desaturated ? Color.FromArgb(75, 82, 75) : Color.FromArgb(52, 98, 48)), cx - 5, baseY - 82, 10, 82);
            using (SolidBrush fb = new SolidBrush(fCol))
            {
                g.FillEllipse(fb, cx - 28, baseY - 115, 56, 44);
                g.DrawEllipse(new Pen(Color.Black, 2), cx - 28, baseY - 115, 56, 44);
            }
            Color potCol = p.PotType == "porcelain" ? Color.SlateGray : (p.PotType == "stone" ? Color.FromArgb(55, 58, 64) : Color.Sienna);
            g.FillRectangle(new SolidBrush(potCol), cx - 32, baseY, 64, 52);
            g.DrawRectangle(new Pen(Color.Black, 2), cx - 32, baseY, 64, 52);
            g.FillRectangle(new SolidBrush(potCol), cx - 38, baseY - 10, 76, 12);
            g.DrawRectangle(new Pen(Color.Black, 2), cx - 38, baseY - 10, 76, 12);
        }

        private void DrawMiniPotOnShelf(Graphics g, int slotIdx, int w, int h)
        {
            if (slotIdx >= DailyShelfPlants.Count) return;
            var p = DailyShelfPlants[slotIdx].Def;
            int cx = w / 2, baseY = 62;
            g.FillRectangle(new SolidBrush(Color.FromArgb(52, 98, 48)), cx - 3, baseY - 36, 6, 36);
            using (SolidBrush fb = new SolidBrush(p.FlowerColor))
            {
                g.FillEllipse(fb, cx - 14, baseY - 52, 28, 22);
                g.DrawEllipse(Pens.Black, cx - 14, baseY - 52, 28, 22);
            }
            Color potCol = p.PotType == "porcelain" ? Color.SlateGray : (p.PotType == "stone" ? Color.FromArgb(55, 58, 64) : Color.Sienna);
            g.FillRectangle(new SolidBrush(potCol), cx - 16, baseY, 32, 24);
            g.DrawRectangle(Pens.Black, cx - 16, baseY, 32, 24);
        }

        // ================= VẼ CỬA SỔ KHÁCH HÀNG & QUAN SÁT KHÁCH / THƯƠNG NHÂN =================

        private void PicCustomerWindow_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int w = picCustomerWindow.Width, h = picCustomerWindow.Height;

            g.Clear(Color.FromArgb(26, 32, 46));
            g.FillRectangle(new SolidBrush(Color.FromArgb(45, 54, 72)), 0, 170, w, 120);
            Pen woodMullion = new Pen(Color.FromArgb(38, 24, 18), 6);
            for (int x = w / 4; x < w; x += w / 4) g.DrawLine(woodMullion, x, 0, x, 290);
            for (int y = 95; y < 290; y += 95) g.DrawLine(woodMullion, 0, y, w, y);

            g.FillRectangle(new SolidBrush(Color.FromArgb(42, 26, 18)), 0, 290, w, 80);
            g.DrawLine(new Pen(Color.FromArgb(75, 48, 32), 3), 0, 290, w, 290);

            if (currentPhase == DayPhase.PrepTime)
            {
                g.DrawString("Cửa tiệm chưa mở đón khách...", new Font("Consolas", 10.5f, FontStyle.Italic), Brushes.LightSteelBlue, 155, 145);
                return;
            }

            if (currentPhase == DayPhase.MerchantEvening)
            {
                int mx = 165;
                g.FillRectangle(new SolidBrush(Color.FromArgb(72, 48, 82)), mx - 50, 155, 100, 135);
                g.FillRectangle(new SolidBrush(Color.FromArgb(205, 175, 148)), mx - 25, 92, 50, 65);
                g.FillPolygon(new SolidBrush(Color.FromArgb(45, 32, 55)), new Point[] { new Point(mx - 42, 95), new Point(mx + 42, 95), new Point(mx, 48) });
                g.FillRectangle(Brushes.Gold, mx - 13, 120, 6, 6);
                g.FillRectangle(Brushes.Gold, mx + 7, 120, 6, 6);

                g.DrawString("[Bấm vào người để mở quầy]", new Font("Consolas", 8f), Brushes.Gold, mx - 76, 302);

                Rectangle mSpeech = new Rectangle(245, 32, 292, 150);
                g.FillRectangle(new SolidBrush(Color.FromArgb(245, 238, 222)), mSpeech);
                g.DrawRectangle(new Pen(Color.DarkGoldenrod, 3), mSpeech);
                g.DrawString($"Lão Thương Nhân:\n{merchantDialogue}", new Font("Segoe UI", 9f, FontStyle.Bold), Brushes.Black, new RectangleF(253, 38, 278, 138));
                return;
            }

            if (customerIndex >= DailyCustomers.Count) return;
            var cust = DailyCustomers[customerIndex];

            int cx = 185;
            g.FillRectangle(new SolidBrush(cust.CoatColor), cx - 45, 165, 90, 125);
            g.FillRectangle(new SolidBrush(Color.FromArgb(212, 182, 156)), cx - 26, 95, 52, 68);
            g.FillRectangle(new SolidBrush(Color.FromArgb(65, 68, 78)), cx - 32, 85, 64, 24);
            g.FillRectangle(Brushes.Black, cx - 14, 122, 6, 6);
            g.FillRectangle(Brushes.Black, cx + 8, 122, 6, 6);

            g.DrawString("[Bấm vào khách để quan sát]", new Font("Consolas", 8f), Brushes.LightSteelBlue, cx - 78, 302);

            bool showCorruptedSpeech = cust.IsDialogueCorrupted && !cust.IsDialogueRestored;
            string displaySpeech = showCorruptedSpeech ? cust.CorruptedDialogue : cust.FullDialogue;

            Rectangle speechRect = new Rectangle(265, 36, 272, 130);
            g.FillRectangle(new SolidBrush(Color.FromArgb(245, 240, 230)), speechRect);
            g.DrawRectangle(new Pen(Color.Black, 3), speechRect);
            g.FillPolygon(new SolidBrush(Color.FromArgb(245, 240, 230)), new Point[] { new Point(265, 95), new Point(242, 112), new Point(265, 115) });
            g.DrawString($"{cust.Name}:\n{displaySpeech}", new Font("Segoe UI", 9f, FontStyle.Bold), Brushes.Black, new RectangleF(273, 42, 258, 118));

            if (currentPhase == DayPhase.Testing5Sec)
            {
                if (testDelayCounter > 0)
                {
                    using (SolidBrush fadeBrush = new SolidBrush(Color.FromArgb(165, 220, 225, 235)))
                        g.FillRectangle(fadeBrush, 0, 0, w, h);
                    g.DrawString($"Khách đang thử hoa... ({testDelayCounter}s)", new Font("Consolas", 13f, FontStyle.Bold), Brushes.Black, 145, 250);
                }
                else if (!pendingAnswerCorrect)
                {
                    g.FillRectangle(new SolidBrush(Color.FromArgb(240, 8, 8, 10)), 0, 0, w, h);
                    g.DrawString("NGHI THỨC PHẢN TÁC DỤNG!", new Font("Consolas", 14f, FontStyle.Bold), Brushes.Crimson, 145, 165);
                }
            }
        }

        private void PicCustomerWindow_MouseMove(object sender, MouseEventArgs e)
        {
            if (currentPhase == DayPhase.MerchantEvening && merchantFigureRect.Contains(e.Location))
                picCustomerWindow.Cursor = Cursors.Hand;
            else if (currentPhase == DayPhase.CustomerWaiting && customerFigureRect.Contains(e.Location))
                picCustomerWindow.Cursor = Cursors.Hand;
            else
                picCustomerWindow.Cursor = Cursors.Default;
        }

        private void PicCustomerWindow_MouseClick(object sender, MouseEventArgs e)
        {
            // Bấm vào Lão Thương Nhân cuối ngày -> Mở Quầy Cửa Hàng
            if (currentPhase == DayPhase.MerchantEvening && merchantFigureRect.Contains(e.Location))
            {
                OpenMerchantShopWindow();
                return;
            }

            // Bấm vào Khách hàng -> Quan sát trạng thái & đồ vật mang theo
            if (currentPhase == DayPhase.CustomerWaiting && customerIndex < DailyCustomers.Count && customerFigureRect.Contains(e.Location))
            {
                var cust = DailyCustomers[customerIndex];
                MessageBox.Show(
                    $"Đối tượng: {cust.Name}\n\n" +
                    $"Trạng thái quan sát được:\n{cust.InspectStatus}\n\n" +
                    $"Đồ vật mang theo bên mình:\n{cust.CarriedItem}",
                    "Quan Sát Khách Hàng");
            }
        }

        // ================= VẼ DƯỢC ĐIỂN & XẤP THƯ BÊN TRÁI CUỐN SÁCH =================

        private void PicBookCanvas_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int w = picBookCanvas.Width, h = picBookCanvas.Height;
            g.Clear(Color.FromArgb(34, 24, 18)); // Mặt bàn gỗ tối dưới sách
            tocHitboxes.Clear();
            deskLetterHitboxes.Clear();

            if (!isBookOpen)
            {
                // Khi sách đóng: Hiển thị các lá thư đã nhận xếp gọn ở bàn phía bên trái cuốn sách
                g.DrawString("THƯ ĐÃ NHẬN TRÊN BÀN:", new Font("Consolas", 9f, FontStyle.Bold), Brushes.Wheat, 18, 16);
                if (DeskLetters.Count == 0)
                {
                    g.DrawString("(Chưa có lá thư nào trên bàn)", new Font("Segoe UI", 8.5f, FontStyle.Italic), Brushes.Tan, 18, 42);
                }
                else
                {
                    for (int i = 0; i < DeskLetters.Count; i++)
                    {
                        var let = DeskLetters[i];
                        Rectangle letRect = new Rectangle(18, 42 + i * 56, 285, 46);
                        deskLetterHitboxes.Add((letRect, let));

                        g.FillRectangle(new SolidBrush(Color.FromArgb(228, 214, 182)), letRect);
                        g.DrawRectangle(new Pen(Color.SaddleBrown, 2), letRect);
                        g.DrawString(let.ShortLabel, new Font("Consolas", 9.5f, FontStyle.Bold), Brushes.DarkRed, letRect.X + 10, letRect.Y + 6);
                        g.DrawString("[Bấm để đọc lại]", new Font("Segoe UI", 8f, FontStyle.Italic), new SolidBrush(Color.FromArgb(60, 40, 25)), letRect.X + 10, letRect.Y + 25);
                    }
                }

                // Cuốn Dược Điển đóng nằm ở nửa bên phải
                Rectangle closedCover = new Rectangle(w / 2, 12, w / 2 - 20, h - 24);
                g.FillRectangle(new SolidBrush(Color.FromArgb(38, 22, 16)), closedCover.X - 14, closedCover.Y, 14, closedCover.Height);
                g.FillRectangle(new SolidBrush(Color.FromArgb(62, 36, 26)), closedCover);
                g.DrawRectangle(new Pen(Color.FromArgb(190, 150, 80), 4), closedCover);
                g.DrawRectangle(new Pen(Color.FromArgb(130, 95, 50), 2), closedCover.X + 10, closedCover.Y + 10, closedCover.Width - 20, closedCover.Height - 20);

                g.DrawString("DƯỢC ĐIỂN\nBỜ QUÊN LÃNG", new Font("Consolas", 14.5f, FontStyle.Bold), Brushes.Gold, closedCover.X + 42, 62);
                g.DrawString("[Bấm vào bìa sách để mở]", new Font("Segoe UI", 9.5f, FontStyle.Italic), Brushes.Wheat, closedCover.X + 58, 178);
                return;
            }

            // Khi sách mở: Hai trang sách xòe rộng phủ kín cả bên trái (che đi mấy lá thư)
            Rectangle leftPage = new Rectangle(12, 8, w / 2 - 14, h - 42);
            Rectangle rightPage = new Rectangle(w / 2 + 2, 8, w / 2 - 14, h - 42);

            g.FillRectangle(new SolidBrush(Color.FromArgb(232, 220, 194)), leftPage);
            g.FillRectangle(new SolidBrush(Color.FromArgb(226, 213, 186)), rightPage);
            g.DrawRectangle(new Pen(Color.FromArgb(85, 58, 38), 3), leftPage);
            g.DrawRectangle(new Pen(Color.FromArgb(85, 58, 38), 3), rightPage);

            if (bookSpread == 0)
            {
                g.DrawString("MỤC LỤC THẢO MỘC NGHI LỄ", new Font("Consolas", 10f, FontStyle.Bold), Brushes.SaddleBrown, leftPage.X + 14, 14);
                g.DrawLine(Pens.SaddleBrown, leftPage.X + 12, 34, leftPage.Right - 12, 34);

                for (int i = 0; i < AllEncyclopediaPlants.Count; i++)
                {
                    int targetSpread = (i / 2) + 1;
                    int pageNum = i + 1;
                    int colX = (i < 6) ? leftPage.X + 10 : leftPage.X + 166;
                    int rowY = 42 + (i % 6) * 30;
                    Rectangle r = new Rectangle(colX, rowY, 148, 25);
                    tocHitboxes.Add((r, targetSpread));

                    g.FillRectangle(new SolidBrush(Color.FromArgb(218, 204, 174)), r);
                    g.DrawRectangle(Pens.Tan, r);
                    string mark = AllEncyclopediaPlants[i].IsTextCorrupted ? " [!]" : "";
                    g.DrawString($"{i + 1}.{AllEncyclopediaPlants[i].Name.Replace("Hoa ", "")}{mark}", new Font("Segoe UI", 8f, FontStyle.Bold), AllEncyclopediaPlants[i].IsTextCorrupted ? Brushes.DarkRed : Brushes.Black, colX + 4, rowY + 4);
                    g.DrawString($"Tr.{pageNum}", new Font("Consolas", 7.5f), Brushes.SaddleBrown, r.Right - 32, rowY + 5);
                }

                int rx = rightPage.X + 14;
                g.DrawString("PHỤ LỤC GHI CHÚ TAY", new Font("Consolas", 10f, FontStyle.Bold), Brushes.SaddleBrown, rx, 14);
                g.DrawLine(Pens.SaddleBrown, rx, 34, rightPage.Right - 12, 34);

                Rectangle noteTocBox = new Rectangle(rx, 52, rightPage.Width - 28, 68);
                tocHitboxes.Add((noteTocBox, 7));
                g.FillRectangle(new SolidBrush(Color.FromArgb(212, 195, 160)), noteTocBox);
                g.DrawRectangle(new Pen(Color.DarkSlateBlue, 2), noteTocBox);
                g.DrawString("Lề Sổ Bút Lông Ngỗng (Tr.13–14)", new Font("Consolas", 9.5f, FontStyle.Bold), Brushes.DarkBlue, rx + 8, 62);
                g.DrawString($"Đã chép {PermanentQuillNotes.Count} dòng bất tử.", new Font("Segoe UI", 8.5f), Brushes.Black, rx + 8, 86);
                return;
            }

            if (bookSpread >= 1 && bookSpread <= 6)
            {
                int leftPlantIdx = (bookSpread - 1) * 2;
                int rightPlantIdx = leftPlantIdx + 1;

                DrawFullSinglePlantPage(g, AllEncyclopediaPlants[leftPlantIdx], leftPage, leftPlantIdx + 1);
                DrawFullSinglePlantPage(g, AllEncyclopediaPlants[rightPlantIdx], rightPage, rightPlantIdx + 1);
                return;
            }

            if (bookSpread == 7)
            {
                g.DrawString("LỀ SỔ GHI CHÚ BÚT LÔNG NGỖNG", new Font("Consolas", 9.5f, FontStyle.Bold), Brushes.DarkBlue, leftPage.X + 12, 14);
                g.DrawLine(Pens.DarkBlue, leftPage.X + 12, 34, leftPage.Right - 12, 34);

                string leftNotes = PermanentQuillNotes.Count == 0
                    ? "(Trang trống — dùng Bút Lông Ngỗng để chép ghi chú bất tử)"
                    : string.Join("\n\n", PermanentQuillNotes.Take(4));
                g.DrawString(leftNotes, new Font("Segoe UI", 8.8f, FontStyle.Bold), Brushes.DarkBlue, new RectangleF(leftPage.X + 12, 42, leftPage.Width - 24, leftPage.Height - 65));
                g.DrawString("Trang 13", new Font("Consolas", 8f), Brushes.SaddleBrown, leftPage.Right - 65, leftPage.Bottom - 18);

                int rx = rightPage.X + 12;
                g.DrawString("LỀ GHI CHÚ TIẾP THEO", new Font("Consolas", 9.5f, FontStyle.Bold), Brushes.DarkBlue, rx, 14);
                g.DrawLine(Pens.DarkBlue, rx, 34, rightPage.Right - 12, 34);

                if (PermanentQuillNotes.Count > 4)
                {
                    string rightNotes = string.Join("\n\n", PermanentQuillNotes.Skip(4));
                    g.DrawString(rightNotes, new Font("Segoe UI", 8.8f, FontStyle.Bold), Brushes.DarkBlue, new RectangleF(rx, 42, rightPage.Width - 24, rightPage.Height - 65));
                }
                g.DrawString("Trang 14", new Font("Consolas", 8f), Brushes.SaddleBrown, rightPage.Right - 65, rightPage.Bottom - 18);
            }
        }

        private void DrawFullSinglePlantPage(Graphics g, PlantDef p, Rectangle pageRect, int pageNumber)
        {
            int x = pageRect.X + 12;
            int w = pageRect.Width - 24;

            g.DrawString($"{pageNumber:D2}. {p.Name.ToUpper()}", new Font("Consolas", 10.5f, FontStyle.Bold), Brushes.DarkRed, x, 14);
            g.DrawLine(new Pen(Color.SaddleBrown, 1.5f), x, 34, pageRect.Right - 12, 34);

            if (p.IsTextCorrupted)
            {
                g.DrawString("CÔNG DỤNG:\n████████████████████████", new Font("Segoe UI", 8.8f, FontStyle.Bold), Brushes.Black, new RectangleF(x, 42, w, 45));
                g.FillRectangle(Brushes.Black, x, 95, w, 105);
                g.DrawString("VẾT MỰC ĐEN ĂN MÒN CHỮ!", new Font("Consolas", 8.5f, FontStyle.Bold), Brushes.White, new RectangleF(x + 10, 125, w - 20, 40));
            }
            else if (debuffLangVisual)
            {
                g.DrawString("C~ng d#ng: ??? ??? (Mặt chữ đang nhòe đi do Thuế Ngôn Ngữ...)", new Font("Segoe UI", 8.5f, FontStyle.Italic), Brushes.DimGray, new RectangleF(x, 45, w, 140));
            }
            else
            {
                g.DrawString($"Công dụng: {p.Purpose}", new Font("Segoe UI", 8.6f, FontStyle.Bold), Brushes.Black, new RectangleF(x, 40, w, 40));
                g.DrawLine(Pens.Tan, x, 82, pageRect.Right - 12, 82);

                string details =
                    $"[Xem] {p.LookDesc}\n\n" +
                    $"[Ngửi] {p.SmellDesc}\n\n" +
                    $"[Nghe] {p.SoundDesc}\n\n" +
                    $"[Chạm] {p.TouchDesc}";
                g.DrawString(details, new Font("Segoe UI", 8.1f), new SolidBrush(Color.FromArgb(35, 25, 20)), new RectangleF(x, 88, w, 128));
            }

            g.DrawString($"Trang {pageNumber}/14", new Font("Consolas", 8f), Brushes.SaddleBrown, pageRect.Right - 72, pageRect.Bottom - 18);
        }

        private void PicBookCanvas_MouseClick(object sender, MouseEventArgs e)
        {
            if (!isBookOpen)
            {
                // Bấm vào các lá thư xếp bên trái khi sách đóng -> Đọc lại thư
                foreach (var hit in deskLetterHitboxes)
                {
                    if (hit.Rect.Contains(e.Location))
                    {
                        MessageBox.Show(hit.Letter.Content, hit.Letter.Title);
                        return;
                    }
                }

                // Bấm vào bìa sách bên phải -> Mở sách (che phủ xấp thư bên trái)
                if (e.X >= picBookCanvas.Width / 2)
                {
                    isBookOpen = true;
                    bookSpread = 0;
                    UpdateBookButtons();
                    picBookCanvas.Invalidate();
                }
                return;
            }

            if (bookSpread == 0)
            {
                foreach (var hit in tocHitboxes)
                {
                    if (hit.Rect.Contains(e.Location))
                    {
                        bookSpread = hit.TargetSpread;
                        picBookCanvas.Invalidate();
                        break;
                    }
                }
            }
        }

        private void UpdateBookButtons()
        {
            btnBookPrev.Visible = isBookOpen;
            btnBookToc.Visible = isBookOpen;
            btnBookNext.Visible = isBookOpen;
            btnBookClose.Visible = isBookOpen;
        }

        // ================= VẼ KHUNG NGƯỜI CHƠI (Ăn mòn biến mất dần hình ảnh nhân vật chính) =================

        private void PicPlayerCard_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.FromArgb(26, 22, 28));

            g.DrawString("NGƯỜI CHƠI", new Font("Consolas", 10.5f, FontStyle.Bold), Brushes.Wheat, 86, 10);

            Rectangle portraitRect = new Rectangle(24, 38, 206, 223);
            Color bgMirror = Color.FromArgb(185, 180, 172);
            g.FillRectangle(new SolidBrush(bgMirror), portraitRect);

            // Vẽ hình ảnh nhân vật chính bị ăn mòn / xóa nhòa dần thành khoảng trống nền khi sai nghi lễ
            if (dailyMistakes < 3)
            {
                // Thân áo (bị ăn mòn khuyết mảng khi sai 1-2 lần)
                g.FillRectangle(new SolidBrush(Color.FromArgb(45, 40, 52)), 72, 165, 110, 96);
                if (dailyMistakes >= 1)
                {
                    // Khoảng trống nền ăn mòn vào vai áo
                    g.FillRectangle(new SolidBrush(bgMirror), 72, 165, 28, 45);
                    g.FillRectangle(new SolidBrush(bgMirror), 152, 195, 30, 66);
                }

                // Khuôn mặt
                g.FillRectangle(new SolidBrush(Color.FromArgb(228, 198, 172)), 92, 82, 70, 82);
                // Tóc
                g.FillRectangle(new SolidBrush(Color.FromArgb(30, 26, 28)), 88, 68, 78, 24);

                if (dailyMistakes == 0)
                {
                    // Nguyên vẹn: Đủ 2 mắt và miệng
                    g.FillRectangle(Brushes.Black, 106, 116, 8, 8);
                    g.FillRectangle(Brushes.Black, 140, 116, 8, 8);
                    g.FillRectangle(Brushes.Black, 118, 144, 18, 3);
                }
                else if (dailyMistakes == 1)
                {
                    // Sai 1 lần: Miệng và phần cằm dưới bị ăn mòn biến mất thành nền gương
                    g.FillRectangle(Brushes.Black, 106, 116, 8, 8);
                    g.FillRectangle(Brushes.Black, 140, 116, 8, 8);
                    g.FillRectangle(new SolidBrush(bgMirror), 92, 136, 70, 28);
                    g.FillRectangle(new SolidBrush(bgMirror), 135, 68, 32, 18);
                }
                else if (dailyMistakes == 2)
                {
                    // Sai 2 lần: Nửa khuôn mặt, mắt phải và tóc bị xóa rỗng hoàn toàn, chỉ còn lại một con mắt mờ
                    g.FillRectangle(new SolidBrush(bgMirror), 124, 68, 44, 96);
                    g.FillRectangle(new SolidBrush(bgMirror), 92, 134, 36, 30);
                    g.FillRectangle(new SolidBrush(Color.FromArgb(90, 85, 85)), 106, 116, 7, 7);
                }
            }
            else
            {
                // Sai 3 lần: Hình ảnh nhân vật chính biến mất hoàn toàn khỏi khung gương
                g.DrawString("...", new Font("Consolas", 14f, FontStyle.Italic), Brushes.DimGray, 112, 138);
            }

            g.DrawRectangle(new Pen(Color.FromArgb(120, 100, 80), 2), portraitRect);

            // Cột 4 ô vuông bên phải thể hiện các giác quan bị Thuế Nhận Thức tước đoạt
            List<string> activeDebuffs = new List<string>();
            if (debuffColorBlind) activeDebuffs.Add("MẮT");
            if (debuffNoSmell) activeDebuffs.Add("MŨI");
            if (debuffNoSound) activeDebuffs.Add("TAI");
            if (debuffNoTouch) activeDebuffs.Add("TAY");
            if (debuffLangVisual && activeDebuffs.Count < 4) activeDebuffs.Add("CHỮ");

            for (int i = 0; i < 4; i++)
            {
                Rectangle slotR = new Rectangle(248, 40 + i * 56, 46, 46);
                bool hasDebuff = (i < activeDebuffs.Count);
                g.FillRectangle(new SolidBrush(hasDebuff ? Color.FromArgb(200, 35, 45) : Color.FromArgb(38, 34, 42)), slotR);
                g.DrawRectangle(new Pen(hasDebuff ? Color.White : Color.DimGray, 2), slotR);

                if (hasDebuff)
                    g.DrawString(activeDebuffs[i], new Font("Consolas", 9f, FontStyle.Bold), Brushes.White, slotR.X + 8, slotR.Y + 15);
            }
        }

        private void PicPlayerCard_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.X >= 24 && e.X <= 230)
            {
                string selfStatus = dailyMistakes == 0 ? "Nhân dạng rõ nét trong gương."
                    : (dailyMistakes == 1 ? "Đường nét khuôn mặt bắt đầu bị ăn mòn biến mất..."
                    : "Hơn nửa khuôn mặt đã bị xóa rỗng — sắp đánh mất chính mình!");
                mainToolTip.SetToolTip(picPlayerCard, selfStatus);
            }
            else if (e.X >= 248 && e.X <= 294)
            {
                List<string> info = new List<string>();
                if (debuffColorBlind) info.Add("Mù Màu: Thị giác chỉ thấy màu xám.");
                if (debuffNoSmell) info.Add("Mất Khứu Giác: Nút [Ngửi] bị khóa.");
                if (debuffNoSound) info.Add("Ù Tai: Nút [Nghe] bị khóa.");
                if (debuffNoTouch) info.Add("Tê Tay: Nút [Chạm] bị khóa.");
                if (debuffLangVisual) info.Add("Mù Chữ Ngôn Ngữ: Mặt chữ trong Dược Điển bị nhòe.");
                mainToolTip.SetToolTip(picPlayerCard, info.Count > 0 ? string.Join("\n", info) : "Các giác quan đang nguyên vẹn");
            }
        }
    }
}