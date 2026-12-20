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
        private List<string> Day1SatisfiedCustomers = new List<string>();

        private DayPhase currentPhase = DayPhase.PrepTime;
        private bool isSessionActive = false;

        private const int MAX_DEMO_DAYS = 3;
        private int activeSaveSlot = 1;
        private int currentDay = 1;
        private int customerIndex = 0;
        private int totalCustomersServed = 0;
        private int totalCustomersEncountered = 0;
        private int timeLeft = 180;
        private int testDelayCounter = 0;
        private bool pendingAnswerCorrect = false;
        private PlantDef pendingChosenPlant = null;

        private int selectedSlot = -1;
        private bool isShelfOpen = false;
        private bool isBookOpen = false;
        private int bookSpread = 0;
        private string currentInspectNote = "";
        private bool hasOpenedDailyLetter = false;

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
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();

            GameDatabase.EnsureSpritesLoaded();
            SoundManager.PreloadAll();

            AllEncyclopediaPlants = GameDatabase.GetAllPlants();
            SubItems = GameDatabase.GetDefaultSubItems();

            PopulateAdminAndDebugControls();
            PopulateSettingsControls();
            ShowStartScreen();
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

        private void InvalidateAllGameplayCanvases()
        {
            picWorkbench.Invalidate();
            picCustomerWindow.Invalidate();
            picPlayerCard.Invalidate();
            picBookCanvas.Invalidate();
            pnlTopStatus.Invalidate();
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
                    $"TotalEncountered={totalCustomersEncountered}",
                    $"Day1Satisfied={string.Join(";", Day1SatisfiedCustomers)}",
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
                    $"HasOpenedDailyLetter={hasOpenedDailyLetter}",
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
            totalCustomersEncountered = 0;
            day3GiftOpened = false;
            AllEncyclopediaPlants = GameDatabase.GetAllPlants();
            SubItems = GameDatabase.GetDefaultSubItems();
            PermanentQuillNotes.Clear();
            DeskLetters.Clear();
            Day1SatisfiedCustomers.Clear();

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
                Day1SatisfiedCustomers.Clear();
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
                totalCustomersEncountered = dict.ContainsKey("TotalEncountered") ? int.Parse(dict["TotalEncountered"]) : totalCustomersServed;
                if (dict.ContainsKey("Day1Satisfied") && !string.IsNullOrEmpty(dict["Day1Satisfied"]))
                    Day1SatisfiedCustomers.AddRange(dict["Day1Satisfied"].Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries));

                timeLeft = dict.ContainsKey("TimeLeft") ? int.Parse(dict["TimeLeft"]) : 150;
                coins = dict.ContainsKey("Coins") ? int.Parse(dict["Coins"]) : 15;
                dailyMistakes = dict.ContainsKey("DailyMistakes") ? int.Parse(dict["DailyMistakes"]) : 0;
                eyeDebuffLevel = dict.ContainsKey("EyeDebuffLevel") ? Math.Min(2, int.Parse(dict["EyeDebuffLevel"])) : 0;
                debuffNoSmell = dict.ContainsKey("DebuffNoSmell") && bool.Parse(dict["DebuffNoSmell"]);
                debuffNoSound = dict.ContainsKey("DebuffNoSound") && bool.Parse(dict["DebuffNoSound"]);
                debuffNoTouch = dict.ContainsKey("DebuffNoTouch") && bool.Parse(dict["DebuffNoTouch"]);
                debuffLangVisual = dict.ContainsKey("DebuffLangVisual") && bool.Parse(dict["DebuffLangVisual"]);
                dimColorPenalty = dict.ContainsKey("DimColorPenalty") && bool.Parse(dict["DimColorPenalty"]);
                day3GiftOpened = dict.ContainsKey("Day3Gift") && bool.Parse(dict["Day3Gift"]);
                hasOpenedDailyLetter = dict.ContainsKey("HasOpenedDailyLetter") ? bool.Parse(dict["HasOpenedDailyLetter"]) : true;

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

                btnDoorLetter.Visible = false;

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
                    btnSkipPrep.Enabled = hasOpenedDailyLetter;
                    btnSkipPrep.Text = !hasOpenedDailyLetter
                        ? "Hãy đọc thư trước"
                        : (customerIndex == 0 ? "Đón khách đầu tiên" : $"Đón khách #{customerIndex + 1}/{DailyCustomers.Count}");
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

                int erosionScore = eyeDebuffLevel + (debuffNoSmell ? 1 : 0) + (debuffNoSound ? 1 : 0) + (debuffNoTouch ? 1 : 0) + (debuffLangVisual ? 1 : 0);
                double successRate = totalCustomersEncountered > 0 ? (double)totalCustomersServed / totalCustomersEncountered : 1.0;

                string endingTitle;
                string endingStory;

                if (erosionScore >= 4)
                {
                    endingTitle = "KẾT CỤC 2: CÁI BÓNG SAU QUẦY GỖ (BAD ENDING)";
                    endingStory =
                        "Bình minh ngày thứ tư ló rạng, nhưng ánh sáng không còn chạm tới đôi mắt mờ đục của bạn. Giác quan bị màn sương biên giới bào mòn gần như trọn vẹn.\n\n" +
                        "Người chủ tiệm cũ đẩy cửa bước vào, ánh mắt lướt qua quầy gỗ mà không hề nhận ra bạn. Bạn đã hòa làm một với làn sương lạnh lẽo, lặng lẽ đứng sau khung cửa kính chờ đợi vị khách đầu tiên của đêm tiếp theo...";
                }
                else if (successRate >= 0.85 && erosionScore < 2)
                {
                    endingTitle = "KẾT CỤC 1: NGƯỜI KẾ TỤC TỈNH TÁO (GOOD ENDING)";
                    endingStory =
                        "Sương đêm tan dần nhường chỗ cho nắng sớm ngày thứ tư. Tiếng chuông cửa khẽ rung lên — người chủ tiệm cũ trở về, ánh mắt dừng lại thật lâu trên gương mặt vẹn nguyên và tỉnh táo của bạn.\n\n" +
                        "\"Ba đêm sương biên giới không lấy đi được ký ức hay nhân dạng của cậu. Cậu xứng đáng trở thành người kế tục thực sự.\"\n" +
                        "Ông đặt lên quầy chiếc chìa khóa đồng dẫn vào căn phòng bí mật phía sau tiệm...";
                }
                else
                {
                    endingTitle = "KẾT CỤC 3: NGƯỜI TRÔNG TIỆM SỐNG SÓT (NORMAL ENDING)";
                    endingStory =
                        "Ba đêm thử việc cuối cùng cũng khép lại khi tiếng gà gáy vang lên ngoài bìa rừng. Dù màn sương đã kịp lấy đi một vài mảnh ký ức và giác quan, bạn vẫn giữ được nhân dạng của chính mình cho tới lúc chủ tiệm quay về.\n\n" +
                        "\"Cậu đã làm tốt lắm, cậu trẻ. Nghỉ ngơi đi, đêm nay tiệm sẽ đóng cửa để xua tan sương độc...\"";
                }

                AutoSaveGame($"[Hoàn thành V5 - Slot #{activeSaveSlot}]");

                MessageBox.Show(
                    $"{endingStory}\n\n" +
                    $"=== TỔNG KẾT 3 ĐÊM THỬ VIỆC ===\n" +
                    $"• Ô Lưu Trữ: V5 Slot #{activeSaveSlot}\n" +
                    $"• Tỷ lệ phục vụ đúng: {totalCustomersServed}/{totalCustomersEncountered} khách ({successRate * 100:F0}%)\n" +
                    $"• Mức xói mòn giác quan cuối cùng: {erosionScore}/6 nấc\n" +
                    $"• Số Xu tích lũy: {coins} Xu | Ghi chú Bút Lông: {PermanentQuillNotes.Count} dòng",
                    endingTitle);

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

            PermanentQuillNotes.Clear();
            foreach (var pl in AllEncyclopediaPlants)
                pl.IsTextCorrupted = false;

            foreach (var item in SubItems)
            {
                if (item.DailyChargesMax > 0)
                    item.DailyChargesLeft = item.DailyChargesMax;
                item.CurrentCooldown = 0;
            }
            RefreshItemButtons();

            hasOpenedDailyLetter = (currentDay == 3 && day3GiftOpened);
            btnDoorLetter.Visible = false;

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

            if (currentDay == 3 && Day1SatisfiedCustomers.Count > 0)
            {
                var returningCust = DailyCustomers.FirstOrDefault(c => Day1SatisfiedCustomers.Contains(c.Name));
                if (returningCust != null)
                {
                    var mint = SubItems.FirstOrDefault(x => x.Id == "MintDrops");
                    if (mint != null)
                    {
                        mint.IsOwned = true;
                        mint.StockCount += 1;
                        RefreshItemButtons();
                    }
                    MessageBox.Show(
                        $"Trong màn sương Đêm 3, một bóng người quen thuộc bước tới quầy — chính là {returningCust.Name} mà bạn đã giúp đỡ ở Đêm 1!\n\n" +
                        "\"Cảm ơn cậu vì chậu hoa đêm hôm trước. Vùng biên giới đêm nay sương độc lắm, cầm lấy lọ Thuốc Nhỏ Bạc Hà này để giữ đôi mắt sáng nhé!\"\n\n" +
                        "[Nhận quà tri ân: +1 Thuốc Nhỏ Bạc Hà]",
                        "Khách Quen Quay Lại");
                }
            }

            ClearWorkbenchSelection("Bàn làm việc đang trống. Hãy mở cuộn thư trên bàn khách trước khi đón khách.");
            RefreshShelfSlotTexts();

            currentPhase = DayPhase.PrepTime;
            timeLeft = 180;
            btnSkipPrep.Visible = true;
            btnSkipPrep.Enabled = hasOpenedDailyLetter;
            btnSkipPrep.Text = hasOpenedDailyLetter ? "Đón khách đầu tiên" : "Hãy đọc thư trước";
            btnPackageAction.Enabled = false;
            btnPackageAction.Text = "CHỜ\nKHÁCH";

            UpdateWorkbenchControlsVisibility();
            InvalidateAllGameplayCanvases();
            AutoSaveGame($"[Auto-Saved V5: Đầu Ngày {currentDay}/{MAX_DEMO_DAYS}]");
            UpdateLiveDebugInfo(force: true);

            uiMainTimer.Stop();
            uiMainTimer.Start();
        }

        private void AdvanceAfterCustomerResolved()
        {
            ClearWorkbenchSelection("Đã gói và trao chậu hoa xong. Bàn làm việc trống.");
            customerIndex++;

            if (customerIndex >= DailyCustomers.Count)
            {
                if (currentDay >= MAX_DEMO_DAYS)
                    StartNewDay(currentDay + 1);
                else
                    EnterMerchantEvening();
            }
            else
            {
                currentPhase = DayPhase.PrepTime;
                timeLeft = 180;
                btnSkipPrep.Visible = true;
                btnSkipPrep.Enabled = true;
                btnSkipPrep.Text = $"Đón khách #{customerIndex + 1}/{DailyCustomers.Count}";
                btnPackageAction.Enabled = false;
                btnPackageAction.Text = "CHỜ\nKHÁCH";
                UpdateWorkbenchControlsVisibility();
                InvalidateAllGameplayCanvases();
                uiMainTimer.Start();
            }

            AutoSaveGame();
            UpdateLiveDebugInfo(force: true);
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
                if (timeLeft <= 0 && hasOpenedDailyLetter)
                    StartCustomerPhase();
            }
            else if (currentPhase == DayPhase.CustomerWaiting)
            {
                timeLeft--;
                pnlTopStatus.Invalidate();
                picCustomerWindow.Invalidate();
                UpdateLiveDebugInfo();
                if (timeLeft <= 0)
                {
                    uiMainTimer.Stop();
                    totalCustomersEncountered++;
                    SoundManager.PlayFail();
                    TriggerRitualBacklash("Hết giờ! Vị khách rời đi vì chờ quá lâu.");
                    if (!isSessionActive) return;

                    AdvanceAfterCustomerResolved();
                }
            }
            else if (currentPhase == DayPhase.Testing5Sec)
            {
                testDelayCounter--;
                picCustomerWindow.Invalidate();
                pnlTopStatus.Invalidate();
                UpdateLiveDebugInfo();

                if (testDelayCounter <= 0)
                {
                    uiMainTimer.Stop();
                    totalCustomersEncountered++;
                    bool isLastCustomer = (customerIndex >= DailyCustomers.Count - 1);

                    if (pendingAnswerCorrect)
                    {
                        SoundManager.PlaySuccess();
                        int reward = timeLeft >= 110 ? 20 : (timeLeft >= 60 ? 15 : 12);
                        string speedNote = timeLeft >= 110 ? " (Thưởng phục vụ thần tốc)" : (timeLeft >= 60 ? " (Thưởng phục vụ nhanh)" : "");
                        coins += reward;
                        totalCustomersServed++;

                        if (customerIndex < DailyCustomers.Count)
                        {
                            string currentCustName = DailyCustomers[customerIndex].Name;
                            if (currentDay == 1 && !Day1SatisfiedCustomers.Contains(currentCustName))
                                Day1SatisfiedCustomers.Add(currentCustName);
                        }

                        currentPhase = DayPhase.CustomerWaiting;
                        picCustomerWindow.Invalidate();
                        MessageBox.Show(
                            $"Nghi thức thành công! Khách hài lòng với {pendingChosenPlant.Name} (+{reward} Xu{speedNote}).\n\n",
                            "Hoàn Thành Nghi Lễ");

                        if (!isLastCustomer)
                        {
                            string taxMsg = ApplyPerceptualTaxByDay();
                            MessageBox.Show($"Thuế Nhận Thức: {taxMsg}");
                        }
                    }
                    else
                    {
                        SoundManager.PlayFail();
                        picCustomerWindow.Invalidate();

                        if (!isLastCustomer)
                        {
                            string taxMsg = ApplyPerceptualTaxByDay();
                            TriggerRitualBacklash(
                                $"Nghi thức phản tác dụng với {pendingChosenPlant.Name}! Khách không trả tiền.\n" +
                                $"Thuế Nhận Thức: {taxMsg}");
                        }
                        else
                        {
                            TriggerRitualBacklash(
                                $"Nghi thức phản tác dụng với {pendingChosenPlant.Name}! Khách không trả tiền.");
                        }
                    }

                    if (!isSessionActive) return;

                    AdvanceAfterCustomerResolved();
                }
            }
        }
    }
}