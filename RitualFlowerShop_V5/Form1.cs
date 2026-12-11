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
    public partial class Form1 : Form
    {
        private List<PlantDef> AllEncyclopediaPlants;
        private List<PottedInstance> DailyShelfPlants = new List<PottedInstance>();
        private List<CustomerDef> DailyCustomers = new List<CustomerDef>();
        private List<SubItemDef> SubItems;
        private List<string> PermanentQuillNotes = new List<string>();
        private List<SavedLetter> DeskLetters = new List<SavedLetter>();

        private Timer uiMainTimer;

        private DayPhase currentPhase = DayPhase.PrepTime;
        private bool isSessionActive = false;

        private string lastDebugSnapshot = "";
        private bool isUserScrollingDebug = false;

        private const int MAX_DEMO_DAYS = 3;
        private int activeSaveSlot = 1;
        private int currentDay = 1;
        private int customerIndex = 0;
        private int totalCustomersServed = 0;
        private int maxPrepareTime = 180;
        private int maxWaitingTime = 150;
        private int timeLeft ;
        private int testDelayCounter = 0;
        private bool pendingAnswerCorrect = false;
        private PlantDef pendingChosenPlant = null;

        private int selectedSlot = -1;
        private bool isShelfOpen = false;
        private bool isBookOpen = false;
        private int bookSpread = 0;
        private string currentInspectNote = "";

        private int dailyMistakes = 0;
        private const int MAX_DAILY_MISTAKES = 3;
        private int coins = 15;

        private int eyeDebuffLevel = 0;
        private bool debuffNoSmell = false;
        private bool debuffNoSound = false;
        private bool debuffNoTouch = false;
        private bool debuffLangVisual = false;
        private bool dimColorPenalty = false;

        private List<string> smellSoundDebuffOrder = new List<string>();

        private bool tempPrismBoost = false;
        private bool tempSmellBoost = false;
        private bool tempSoundBoost = false;
        private bool tempOilBoost = false;

        private Random rng = new Random();

        private long totalPaintCalls = 0;
        private long lastPaintCountSnapshot = 0;
        private double currentPaintsPerSec = 0;
        private double lastFrameMs = 0;
        private DateTime lastPerfSampleTime = DateTime.UtcNow;
        private Stopwatch paintStopwatch = new Stopwatch();
        private Process currentProc = Process.GetCurrentProcess();

        
        public Form1()
        {
            InitializeComponent();
            IntializeStats();
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();

            AllEncyclopediaPlants = GameDatabase.GetAllPlants();
            SubItems = GameDatabase.GetDefaultSubItems();

            PopulateAdminAndDebugControls();
            PopulateSettingsControls();
            ShowStartScreen();
        }

        private void IntializeStats()
        {
            this.uiMainTimer = new Timer(this.components) { Interval = 1000 };
            this.uiMainTimer.Tick += UiMainTimer_Tick;
            customerTimer.Enabled = true;
            customerTimer.SetTime(maxWaitingTime);
            customerTimer.SetDelta(this.uiMainTimer.Interval);
        }

        private void SetupHighQualityGraphics(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        }

        private void BeginPerfMeasure() => paintStopwatch.Restart();

        private void EndPerfMeasure()
        {
            paintStopwatch.Stop();
            lastFrameMs = paintStopwatch.Elapsed.TotalMilliseconds;
            totalPaintCalls++;
            DateTime now = DateTime.UtcNow;
            double sec = (now - lastPerfSampleTime).TotalSeconds;
            if (sec >= 1.0)
            {
                currentPaintsPerSec = (totalPaintCalls - lastPaintCountSnapshot) / sec;
                lastPaintCountSnapshot = totalPaintCalls;
                lastPerfSampleTime = now;
            }
        }

        private void AutoSaveGame(string reasonBanner = null)
        {
            try
            {
                DayPhase phaseToSave = (currentPhase == DayPhase.Testing5Sec) ? DayPhase.CustomerWaiting : currentPhase;

                var shelfSerialized = DailyShelfPlants.Select(sp =>
                {
                    string cleanNote = (sp.PlayerNote ?? "").Replace("\r", " ").Replace("\n", " ").Replace("|", "/").Replace(";", ",");
                    return $"{sp.Def.Id}|{cleanNote}";
                });

                var custSerialized = DailyCustomers.Select(cu =>
                {
                    string cleanName = cu.Name.Replace("|", " ").Replace(";", " ");
                    return $"{cleanName}|{cu.RequiredPlantId}|{cu.CoatColor.ToArgb()}|{cu.IsDialogueCorrupted}|{cu.IsDialogueRestored}";
                });

                var notesSerialized = PermanentQuillNotes.Select(n => n.Replace("\r", " ").Replace("\n", " ").Replace("||", "/"));
                var lettersSerialized = DeskLetters.Select(l =>
                    $"{l.ShortLabel.Replace("|", "/").Replace("||", "/")}|{l.Title.Replace("|", "/").Replace("||", "/")}|{l.Content.Replace("\r", "").Replace("\n", "\\n").Replace("|", "/").Replace("||", "/")}");

                List<string> lines = new List<string>
                {
                    $"Version=5.0",
                    $"Day={currentDay}",
                    $"Phase={phaseToSave}",
                    $"CustomerIndex={customerIndex}",
                    $"TotalServed={totalCustomersServed}",
                    $"TimeLeft={Math.Max(30, timeLeft)}",
                    $"Coins={coins}",
                    $"DailyMistakes={dailyMistakes}",
                    $"EyeDebuffLevel={eyeDebuffLevel}",
                    $"DebuffNoSmell={debuffNoSmell}",
                    $"DebuffNoSound={debuffNoSound}",
                    $"DebuffNoTouch={debuffNoTouch}",
                    $"DebuffLangVisual={debuffLangVisual}",
                    $"DimColorPenalty={dimColorPenalty}",
                    $"SmellSoundOrder={string.Join(",", smellSoundDebuffOrder)}",
                    $"Day3Gift={day3GiftOpened}",
                    $"DoorLetterVisible={btnDoorLetter != null && btnDoorLetter.Visible}",
                    $"CorruptedPlants={string.Join(",", AllEncyclopediaPlants.Where(p => p.IsTextCorrupted).Select(p => p.Id))}",
                    $"Shelf={string.Join(";", shelfSerialized)}",
                    $"Customers={string.Join(";", custSerialized)}",
                    $"QuillNotes={string.Join("||", notesSerialized)}",
                    $"Letters={string.Join("||", lettersSerialized)}"
                };

                foreach (var it in SubItems)
                    lines.Add($"Item_{it.Id}={it.IsOwned}|{it.StockCount}|{it.DailyChargesLeft}|{it.CurrentCooldown}");

                File.WriteAllLines(SaveManager.GetSaveFilePath(activeSaveSlot), lines);

                if (lblAutoSaveBanner != null)
                {
                    lblAutoSaveBanner.Text = reasonBanner ?? $"[Auto-Saved V5: Slot #{activeSaveSlot} - Ngày {currentDay}]";
                    lblAutoSaveBanner.Visible = true;
                }
            }
            catch { }
        }

        private void StartFreshSaveInSlot(int slot)
        {
            activeSaveSlot = slot;
            coins = 15;
            totalCustomersServed = 0;
            day3GiftOpened = false;
            AllEncyclopediaPlants = GameDatabase.GetAllPlants();
            SubItems = GameDatabase.GetDefaultSubItems();
            PermanentQuillNotes.Clear();
            DeskLetters.Clear();

            pnlStartScreen.Visible = false;
            StartNewDay(1);
            if (isSessionActive)
                AutoSaveGame($"[Auto-Saved V5: Slot #{activeSaveSlot} - Ngày 1]");
        }

        private void LoadGameFromSlot(int slot)
        {
            string path = SaveManager.GetSaveFilePath(slot);
            if (!File.Exists(path))
            {
                StartFreshSaveInSlot(slot);
                return;
            }

            try
            {
                activeSaveSlot = slot;
                AllEncyclopediaPlants = GameDatabase.GetAllPlants();
                SubItems = GameDatabase.GetDefaultSubItems();
                PermanentQuillNotes.Clear();
                DeskLetters.Clear();
                DailyShelfPlants.Clear();
                DailyCustomers.Clear();
                smellSoundDebuffOrder.Clear();

                var dict = SaveManager.ParseSaveDictionary(path);

                int loadedDay = dict.ContainsKey("Day") ? int.Parse(dict["Day"]) : 1;
                currentDay = Math.Max(1, Math.Min(MAX_DEMO_DAYS, loadedDay));

                string phaseStr = dict.ContainsKey("Phase") ? dict["Phase"] : "PrepTime";
                if (!Enum.TryParse(phaseStr, out currentPhase))
                    currentPhase = DayPhase.PrepTime;

                customerIndex = dict.ContainsKey("CustomerIndex") ? int.Parse(dict["CustomerIndex"]) : 0;
                totalCustomersServed = dict.ContainsKey("TotalServed") ? int.Parse(dict["TotalServed"]) : 0;
                timeLeft = dict.ContainsKey("TimeLeft") ? int.Parse(dict["TimeLeft"]) : maxWaitingTime;
                customerTimer.SetCurrentTime(timeLeft);
                coins = dict.ContainsKey("Coins") ? int.Parse(dict["Coins"]) : 15;
                dailyMistakes = dict.ContainsKey("DailyMistakes") ? int.Parse(dict["DailyMistakes"]) : 0;
                eyeDebuffLevel = dict.ContainsKey("EyeDebuffLevel") ? int.Parse(dict["EyeDebuffLevel"]) : 0;
                debuffNoSmell = dict.ContainsKey("DebuffNoSmell") && bool.Parse(dict["DebuffNoSmell"]);
                debuffNoSound = dict.ContainsKey("DebuffNoSound") && bool.Parse(dict["DebuffNoSound"]);
                debuffNoTouch = dict.ContainsKey("DebuffNoTouch") && bool.Parse(dict["DebuffNoTouch"]);
                debuffLangVisual = dict.ContainsKey("DebuffLangVisual") && bool.Parse(dict["DebuffLangVisual"]);
                dimColorPenalty = dict.ContainsKey("DimColorPenalty") && bool.Parse(dict["DimColorPenalty"]);
                day3GiftOpened = dict.ContainsKey("Day3Gift") && bool.Parse(dict["Day3Gift"]);

                if (dict.ContainsKey("SmellSoundOrder") && !string.IsNullOrEmpty(dict["SmellSoundOrder"]))
                    smellSoundDebuffOrder.AddRange(dict["SmellSoundOrder"].Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries));

                if (dict.ContainsKey("CorruptedPlants") && !string.IsNullOrEmpty(dict["CorruptedPlants"]))
                {
                    var ids = dict["CorruptedPlants"].Split(',');
                    foreach (var p in AllEncyclopediaPlants)
                        if (ids.Contains(p.Id)) p.IsTextCorrupted = true;
                }

                if (dict.ContainsKey("QuillNotes") && !string.IsNullOrEmpty(dict["QuillNotes"]))
                    PermanentQuillNotes.AddRange(dict["QuillNotes"].Split(new[] { "||" }, StringSplitOptions.RemoveEmptyEntries));

                if (dict.ContainsKey("Letters") && !string.IsNullOrEmpty(dict["Letters"]))
                {
                    foreach (var item in dict["Letters"].Split(new[] { "||" }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        var lp = item.Split('|');
                        if (lp.Length >= 3)
                        {
                            DeskLetters.Add(new SavedLetter
                            {
                                ShortLabel = lp[0],
                                Title = lp[1],
                                Content = lp[2].Replace("\\n", "\n")
                            });
                        }
                    }
                }

                foreach (var it in SubItems)
                {
                    string key = $"Item_{it.Id}";
                    if (dict.ContainsKey(key))
                    {
                        var parts = dict[key].Split('|');
                        if (parts.Length >= 3)
                        {
                            it.IsOwned = bool.Parse(parts[0]);
                            it.StockCount = int.Parse(parts[1]);
                            it.DailyChargesLeft = int.Parse(parts[2]);
                            if (parts.Length >= 4) it.CurrentCooldown = int.Parse(parts[3]);
                        }
                    }
                }

                if (dict.ContainsKey("Shelf") && !string.IsNullOrEmpty(dict["Shelf"]))
                {
                    var entries = dict["Shelf"].Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                    for (int i = 0; i < entries.Length; i++)
                    {
                        var sp = entries[i].Split('|');
                        var def = AllEncyclopediaPlants.FirstOrDefault(x => x.Id == sp[0]) ?? AllEncyclopediaPlants[i % AllEncyclopediaPlants.Count];
                        DailyShelfPlants.Add(new PottedInstance
                        {
                            SlotIndex = i,
                            Def = def,
                            PlayerNote = sp.Length > 1 ? sp[1] : ""
                        });
                    }
                }
                if (DailyShelfPlants.Count == 0)
                {
                    var fallbackPool = AllEncyclopediaPlants.OrderBy(x => rng.Next()).Take(8).ToList();
                    for (int i = 0; i < fallbackPool.Count; i++)
                        DailyShelfPlants.Add(new PottedInstance { SlotIndex = i, Def = fallbackPool[i] });
                }

                if (dict.ContainsKey("Customers") && !string.IsNullOrEmpty(dict["Customers"]))
                {
                    var cEntries = dict["Customers"].Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (var ce in cEntries)
                    {
                        var cp = ce.Split('|');
                        if (cp.Length >= 3)
                        {
                            var targetP = AllEncyclopediaPlants.FirstOrDefault(x => x.Id == cp[1]) ?? DailyShelfPlants[0].Def;
                            Color coat = Color.FromArgb(int.Parse(cp[2]));
                            var custObj = GameDatabase.CreateCustomer(cp[0], targetP, coat);
                            if (cp.Length >= 4) custObj.IsDialogueCorrupted = bool.Parse(cp[3]);
                            if (cp.Length >= 5) custObj.IsDialogueRestored = bool.Parse(cp[4]);
                            DailyCustomers.Add(custObj);
                        }
                    }
                }
                if (DailyCustomers.Count == 0)
                    DailyCustomers.Add(GameDatabase.CreateCustomer("Bà Lão Bán Bánh", DailyShelfPlants[0].Def, Color.FromArgb(115, 105, 115)));

                isBookOpen = false;
                bookSpread = 0;
                isShelfOpen = false;
                pnlShelfOverlay.Visible = false;
                isMerchantShopOpen = false;
                pnlMerchantShopOverlay.Visible = false;
                ClearWorkbenchSelection("Đã khôi phục tiến độ. Mở tủ CÂY để chọn chậu.");

                bool showDoor = dict.ContainsKey("DoorLetterVisible") && bool.Parse(dict["DoorLetterVisible"]);
                btnDoorLetter.Visible = showDoor && currentPhase != DayPhase.MerchantEvening;
                if (btnDoorLetter.Visible)
                {
                    btnDoorLetter.Text = (currentDay == 3 && !day3GiftOpened) ? "Hộp quà & Thư đính kèm" : "Thư dán ở cửa";
                    btnDoorLetter.BackColor = (currentDay == 3 && !day3GiftOpened) ? Color.FromArgb(215, 165, 95) : Color.FromArgb(235, 215, 165);
                }

                RefreshItemButtons();
                RefreshShelfSlotTexts();
                UpdateBookButtons();
                pnlStartScreen.Visible = false;
                isSessionActive = true;

                if (currentPhase == DayPhase.MerchantEvening)
                {
                    EnterMerchantEvening(saveOnEnter: false);
                }
                else
                {
                    btnSleepAction.Visible = false;
                    btnSkipPrep.Visible = (currentPhase == DayPhase.PrepTime);
                    btnPackageAction.Enabled = (currentPhase == DayPhase.CustomerWaiting);
                    btnPackageAction.Text = (currentPhase == DayPhase.CustomerWaiting) ? "ĐÓNG\nGÓI" : "CHỜ\nKHÁCH";

                    UpdateWorkbenchControlsVisibility();
                    InvalidateAllGameplayCanvases();
                    UpdateLiveDebugInfo(force: true);

                    uiMainTimer.Stop();
                    uiMainTimer.Start();
                }

                lblAutoSaveBanner.Text = $"[Đã tải V5 Slot #{activeSaveSlot} — Ngày {currentDay}/{MAX_DEMO_DAYS}]";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi đọc file lưu trữ: {ex.Message}\nSẽ khởi tạo lại ô lưu này.", "Thông Báo Save");
                StartFreshSaveInSlot(slot);
            }
        }

        private void StartNewDay(int day)
        {
            if (day > MAX_DEMO_DAYS)
            {
                isSessionActive = false;
                uiMainTimer.Stop();
                currentDay = MAX_DEMO_DAYS;
                AutoSaveGame($"[Hoàn thành V5 - Slot #{activeSaveSlot}]");

                MessageBox.Show(
                    "Sương đêm tan dần nhường chỗ cho ánh sáng nhợt nhạt của bình minh ngày thứ tư. Tiếng chuông cửa khẽ rung lên — người chủ tiệm cũ đã trở về, ánh mắt dừng lại thật lâu trên gương mặt vẹn nguyên và tỉnh táo của bạn.\n\n" +
                    "\"Ba đêm sương biên giới không lấy đi được ký ức hay nhân dạng của cậu. Cậu đã vượt qua kỳ thử việc rồi. Từ đêm mai, những ngăn tủ khóa kín phía sau tiệm và cuốn Dược Điển thật sự sẽ mở ra...\"\n\n" +
                    $"=== TỔNG KẾT PHIÊN BẢN V5 (3 ĐÊM THỬ VIỆC) ===\n" +
                    $"• Ô Lưu Trữ: V5 Slot #{activeSaveSlot}\n" +
                    $"• Số Xu tích lũy: {coins} Xu\n" +
                    $"• Số vị khách phục vụ thành công: {totalCustomersServed} khách\n" +
                    $"• Ghi chú vĩnh viễn đã chép: {PermanentQuillNotes.Count} dòng\n\n" +
                    "Nhấn OK để quay về Màn Hình Chính.",
                    "Hoàn Thành Bản Demo V5 — Vượt Qua 3 Đêm Thử Việc");

                ShowStartScreen();
                return;
            }

            isSessionActive = true;
            currentDay = day;
            customerIndex = 0;
            isBookOpen = false;
            bookSpread = 0;
            isMerchantShopOpen = false;
            pnlMerchantShopOverlay.Visible = false;
            UpdateBookButtons();

            dailyMistakes = 0;
            eyeDebuffLevel = 0;
            debuffNoSmell = debuffNoSound = debuffNoTouch = debuffLangVisual = dimColorPenalty = false;
            smellSoundDebuffOrder.Clear();

            foreach (var item in SubItems)
            {
                if (item.DailyChargesMax > 0)
                    item.DailyChargesLeft = item.DailyChargesMax;
                item.CurrentCooldown = 0;
            }
            RefreshItemButtons();

            btnDoorLetter.Visible = true;
            if (currentDay == 1 || currentDay == 2)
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

            var shelfPool = AllEncyclopediaPlants.OrderBy(x => rng.Next()).Take(8).ToList();
            DailyShelfPlants.Clear();
            for (int i = 0; i < shelfPool.Count; i++)
                DailyShelfPlants.Add(new PottedInstance { SlotIndex = i, Def = shelfPool[i] });

            int customerCount = rng.Next(5, 8);
            var customerProfiles = new List<(string Name, Color Coat)>
            {
                ("Bà Lão Bán Bánh", Color.FromArgb(115, 105, 115)),
                ("Anh Thợ Rèn", Color.FromArgb(105, 78, 65)),
                ("Người Phụ Nữ Áo Mưa", Color.FromArgb(65, 100, 82)),
                ("Người Gác Đèn Biển", Color.FromArgb(68, 82, 105)),
                ("Cô Bé Đưa Thư", Color.FromArgb(125, 88, 72)),
                ("Ông Lão Chèo Đò", Color.FromArgb(78, 86, 75)),
                ("Kẻ Lữ Hành Che Mặt", Color.FromArgb(88, 70, 96)),
                ("Người Thợ Đồng Hồ", Color.FromArgb(96, 84, 66))
            }.OrderBy(x => rng.Next()).ToList();

            var targetPlantsForCustomers = shelfPool.OrderBy(x => rng.Next()).Take(customerCount).ToList();
            DailyCustomers = new List<CustomerDef>();
            for (int i = 0; i < customerCount; i++)
            {
                var prof = customerProfiles[i % customerProfiles.Count];
                DailyCustomers.Add(GameDatabase.CreateCustomer(prof.Name, targetPlantsForCustomers[i], prof.Coat));
            }

            ClearWorkbenchSelection("Bàn làm việc đang trống. Mở tủ CÂY bên trái để chọn chậu đặt lên khăn vải.");
            RefreshShelfSlotTexts();

            currentPhase = DayPhase.PrepTime;
            timeLeft = maxPrepareTime;
            btnSkipPrep.Visible = true;
            btnPackageAction.Enabled = false;
            btnPackageAction.Text = "CHỜ\nKHÁCH";

            UpdateWorkbenchControlsVisibility();
            InvalidateAllGameplayCanvases();
            AutoSaveGame($"[Auto-Saved V5: Đầu Ngày {currentDay}/{MAX_DEMO_DAYS}]");
            UpdateLiveDebugInfo(force: true);

            uiMainTimer.Stop();
            uiMainTimer.Start();
        }

        private void UiMainTimer_Tick(object sender, EventArgs e)
        {

            if (!isSessionActive || pnlStartScreen.Visible || pnlSettingsOverlay.Visible)
            {
                uiMainTimer.Stop();
                return;
            }
            
            if (currentPhase == DayPhase.PrepTime)
            {
                timeLeft--;
                pnlTopStatus.Invalidate();
                UpdateLiveDebugInfo();
                if (timeLeft <= 0) StartCustomerPhase();
            }
            else if (currentPhase == DayPhase.CustomerWaiting)
            {
                timeLeft--;
                picCustomerTimer.Invalidate();
                pnlTopStatus.Invalidate();
                
                UpdateLiveDebugInfo();
                if (timeLeft <= 0)
                {
                    uiMainTimer.Stop();
                    customerTimer.Enabled = false;
                    TriggerRitualBacklash("Hết giờ! Vị khách rời đi vì chờ quá lâu.");
                    if (!isSessionActive) return;

                    ClearWorkbenchSelection("Khách đã rời đi. Bàn làm việc trống — hãy chọn chậu mới cho khách tiếp theo.");
                    customerIndex++;
                    AutoSaveGame();
                    StartCustomerPhase();
                    if (isSessionActive && currentPhase != DayPhase.MerchantEvening)
                        uiMainTimer.Start();
                }
            }
            else if (currentPhase == DayPhase.Testing5Sec)
            {
                testDelayCounter--;
                customerTimer.Enabled = false;
                picCustomerWindow.Invalidate();
                pnlTopStatus.Invalidate();
                UpdateLiveDebugInfo();

                if (testDelayCounter <= 0)
                {
                    uiMainTimer.Stop();
                    string taxMsg = ApplyPerceptualTaxByDay();

                    if (pendingAnswerCorrect)
                    {
                        int reward = timeLeft >= 110 ? 20 : (timeLeft >= 60 ? 15 : 12);
                        string speedNote = timeLeft >= 110 ? " (Thưởng phục vụ thần tốc)" : (timeLeft >= 60 ? " (Thưởng phục vụ nhanh)" : "");
                        coins += reward;
                        totalCustomersServed++;

                        currentPhase = DayPhase.CustomerWaiting;
                        picCustomerWindow.Invalidate();
                        MessageBox.Show(
                            $"Nghi thức thành công! Khách hài lòng với {pendingChosenPlant.Name} (+{reward} Xu{speedNote}).\n\n" +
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

                    if (!isSessionActive) return;

                    ClearWorkbenchSelection("Đã gói và trao chậu hoa xong. Bàn làm việc trống — mở tủ CÂY để chọn chậu mới.");
                    customerIndex++;
                    AutoSaveGame();
                    StartCustomerPhase();
                    if (isSessionActive && currentPhase != DayPhase.MerchantEvening)
                    {
                        uiMainTimer.Start();          
                    }
                }
            }
        }
    }
}