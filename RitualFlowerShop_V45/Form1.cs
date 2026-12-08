using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace RitualFlowerShop_V45
{
    public partial class Form1 : Form
    {
        private List<PlantDef> AllEncyclopediaPlants;
        private List<PottedInstance> DailyShelfPlants = new List<PottedInstance>();
        private List<CustomerDef> DailyCustomers = new List<CustomerDef>();
        private List<SubItemDef> SubItems;
        private List<string> PermanentQuillNotes = new List<string>();
        private List<SavedLetter> DeskLetters = new List<SavedLetter>();

        private DayPhase currentPhase = DayPhase.PrepTime;

        private const int MAX_DEMO_DAYS = 3;
        private int activeSaveSlot = 1;
        private int currentDay = 1;
        private int customerIndex = 0;
        private int timeLeft = 180;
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

        private string merchantDialogue = "";
        private bool isMerchantShopOpen = false;
        private bool day3GiftOpened = false;
        private Rectangle merchantFigureRect = new Rectangle(115, 48, 100, 242);
        private Rectangle customerFigureRect = new Rectangle(140, 85, 90, 205);

        private Random rng = new Random();

        private static readonly Regex PlantColorRegex = new Regex(@"\b(trắng ngà|trắng bạc|trắng đục|vàng nhạt|vàng|xám tro|đỏ thẫm|đỏ tươi|đỏ cam|đỏ san hô|đỏ|xanh lam|trong suốt|cháy đen)\b", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex PotColorRegex = new Regex(@"\b(đất nung đỏ|đất nung|sứ xám lạnh|sứ xám|đá đen thô|đá đen)\b", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private long totalPaintCalls = 0;
        private long lastPaintCountSnapshot = 0;
        private double currentPaintsPerSec = 0;
        private double lastFrameMs = 0;
        private DateTime lastPerfSampleTime = DateTime.UtcNow;
        private Stopwatch paintStopwatch = new Stopwatch();
        private Process currentProc = Process.GetCurrentProcess();

        private List<(Rectangle Rect, int TargetSpread)> tocHitboxes = new List<(Rectangle, int)>();
        private List<(Rectangle Rect, SavedLetter Letter)> deskLetterHitboxes = new List<(Rectangle, SavedLetter)>();

        public Form1()
        {
            InitializeComponent();
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();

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

        private void BeginPerfMeasure()
        {
            paintStopwatch.Restart();
        }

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

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (pnlStartScreen != null && pnlStartScreen.Visible) return;

            if (e.KeyCode == Keys.Escape)
            {
                if (pnlSettingsOverlay.Visible)
                {
                    pnlSettingsOverlay.Visible = false;
                    if (currentPhase != DayPhase.MerchantEvening) uiMainTimer.Start();
                }
                else
                {
                    OpenSettingsMenu();
                }
            }
            else if (e.KeyCode == Keys.F11)
            {
                pnlAdminPanel.Visible = !pnlAdminPanel.Visible;
                if (pnlAdminPanel.Visible) pnlAdminPanel.BringToFront();
            }
            else if (e.KeyCode == Keys.F12)
            {
                pnlLiveDebugPanel.Visible = !pnlLiveDebugPanel.Visible;
                if (pnlLiveDebugPanel.Visible)
                {
                    UpdateLiveDebugInfo();
                    pnlLiveDebugPanel.BringToFront();
                }
            }
        }

        private void PnlStartScreen_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            SetupHighQualityGraphics(g);

            using (LinearGradientBrush bgBrush = new LinearGradientBrush(
                new Rectangle(0, 0, 1280, 765),
                Color.FromArgb(14, 12, 18),
                Color.FromArgb(28, 20, 26),
                LinearGradientMode.Vertical))
            {
                g.FillRectangle(bgBrush, 0, 0, 1280, 765);
            }

            using (GraphicsPath glowPath = new GraphicsPath())
            {
                glowPath.AddEllipse(330, 30, 620, 360);
                using (PathGradientBrush pgb = new PathGradientBrush(glowPath))
                {
                    pgb.CenterColor = Color.FromArgb(42, 215, 165, 85);
                    pgb.SurroundColors = new[] { Color.FromArgb(0, 16, 13, 18) };
                    g.FillPath(pgb, glowPath);
                }
            }

            g.DrawRectangle(GdiCache.BorderGold25, 26, 26, 1212, 676);
            g.DrawRectangle(GdiCache.BorderGold1, 36, 36, 1192, 656);

            using (SolidBrush cornerBrush = new SolidBrush(Color.FromArgb(165, 125, 65)))
            {
                g.FillEllipse(cornerBrush, 31, 31, 10, 10);
                g.FillEllipse(cornerBrush, 1223, 31, 10, 10);
                g.FillEllipse(cornerBrush, 31, 687, 10, 10);
                g.FillEllipse(cornerBrush, 1223, 687, 10, 10);
            }

            string title = "TIỆM HOA BÊN BỜ QUÊN LÃNG";
            SizeF szTitle = g.MeasureString(title, GdiCache.Title27);
            float titleX = (1264 - szTitle.Width) / 2f;
            using (SolidBrush titleShadow = new SolidBrush(Color.FromArgb(110, 0, 0, 0)))
                g.DrawString(title, GdiCache.Title27, titleShadow, titleX + 3, 103);
            g.DrawString(title, GdiCache.Title27, Brushes.Gold, titleX, 100);

            g.DrawLine(GdiCache.DividerGold15, 430, 154, 834, 154);

            string sub = "Phiên Bản V4.5 — Ba Đêm Trông Tiệm Biên Giới";
            SizeF szSub = g.MeasureString(sub, GdiCache.SubItalic115);
            g.DrawString(sub, GdiCache.SubItalic115, Brushes.Wheat, (1264 - szSub.Width) / 2f, 166);
        }

        private void ShowStartScreen()
        {
            uiMainTimer.Stop();
            pnlSettingsOverlay.Visible = false;
            pnlSaveSelectBox.Visible = false;

            int latest = FindLatestSaveSlot();
            btnStartQuickContinue.Enabled = (latest > 0);
            btnStartQuickContinue.BackColor = (latest > 0) ? Color.FromArgb(58, 48, 74) : Color.FromArgb(35, 32, 38);

            pnlStartScreen.Visible = true;
            pnlStartScreen.BringToFront();
        }

        private void OpenSaveSlotsPanel()
        {
            pnlSaveSelectBox.SuspendLayout();
            pnlSaveSelectBox.Controls.Clear();

            Label lblHeader = new Label
            {
                Text = "CHỌN Ô LƯU TRỮ V4.5 (AUTO-SAVE TỰ ĐỘNG)",
                Location = new Point(22, 14),
                AutoSize = true,
                ForeColor = Color.Gold,
                Font = GdiCache.Consolas105Bold
            };
            pnlSaveSelectBox.Controls.Add(lblHeader);

            for (int slot = 1; slot <= 3; slot++)
            {
                int currentSlot = slot;
                string filePath = GetSaveFilePath(currentSlot);
                bool hasSave = File.Exists(filePath);
                string summary = hasSave ? ReadSaveSummary(filePath) : "(Ô trống — Chưa có dữ liệu lưu)";

                Panel card = new Panel
                {
                    Location = new Point(22, 48 + (slot - 1) * 90),
                    Size = new Size(534, 80),
                    BackColor = Color.FromArgb(38, 30, 36),
                    BorderStyle = BorderStyle.FixedSingle
                };

                Label lblSlotInfo = new Label
                {
                    Text = $"V4.5 SLOT #{currentSlot}\n{summary}",
                    Location = new Point(12, 12),
                    Size = new Size(275, 56),
                    ForeColor = hasSave ? Color.Wheat : Color.Silver,
                    Font = GdiCache.Consolas9Bold
                };

                Button btnContinueSlot = new Button
                {
                    Text = "CONTINUE",
                    Location = new Point(295, 20),
                    Size = new Size(105, 38),
                    BackColor = hasSave ? Color.FromArgb(48, 98, 64) : Color.FromArgb(48, 46, 52),
                    ForeColor = Color.White,
                    Font = GdiCache.Consolas9Bold,
                    FlatStyle = FlatStyle.Flat,
                    Enabled = hasSave,
                    Cursor = Cursors.Hand
                };
                btnContinueSlot.Click += (s, e) => LoadGameFromSlot(currentSlot);

                Button btnNewSlot = new Button
                {
                    Text = hasSave ? "CHƠI MỚI" : "BẮT ĐẦU",
                    Location = new Point(410, 20),
                    Size = new Size(110, 38),
                    BackColor = Color.FromArgb(85, 65, 42),
                    ForeColor = Color.Gold,
                    Font = GdiCache.Consolas9Bold,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                btnNewSlot.Click += (s, e) =>
                {
                    if (hasSave)
                    {
                        var confirm = MessageBox.Show($"Ghi đè hành trình mới lên V4.5 Slot #{currentSlot}?", "Xác Nhận Chơi Mới", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (confirm != DialogResult.Yes) return;
                    }
                    StartFreshSaveInSlot(currentSlot);
                };

                card.Controls.AddRange(new Control[] { lblSlotInfo, btnContinueSlot, btnNewSlot });
                pnlSaveSelectBox.Controls.Add(card);
            }

            Button btnBack = new Button
            {
                Text = "< QUAY LẠI",
                Location = new Point(22, 330),
                Size = new Size(160, 38),
                BackColor = Color.FromArgb(62, 52, 58),
                ForeColor = Color.Wheat,
                Font = GdiCache.Consolas95Bold,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnBack.Click += (s, e) => pnlSaveSelectBox.Visible = false;

            Button btnExitFromSave = new Button
            {
                Text = "EXIT GAME",
                Location = new Point(396, 330),
                Size = new Size(160, 38),
                BackColor = Color.FromArgb(95, 40, 40),
                ForeColor = Color.White,
                Font = GdiCache.Consolas95Bold,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnExitFromSave.Click += (s, e) => Application.Exit();

            pnlSaveSelectBox.Controls.AddRange(new Control[] { btnBack, btnExitFromSave });
            pnlSaveSelectBox.ResumeLayout(true);
            pnlSaveSelectBox.Visible = true;
            pnlSaveSelectBox.BringToFront();
        }

        private void PopulateSettingsControls()
        {
            Label lblTitle = new Label
            {
                Text = "CÀI ĐẶT & HỆ THỐNG (V4.5)",
                Location = new Point(78, 16),
                AutoSize = true,
                ForeColor = Color.Gold,
                Font = GdiCache.Consolas115Bold
            };

            Button btnResume = CreateSettingsBtn("TIẾP TỤC CHƠI (RESUME)", 56, Color.FromArgb(48, 90, 62), () =>
            {
                pnlSettingsOverlay.Visible = false;
                if (currentPhase != DayPhase.MerchantEvening) uiMainTimer.Start();
            });

            Button btnRestartDay = CreateSettingsBtn("CHƠI LẠI NGÀY HIỆN TẠI (RESTART)", 108, Color.FromArgb(85, 68, 42), () =>
            {
                var confirm = MessageBox.Show($"Chơi lại từ đầu Ngày {currentDay}?", "Restart Ngày", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm == DialogResult.Yes)
                {
                    pnlSettingsOverlay.Visible = false;
                    StartNewDay(currentDay);
                }
            });

            Button btnManualSave = CreateSettingsBtn("LƯU TIẾN ĐỘ (SAVE GAME)", 160, Color.FromArgb(50, 74, 102), () =>
            {
                AutoSaveGame($"Đã lưu thủ công vào V4.5 Slot #{activeSaveSlot}");
                MessageBox.Show($"Đã lưu tiến độ Ngày {currentDay} vào V4.5 Slot #{activeSaveSlot}!", "Lưu Thành Công");
            });

            Button btnBackToMenu = CreateSettingsBtn("VỀ MÀN HÌNH CHÍNH (BACK TO MENU)", 212, Color.FromArgb(70, 52, 76), () =>
            {
                AutoSaveGame($"Auto-save V4.5 Slot #{activeSaveSlot}");
                ShowStartScreen();
            });

            Button btnExitGame = CreateSettingsBtn("THOÁT GAME (EXIT)", 264, Color.FromArgb(102, 40, 40), () =>
            {
                AutoSaveGame($"Auto-save V4.5 Slot #{activeSaveSlot}");
                Application.Exit();
            });

            pnlSettingsOverlay.Controls.AddRange(new Control[] { lblTitle, btnResume, btnRestartDay, btnManualSave, btnBackToMenu, btnExitGame });
        }

        private Button CreateSettingsBtn(string text, int y, Color bg, Action onClick)
        {
            Button b = new Button
            {
                Text = text,
                Location = new Point(30, y),
                Size = new Size(318, 42),
                BackColor = bg,
                ForeColor = Color.White,
                Font = GdiCache.Consolas95Bold,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderColor = Color.FromArgb(165, 135, 85);
            b.Click += (s, e) => onClick();
            return b;
        }

        private void OpenSettingsMenu()
        {
            uiMainTimer.Stop();
            pnlSettingsOverlay.Visible = true;
            pnlSettingsOverlay.BringToFront();
        }

        private string GetSaveFilePath(int slot)
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"ritual_shop_v45_slot{slot}.sav");
        }

        private int FindLatestSaveSlot()
        {
            int bestSlot = 0;
            DateTime latestTime = DateTime.MinValue;
            for (int i = 1; i <= 3; i++)
            {
                string path = GetSaveFilePath(i);
                if (File.Exists(path))
                {
                    DateTime wt = File.GetLastWriteTime(path);
                    if (wt > latestTime)
                    {
                        latestTime = wt;
                        bestSlot = i;
                    }
                }
            }
            return bestSlot;
        }

        private string ReadSaveSummary(string path)
        {
            try
            {
                var dict = ParseSaveDictionary(path);
                int d = dict.ContainsKey("Day") ? int.Parse(dict["Day"]) : 1;
                int c = dict.ContainsKey("Coins") ? int.Parse(dict["Coins"]) : 15;
                string phaseStr = dict.ContainsKey("Phase") ? dict["Phase"] : "PrepTime";
                string phaseVi = phaseStr == "MerchantEvening" ? "Đêm Thương Nhân"
                    : (phaseStr == "PrepTime" ? "Chuẩn bị" : "Đang đón khách");
                string t = File.GetLastWriteTime(path).ToString("HH:mm dd/MM");
                return $"Ngày {d}/{MAX_DEMO_DAYS} ({phaseVi}) | Xu: {c} | {t}";
            }
            catch
            {
                return "Dữ liệu lưu sẵn sàng";
            }
        }

        private Dictionary<string, string> ParseSaveDictionary(string path)
        {
            var dict = new Dictionary<string, string>();
            foreach (var rawLine in File.ReadAllLines(path))
            {
                int eq = rawLine.IndexOf('=');
                if (eq > 0)
                {
                    string key = rawLine.Substring(0, eq).Trim();
                    string val = rawLine.Substring(eq + 1);
                    dict[key] = val;
                }
            }
            return dict;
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
                    $"Version=4.5",
                    $"Day={currentDay}",
                    $"Phase={phaseToSave}",
                    $"CustomerIndex={customerIndex}",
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
                {
                    lines.Add($"Item_{it.Id}={it.IsOwned}|{it.StockCount}|{it.DailyChargesLeft}|{it.CurrentCooldown}");
                }

                File.WriteAllLines(GetSaveFilePath(activeSaveSlot), lines);

                if (lblAutoSaveBanner != null)
                {
                    lblAutoSaveBanner.Text = reasonBanner ?? $"[Auto-Saved: V4.5 Slot #{activeSaveSlot} - Ngày {currentDay}]";
                    lblAutoSaveBanner.Visible = true;
                }
            }
            catch { }
        }

        private void StartFreshSaveInSlot(int slot)
        {
            activeSaveSlot = slot;
            coins = 15;
            day3GiftOpened = false;
            AllEncyclopediaPlants = GameDatabase.GetAllPlants();
            SubItems = GameDatabase.GetDefaultSubItems();
            PermanentQuillNotes.Clear();
            DeskLetters.Clear();

            pnlStartScreen.Visible = false;
            StartNewDay(1);
            AutoSaveGame($"[Auto-Saved: V4.5 Slot #{activeSaveSlot} - Ngày 1]");
        }

        private void LoadGameFromSlot(int slot)
        {
            string path = GetSaveFilePath(slot);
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

                var dict = ParseSaveDictionary(path);

                int loadedDay = dict.ContainsKey("Day") ? int.Parse(dict["Day"]) : 1;
                if (loadedDay < 1) loadedDay = 1;
                if (loadedDay > MAX_DEMO_DAYS) loadedDay = MAX_DEMO_DAYS;
                currentDay = loadedDay;

                string phaseStr = dict.ContainsKey("Phase") ? dict["Phase"] : "PrepTime";
                if (!Enum.TryParse(phaseStr, out currentPhase))
                    currentPhase = DayPhase.PrepTime;

                customerIndex = dict.ContainsKey("CustomerIndex") ? int.Parse(dict["CustomerIndex"]) : 0;
                timeLeft = dict.ContainsKey("TimeLeft") ? int.Parse(dict["TimeLeft"]) : 150;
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
                {
                    PermanentQuillNotes.AddRange(dict["QuillNotes"].Split(new[] { "||" }, StringSplitOptions.RemoveEmptyEntries));
                }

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
                            var custObj = CreateCustomer(cp[0], targetP, coat);
                            if (cp.Length >= 4) custObj.IsDialogueCorrupted = bool.Parse(cp[3]);
                            if (cp.Length >= 5) custObj.IsDialogueRestored = bool.Parse(cp[4]);
                            DailyCustomers.Add(custObj);
                        }
                    }
                }
                if (DailyCustomers.Count == 0)
                {
                    var targetP = DailyShelfPlants[0].Def;
                    DailyCustomers.Add(CreateCustomer("Bà Lão Bán Bánh", targetP, Color.FromArgb(115, 105, 115)));
                }

                isBookOpen = false;
                bookSpread = 0;
                isShelfOpen = false;
                pnlShelfOverlay.Visible = false;
                isMerchantShopOpen = false;
                pnlMerchantShopOverlay.Visible = false;
                selectedSlot = -1;
                txtNoteBox.Text = "";
                tempPrismBoost = tempSmellBoost = tempSoundBoost = tempOilBoost = false;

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
                    currentInspectNote = $"Đã khôi phục tiến độ Đêm {currentDay}/{MAX_DEMO_DAYS}. Mở tủ CÂY để chọn chậu.";

                    UpdateWorkbenchControlsVisibility();
                    InvalidateAllGameplayCanvases();
                    UpdateLiveDebugInfo();

                    uiMainTimer.Stop();
                    uiMainTimer.Start();
                }

                lblAutoSaveBanner.Text = $"[Đã tải V4.5 Slot #{activeSaveSlot} — Ngày {currentDay}/{MAX_DEMO_DAYS}]";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi đọc file lưu trữ: {ex.Message}\nSẽ khởi tạo lại ô lưu này.", "Thông Báo Save");
                StartFreshSaveInSlot(slot);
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

        private void OnShelfSlotClicked(int idx)
        {
            selectedSlot = idx;
            tempPrismBoost = false;
            tempSmellBoost = false;
            tempSoundBoost = false;
            tempOilBoost = false;
            txtNoteBox.Text = DailyShelfPlants[selectedSlot].PlayerNote;
            currentInspectNote = $"Đã đặt Chậu #{selectedSlot + 1} lên khăn vải lanh.";
            isShelfOpen = false;
            pnlShelfOverlay.Visible = false;
            UpdateWorkbenchControlsVisibility();
            picWorkbench.Invalidate();
            UpdateLiveDebugInfo();
        }

        private void EnterMerchantEvening(bool saveOnEnter = true)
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
                ? "\"Chào người giữ tiệm trẻ... Gió đêm biên giới bắt đầu trở lạnh rồi, đêm thử việc đầu tiên vẫn bình an chứ?\""
                : "\"Lại gặp nhau dưới ánh đèn dầu rồi... Đêm mai là đêm thứ ba — đêm cuối cùng trước khi chủ tiệm trở về, đừng chủ quan nhé.\"";

            UpdateWorkbenchControlsVisibility();
            picWorkbench.Invalidate();
            picCustomerWindow.Invalidate();
            pnlTopStatus.Invalidate();
            if (saveOnEnter)
                AutoSaveGame($"[Auto-Saved: Đêm Ngày {currentDay}/{MAX_DEMO_DAYS}]");
            UpdateLiveDebugInfo();
        }

        private void OpenMerchantShopWindow()
        {
            isMerchantShopOpen = true;
            pnlMerchantShopOverlay.SuspendLayout();
            pnlMerchantShopOverlay.Controls.Clear();

            Label lblShopHeader = new Label
            {
                Text = "HÀNH TRANG LỮ KHÁCH ĐÊM",
                Location = new Point(18, 14),
                AutoSize = true,
                ForeColor = Color.Gold,
                Font = GdiCache.Consolas105Bold
            };
            Button btnCloseShop = new Button
            {
                Text = "Rời quầy hàng",
                Location = new Point(445, 10),
                Size = new Size(135, 28),
                BackColor = Color.FromArgb(75, 42, 42),
                ForeColor = Color.Wheat,
                Font = GdiCache.Consolas85Bold,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCloseShop.Click += (s, e) =>
            {
                isMerchantShopOpen = false;
                pnlMerchantShopOverlay.Visible = false;
                picWorkbench.Invalidate();
                UpdateLiveDebugInfo();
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
                    Font = GdiCache.Consolas105Bold,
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
                        merchantDialogue = $"\"Trong túi cậu chỉ còn {coins} Xu, chưa đủ {item.Price} Xu để đổi lấy món này đâu.\"";
                        picCustomerWindow.Invalidate();
                        return;
                    }
                    coins -= item.Price;
                    item.IsOwned = true;
                    item.StockCount++;
                    btnBuy.Text = $"{item.Name}  —  {item.Price} Xu  (Đang giữ: {item.StockCount})";
                    merchantDialogue = "\"Tiền trao cháo múc. Cứ cất kỹ vào túi áo mà phòng thân.\"";
                    RefreshItemButtons();
                    picCustomerWindow.Invalidate();
                    AutoSaveGame();
                    UpdateLiveDebugInfo();
                };

                pnlMerchantShopOverlay.Controls.Add(btnBuy);
                cardY += 76;
            }

            pnlMerchantShopOverlay.ResumeLayout(true);
            pnlMerchantShopOverlay.Visible = true;
            pnlMerchantShopOverlay.BringToFront();
            UpdateLiveDebugInfo();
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
            if (isShelfOpen)
            {
                RefreshShelfSlotTexts();
                pnlShelfOverlay.Invalidate();
                pnlShelfOverlay.BringToFront();
            }
            UpdateLiveDebugInfo();
        }

        private void RefreshShelfSlotTexts()
        {
            int effectiveEye = GetEffectiveEyeLevel(false);
            bool isDesaturated = effectiveEye >= 1;
            pnlShelfOverlay.BackColor = isDesaturated ? Color.FromArgb(30, 29, 30) : Color.FromArgb(34, 22, 16);

            for (int i = 0; i < 8; i++)
            {
                if (i < DailyShelfPlants.Count)
                {
                    shelfSlotButtons[i].Visible = true;
                    shelfSlotButtons[i].BackColor = isDesaturated ? Color.FromArgb(42, 41, 43) : Color.FromArgb(48, 32, 24);
                    shelfSlotButtons[i].ForeColor = isDesaturated ? Color.LightGray : Color.Wheat;
                    shelfSlotButtons[i].FlatAppearance.BorderColor = isDesaturated ? Color.DimGray : Color.FromArgb(130, 95, 55);

                    string n = string.IsNullOrWhiteSpace(DailyShelfPlants[i].PlayerNote) ? "" : $"\n[{DailyShelfPlants[i].PlayerNote.Trim()}]";
                    shelfSlotButtons[i].Text = $"Chậu #{i + 1}{n}";
                    shelfSlotButtons[i].Invalidate();
                }
                else shelfSlotButtons[i].Visible = false;
            }
        }

        private int GetEffectiveEyeLevel(bool allowPrismBoost)
        {
            if (allowPrismBoost && tempPrismBoost) return 0;
            int lvl = eyeDebuffLevel;
            if (dimColorPenalty && lvl == 0) lvl = 1;
            return Math.Min(3, lvl);
        }

        private void PopulateAdminAndDebugControls()
        {
            Label lblAdm = new Label { Text = "ADMIN PANEL (F11)", ForeColor = Color.Cyan, Font = GdiCache.Consolas10Bold, Location = new Point(10, 10), AutoSize = true };

            Button bReveal = new Button { Text = "Soi đáp án chậu đang chọn", Location = new Point(10, 40), Size = new Size(315, 28), BackColor = Color.DarkSlateBlue, ForeColor = Color.White };
            bReveal.Click += (s, e) =>
            {
                if (selectedSlot < 0) { MessageBox.Show("Chưa đặt chậu nào lên bàn!"); return; }
                var p = DailyShelfPlants[selectedSlot].Def;
                MessageBox.Show($"Chậu #{selectedSlot + 1}: {p.Name}\nCông dụng: {p.Purpose}", "Admin Reveal");
            };

            Button bShopNow = new Button { Text = "Gọi Thương Nhân ngay (Cuối ngày)", Location = new Point(10, 75), Size = new Size(315, 28), BackColor = Color.DarkGreen, ForeColor = Color.White };
            bShopNow.Click += (s, e) => { uiMainTimer.Stop(); coins += 30; picCustomerWindow.Invalidate(); EnterMerchantEvening(); };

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
                UpdateLiveDebugInfo();
            };

            Button bEyeStep = new Button { Text = "Tăng +1 nấc giảm thị giác (Mắt 0->3)", Location = new Point(10, 145), Size = new Size(315, 28), BackColor = Color.Indigo, ForeColor = Color.White };
            bEyeStep.Click += (s, e) =>
            {
                eyeDebuffLevel = (eyeDebuffLevel + 1) % 4;
                RefreshShelfSlotTexts();
                picPlayerCard.Invalidate();
                picWorkbench.Invalidate();
                UpdateLiveDebugInfo();
            };

            Button bTime = new Button { Text = "+60 giây đồng hồ", Location = new Point(10, 180), Size = new Size(315, 28), BackColor = Color.DarkGoldenrod, ForeColor = Color.White };
            bTime.Click += (s, e) => { timeLeft += 60; pnlTopStatus.Invalidate(); UpdateLiveDebugInfo(); };

            Button bClear = new Button { Text = "Hồi phục nhân dạng & Xóa Debuff", Location = new Point(10, 215), Size = new Size(315, 28), BackColor = Color.DarkRed, ForeColor = Color.White };
            bClear.Click += (s, e) =>
            {
                eyeDebuffLevel = 0;
                debuffNoSmell = debuffNoSound = debuffNoTouch = debuffLangVisual = dimColorPenalty = false;
                smellSoundDebuffOrder.Clear();
                dailyMistakes = 0;
                foreach (var pl in AllEncyclopediaPlants) pl.IsTextCorrupted = false;
                RefreshShelfSlotTexts();
                picPlayerCard.Invalidate(); picWorkbench.Invalidate(); picBookCanvas.Invalidate();
                UpdateLiveDebugInfo();
            };

            pnlAdminPanel.Controls.AddRange(new Control[] { lblAdm, bReveal, bShopNow, bItems, bEyeStep, bTime, bClear });

            Label lblDbgHeader = new Label { Text = "FULL TELEMETRY & RUNTIME DEBUGGER (F12)", ForeColor = Color.LimeGreen, Font = GdiCache.Consolas95Bold, Location = new Point(10, 8), AutoSize = true };

            Button btnCopyTelemetry = new Button
            {
                Text = "Copy Log",
                Location = new Point(352, 5),
                Size = new Size(76, 22),
                BackColor = Color.FromArgb(35, 65, 55),
                ForeColor = Color.PaleGreen,
                Font = GdiCache.Consolas8Bold,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCopyTelemetry.Click += (s, e) =>
            {
                if (!string.IsNullOrEmpty(txtLiveDebugConsole.Text))
                {
                    Clipboard.SetText(txtLiveDebugConsole.Text);
                    btnCopyTelemetry.Text = "Copied!";
                }
            };

            Button btnForceGc = new Button
            {
                Text = "GC",
                Location = new Point(434, 5),
                Size = new Size(48, 22),
                BackColor = Color.FromArgb(65, 48, 38),
                ForeColor = Color.Gold,
                Font = GdiCache.Consolas8Bold,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnForceGc.Click += (s, e) =>
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
                UpdateLiveDebugInfo();
            };

            pnlLiveDebugPanel.Controls.AddRange(new Control[] { lblDbgHeader, btnCopyTelemetry, btnForceGc, txtLiveDebugConsole });
        }

        private void UpdateLiveDebugInfo()
        {
            if (pnlLiveDebugPanel == null || !pnlLiveDebugPanel.Visible) return;

            currentProc.Refresh();
            double workingSetMb = currentProc.WorkingSet64 / (1024.0 * 1024.0);
            double managedMb = GC.GetTotalMemory(false) / (1024.0 * 1024.0);

            string activeCustStr = (currentPhase == DayPhase.CustomerWaiting || currentPhase == DayPhase.Testing5Sec) && customerIndex < DailyCustomers.Count
                ? $"{DailyCustomers[customerIndex].Name} | Cần: [{DailyCustomers[customerIndex].RequiredPlantId}] | Corrupted={DailyCustomers[customerIndex].IsDialogueCorrupted} | Restored={DailyCustomers[customerIndex].IsDialogueRestored}"
                : "Không có khách";

            string tablePlant = (selectedSlot >= 0 && selectedSlot < DailyShelfPlants.Count)
                ? $"Chậu #{selectedSlot + 1} -> ID=[{DailyShelfPlants[selectedSlot].Def.Id}] ({DailyShelfPlants[selectedSlot].Def.Name})"
                : "Trống (-1)";

            string shelfLines = "";
            for (int i = 0; i < DailyShelfPlants.Count; i++)
            {
                var sp = DailyShelfPlants[i];
                string selMark = (i == selectedSlot) ? " <== BÀN" : "";
                string noteTag = string.IsNullOrWhiteSpace(sp.PlayerNote) ? "" : $" [Note: {sp.PlayerNote.Trim()}]";
                shelfLines += $"  #{i + 1}: {sp.Def.Id,-10} ({sp.Def.PotType,-10}){noteTag}{selMark}\r\n";
            }

            string queueLines = "";
            for (int i = 0; i < DailyCustomers.Count; i++)
            {
                var cu = DailyCustomers[i];
                string st = i < customerIndex ? "DONE" : (i == customerIndex ? "NOW " : "WAIT");
                queueLines += $"  [{st}] {i + 1}. {cu.Name,-22} -> Cần: {cu.RequiredPlantId,-10} (Corrupt:{cu.IsDialogueCorrupted})\r\n";
            }

            string itemLines = "";
            foreach (var it in SubItems)
            {
                string qty = it.IsConsumable ? $"Stock={it.StockCount}" : (it.CooldownMax > 0 ? $"CD={it.CurrentCooldown}/{it.CooldownMax}" : $"Charge={it.DailyChargesLeft}/{it.DailyChargesMax}");
                itemLines += $"  {it.Id,-14}: Owned={it.IsOwned,-5} | {qty}\r\n";
            }

            var corruptedList = AllEncyclopediaPlants.Where(p => p.IsTextCorrupted).Select(p => p.Id).ToList();
            string corruptedStr = corruptedList.Count > 0 ? string.Join(", ", corruptedList) : "Không có";

            txtLiveDebugConsole.Text =
                $"=== [1] HIỆU SUẤT & BỘ NHỚ (PERFORMANCE) ===\r\n" +
                $"• Render Speed : {lastFrameMs:F2} ms/paint | {currentPaintsPerSec:F1} paints/s (Total: {totalPaintCalls})\r\n" +
                $"• Memory (RAM) : WorkingSet = {workingSetMb:F1} MB | Managed Heap = {managedMb:F2} MB\r\n" +
                $"• GC Collections: Gen0={GC.CollectionCount(0)} | Gen1={GC.CollectionCount(1)} | Gen2={GC.CollectionCount(2)}\r\n\r\n" +
                $"=== [2] TRẠNG THÁI VÒNG LẶP & LƯU TRỮ ===\r\n" +
                $"• Save Slot    : V4.5 Slot #{activeSaveSlot} ({Path.GetFileName(GetSaveFilePath(activeSaveSlot))})\r\n" +
                $"• Phase / Ngày : {currentPhase} | Ngày {currentDay}/{MAX_DEMO_DAYS} | Timer: {timeLeft}s (Test5s: {testDelayCounter}s)\r\n" +
                $"• Kinh tế / Sai: Coins = {coins} Xu | Sai trong ngày = {dailyMistakes}/{MAX_DAILY_MISTAKES}\r\n" +
                $"• UI Overlays  : ShelfOpen={isShelfOpen} | BookOpen={isBookOpen} (Spread={bookSpread}) | ShopOpen={isMerchantShopOpen}\r\n" +
                $"• Bàn làm việc : {tablePlant}\r\n" +
                $"• Khách hiện tại: {activeCustStr}\r\n\r\n" +
                $"=== [3] THUẾ NHẬN THỨC & BOOST TẠM THỜI ===\r\n" +
                $"• Thị giác (Mắt): RawLevel={eyeDebuffLevel}/3 | Effective(Bàn)={GetEffectiveEyeLevel(true)}/3 | Effective(Tủ)={GetEffectiveEyeLevel(false)}/3\r\n" +
                $"• Giác quan khác: ÙTai={debuffNoSound} | MấtMũi={debuffNoSmell} | TêTay={debuffNoTouch} | NhòeSách={debuffLangVisual} | PhaiMàu={dimColorPenalty}\r\n" +
                $"• Thứ tự Mũi/Tai: {(smellSoundDebuffOrder.Count > 0 ? string.Join(" -> ", smellSoundDebuffOrder) : "Trống")}\r\n" +
                $"• Boost hiện tại: Prism={tempPrismBoost} | Smell={tempSmellBoost} | Sound={tempSoundBoost} | Oil={tempOilBoost}\r\n" +
                $"• Trang sách đen: {corruptedStr} | Ghi chú Bút Lông: {PermanentQuillNotes.Count} dòng\r\n\r\n" +
                $"=== [4] 8 CHẬU TRONG TỦ KÍNH HÔM NAY ===\r\n{shelfLines}\r\n" +
                $"=== [5] HÀNG ĐỢI KHÁCH HÀNG ({DailyCustomers.Count} KHÁCH) ===\r\n{queueLines}\r\n" +
                $"=== [6] KHO VẬT PHẨM HỖ TRỢ ===\r\n{itemLines}";
        }

        private void StartNewDay(int day)
        {
            if (day > MAX_DEMO_DAYS)
            {
                uiMainTimer.Stop();
                currentDay = MAX_DEMO_DAYS;
                AutoSaveGame($"[Hoàn thành Demo - V4.5 Slot #{activeSaveSlot}]");
                MessageBox.Show(
                    "Sương đêm tan dần nhường chỗ cho ánh sáng nhợt nhạt của bình minh ngày thứ tư. Tiếng chuông cửa khẽ rung lên — người chủ tiệm cũ đã trở về, ánh mắt dừng lại thật lâu trên gương mặt vẹn nguyên và tỉnh táo của bạn.\n\n" +
                    "\"Ba đêm sương biên giới không lấy đi được ký ức hay nhân dạng của cậu. Cậu đã vượt qua kỳ thử việc rồi. Từ đêm mai, những ngăn tủ khóa kín phía sau tiệm và cuốn Dược Điển thật sự sẽ mở ra...\"\n\n" +
                    $"=== TỔNG KẾT BẢN DEMO V4.5 (3 ĐÊM THỬ VIỆC) ===\n" +
                    $"• Ô Lưu Trữ: V4.5 Slot #{activeSaveSlot}\n" +
                    $"• Số Xu tích lũy: {coins} Xu\n" +
                    $"• Ghi chú vĩnh viễn đã chép: {PermanentQuillNotes.Count} dòng\n\n" +
                    "Nhấn OK để quay về Màn Hình Chính.",
                    "Hoàn Thành Bản Demo — Vượt Qua 3 Đêm Thử Việc");

                ShowStartScreen();
                return;
            }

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
                DailyCustomers.Add(CreateCustomer(prof.Name, targetPlantsForCustomers[i], prof.Coat));
            }

            selectedSlot = -1;
            txtNoteBox.Text = "";
            RefreshShelfSlotTexts();

            currentPhase = DayPhase.PrepTime;
            timeLeft = 180;
            btnSkipPrep.Visible = true;
            btnPackageAction.Enabled = false;
            btnPackageAction.Text = "CHỜ\nKHÁCH";
            currentInspectNote = "Bàn làm việc đang trống. Mở tủ CÂY bên trái để chọn chậu đặt lên khăn vải.";

            UpdateWorkbenchControlsVisibility();
            InvalidateAllGameplayCanvases();
            AutoSaveGame($"[Auto-Saved: Đầu Ngày {currentDay}/{MAX_DEMO_DAYS}]");
            UpdateLiveDebugInfo();

            uiMainTimer.Stop();
            uiMainTimer.Start();
        }

        private void AddOrUpdateDeskLetter(string shortLabel, string title, string content)
        {
            if (!DeskLetters.Any(x => x.Title == title))
            {
                DeskLetters.Add(new SavedLetter { ShortLabel = shortLabel, Title = title, Content = content });
                picBookCanvas.Invalidate();
                AutoSaveGame();
            }
        }

        private void BtnDoorLetter_Click(object sender, EventArgs e)
        {
            if (currentDay == 1)
            {
                string title = "Lá Thư Dán Ở Cửa (Đêm Thử Việc 1/3)";
                string body =
                    "Gửi người học việc mới,\n\n" +
                    "Tôi có việc hệ trọng phải rời thị trấn biên giới này trong ba ngày. Trước khi quyết định có chính thức giao lại tiệm hoa cho cậu hay không, ba đêm tới sẽ là kỳ thử việc của cậu. Những loài thảo mộc trong tủ kính không phải cỏ hoa tầm thường — mỗi chậu đều giữ một nghi lễ cổ xưa. Hãy quan sát kỹ từng cánh hoa, ngửi mùi nhựa, lắng nghe tiếng vang trong thân cây và đối chiếu với cuốn Dược Điển đặt trên bàn.\n\n" +
                    "Ở vùng đất sát bờ Quên Lãng này, không có nghi lễ nào là miễn phí. Mỗi lần cắt cành trao cho khách, làn sương của tiệm sẽ đòi một phần nhận thức làm thuế. Đêm nay, nó sẽ bào mòn thị giác qua từng nấc: trước tiên lấy đi sắc màu của hoa lá, tiếp đến xóa nhòa màu sắc của chậu, và sau cùng phủ màn sương nhiễu che khuất hoàn toàn hình dáng của cây. Đừng hoảng sợ — tôi đã để lại chiếc Kính Lọc Quang Phổ trên bàn; đưa chậu cây qua thấu kính ấy cậu sẽ nhìn thấu lại nguyên trạng của nó.\n\n" +
                    "Bên cạnh chiếc kính còn có cây Bút Lông Ngỗng. Nếu lo bóng tối trong cuốn Dược Điển nuốt mất mặt chữ, hãy dùng nó chép lại những manh mối quan trọng vào trang cuối sổ; những dòng ghi chú vĩnh viễn này sẽ không bao giờ bị phai nhòa.\n\n" +
                    "Và hãy luôn để mắt tới tấm gương nhỏ trước mặt mình. Nếu trao nhầm hoa, khí độc phản tác dụng sẽ ăn mòn dần nhân dạng của cậu trong gương. Một lần sai thì đường nét khuôn mặt mờ nhòa biến mất, hai lần sai thì nửa dung mạo bị xóa rỗng... đến lần thứ ba, cậu sẽ hoàn toàn đánh mất chính mình.\n\n" +
                    "Hẹn gặp lại cậu sau ba đêm nữa,\nNgười chủ tiệm.";

                MessageBox.Show(body, title);
                btnDoorLetter.Visible = false;
                AddOrUpdateDeskLetter("Thư Ngày 1", title, body);
            }
            else if (currentDay == 2)
            {
                string title = "Mẩu Giấy Dưới Khe Cửa (Đêm Thử Việc 2/3)";
                string body =
                    "Gửi người học việc,\n\n" +
                    "Cậu đã trụ vững qua đêm đầu tiên rồi. Nhưng sương ngoài phố hôm nay đặc quánh hơn hôm qua nhiều. Từ đêm thứ hai này, khoản thuế sau mỗi nghi lễ sẽ không còn dừng lại ở đôi mắt nữa — nó sẽ lần lượt làm ù đặc đôi tai, khóa chặt khứu giác và khiến các đầu ngón tay cậu tê cứng mất hết cảm giác.\n\n" +
                    "Nếu lỡ trao nhầm hoa, dòng mực đen trong Dược Điển cũng sẽ trào ngược lên, nuốt chửng từng dòng ghi chép của loài cây đó.\n\n" +
                    "Hãy cố giữ lại từng đồng xu khách trả. Cuối đêm nay lão thương nhân áo choàng sẽ ghé qua; thứ thuốc nhỏ bạc hà và dầu gió của lão tuy đắt đỏ nhưng là cách duy nhất để đánh thức các giác quan đang ngủ mê của cậu trước đêm thử việc cuối cùng.";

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
                    AutoSaveGame();
                    UpdateLiveDebugInfo();
                }

                string title = "Thư Đính Kèm Hộp Quà (Đêm Thử Việc Cuối 3/3)";
                string body =
                    "Bên trong chiếc hộp gỗ cũ kỹ đặt trước thềm cửa là một chiếc Chuông Gió Đồng Thau phủ đầy rêu xanh, đi kèm một phong thư sờn mép:\n\n" +
                    "\"Đây là đêm thử việc thứ ba — đêm cuối cùng trước khi tôi quay trở lại tiệm.\n\n" +
                    "Khi màn sương chạm tới tầng sâu nhất của tâm trí, thứ bị đem ra đóng thuế sẽ là chính ngôn ngữ của con người. Lời của những vị khách bước vào tiệm có thể đứt quãng thành những khoảng trống vô nghĩa, và mặt chữ trong Dược Điển cũng sẽ nhòe đi như bị nước mưa làm ướt.\n\n" +
                    "Mỗi ngày một lần, khi đứng trước một vị khách mà cậu không tài nào hiểu nổi họ đang tìm kiếm điều gì, hãy khẽ rung chiếc chuông đồng này. Tiếng ngân của nó sẽ xua tan sự hỗn loạn trong câu chữ của họ — dù cái giá phải trả là thế giới quanh cậu sẽ hơi nhạt màu đi đôi chút.\n\n" +
                    "Chúc cậu vượt qua đêm cuối này.\"";

                MessageBox.Show(body, title);
                btnDoorLetter.Visible = false;
                AddOrUpdateDeskLetter("Thư Ngày 3", title, body);
            }
        }

        private CustomerDef CreateCustomer(string name, PlantDef targetPlant, Color coat)
        {
            string naturalSpeech = "";
            string corruptedSpeech = "";
            string chimeDirectSpeech = "";
            string statusDesc = "";
            string itemDesc = "";

            switch (targetPlant.Id)
            {
                case "DangTieu":
                    naturalSpeech = "\"Tôi cứ trằn trọc mãi... Có một cái tên rất quan trọng đã tuột khỏi trí nhớ, cậu có loài hoa nào dẫn lối cho ký ức lạc lối quay về không?\"";
                    corruptedSpeech = "\"Tôi cứ trằn trọc mãi... Có một cái tên rất quan trọng đã tuột khỏi [...], cậu có loài hoa nào [...] cho ký ức lạc lối quay về không?\"";
                    chimeDirectSpeech = "\"Làm ơn bán cho tôi một chậu Hoa Đăng Tiêu Bạc, tôi cần nó để dẫn lối tìm lại cái tên đã lạc mất trong ký ức.\"";
                    statusDesc = "Ánh mắt lơ đễnh, thỉnh thoảng lẩm bẩm một cái tên cũ như đang cố níu giữ điều gì sắp quên.";
                    itemDesc = "Một chiếc lồng đèn giấy đã tắt lửa và tấm ảnh chân dung mờ nhòe.";
                    break;

                case "ChuongMu":
                    naturalSpeech = "\"Cơn đau ở vai hành hạ tôi suốt từ chập tối tới giờ... Cậu có loài cây nào giúp gây mê tạm thời để tôi dễ thở hơn chút không?\"";
                    corruptedSpeech = "\"Cơn đau ở vai hành hạ tôi suốt từ chập tối tới giờ... Cậu có loài cây nào giúp [...] tạm thời để tôi [...] hơn chút không?\"";
                    chimeDirectSpeech = "\"Làm ơn lấy giúp tôi Hoa Chuông Mù, tôi cần nó để gây mê tạm thời và xoa dịu cơn đau này.\"";
                    statusDesc = "Trán lấm tấm mồ hôi lạnh, tay ôm chặt lấy bả vai đang run lên từng cơn.";
                    itemDesc = "Cuộn băng vải thấm máu khô và một bình nước nhỏ.";
                    break;

                case "NgaiTro":
                    naturalSpeech = "\"Từ lúc đi ngang qua khu rừng cháy, tôi cứ cảm thấy có bóng người lặng lẽ bám theo sau lưng... Cậu có loài hoa nào giúp thanh tẩy ám ảnh không?\"";
                    corruptedSpeech = "\"Từ lúc đi ngang qua khu rừng cháy, tôi cứ cảm thấy có [...] bám theo sau lưng... Cậu có loài hoa nào giúp [...] ám ảnh không?\"";
                    chimeDirectSpeech = "\"Hãy bán cho tôi Hoa Ngải Tro, tôi cần nó để thanh tẩy ám ảnh và xua đi thứ đang bám theo mình.\"";
                    statusDesc = "Liên tục ngoái nhìn ra sau lưng với vẻ hoảng hốt, dưới gấu áo dính đầy tro bụi.";
                    itemDesc = "Một lá bùa giấy đã cháy xém một góc.";
                    break;

                case "TuyetMu":
                    naturalSpeech = "\"Người nhà tôi nhiễm sương lạnh ngoài ải nên đang sốt cao phát cuồng... Ở đây có loài cây nào hạ được cơn sốt hàn khí đó không?\"";
                    corruptedSpeech = "\"Người nhà tôi nhiễm sương lạnh ngoài ải nên đang [...] phát cuồng... Ở đây có loài cây nào hạ được cơn sốt [...] đó không?\"";
                    chimeDirectSpeech = "\"Cậu lấy giúp tôi Hoa Tuyết Mù nhé, tôi cần nó để hạ cơn sốt hàn khí cho người nhà đang nằm đợi.\"";
                    statusDesc = "Hai gò má đỏ bừng vì sốt cao nhưng hàm răng lại đánh vào nhau lập cập vì rét.";
                    itemDesc = "Chiếc khăn choàng len ướt đẫm sương đêm.";
                    break;

                case "GaiMatMeo":
                    naturalSpeech = "\"Có kẻ đang dùng lời đường mật và ảo giác để lừa gạt cả nhà tôi... Cậu có loài cây nào giúp tôi nhìn thấu được lời dối trá không?\"";
                    corruptedSpeech = "\"Có kẻ đang dùng lời đường mật và [...] để lừa gạt cả nhà tôi... Cậu có loài cây nào giúp tôi [...] được lời dối trá không?\"";
                    chimeDirectSpeech = "\"Tôi cần tìm Hoa Gai Mắt Mèo, xin cậu hãy gói cho tôi một chậu để nhìn thấu lời dối trá kia.\"";
                    statusDesc = "Ánh mắt sắc lạnh nhưng đầy nghi kỵ, liên tục bóp chặt thái dương như đang chống lại ảo ảnh.";
                    itemDesc = "Một chiếc gương đồng nhỏ bị nứt đôi và túi tiền da.";
                    break;

                case "HongDai":
                    naturalSpeech = "\"Đã mấy tuần nay tôi thức trắng đêm, đầu óc kiệt quệ mà vẫn không sao chợp mắt được... Cậu có loài hoa nào giúp ngủ sâu không mộng mị không?\"";
                    corruptedSpeech = "\"Đã mấy tuần nay tôi thức trắng đêm, đầu óc kiệt quệ mà vẫn không sao chợp mắt được... Cậu có loài hoa nào giúp [...] không [...] không?\"";
                    chimeDirectSpeech = "\"Xin cậu bán cho tôi Hoa Hồng Dại Độc, tôi chỉ mong có được một giấc ngủ sâu không mộng mị đêm nay.\"";
                    statusDesc = "Quầng mắt thâm sâu trũng xuống, bước đi lảo đảo vì nhiều đêm liền không chợp mắt.";
                    itemDesc = "Một chiếc gối nhỏ thêu hoa văn cũ kỹ.";
                    break;

                case "VongUu":
                    naturalSpeech = "\"Có một chuyện buồn cứ đè nặng trong lòng khiến tôi không sống nổi nữa... Cậu có loài cây nào giúp cắt đứt nỗi đau buồn này không?\"";
                    corruptedSpeech = "\"Có một chuyện buồn cứ đè nặng trong lòng khiến tôi không sống nổi nữa... Cậu có loài cây nào giúp [...] nỗi [...] này không?\"";
                    chimeDirectSpeech = "\"Làm ơn đưa cho tôi Hoa Vong Ưu, tôi muốn dùng nó để cắt đứt nỗi đau buồn này mãi mãi.\"";
                    statusDesc = "Đôi vai trĩu nặng, giọng nói khản đặc như vừa trải qua một mất mát không thể nguôi ngoai.";
                    itemDesc = "Một chiếc nhẫn bạc cũ bọc trong mảnh lụa đen.";
                    break;

                case "LeBiec":
                    naturalSpeech = "\"Lồng ngực tôi cứ nghẹn ứ lại mà không sao khóc nổi... Cậu có loài hoa nào giúp khơi gợi nước mắt để tôi nhẹ lòng đi một chút không?\"";
                    corruptedSpeech = "\"Lồng ngực tôi cứ nghẹn ứ lại mà không sao [...] nổi... Cậu có loài hoa nào giúp khơi gợi [...] để tôi nhẹ lòng đi một chút không?\"";
                    chimeDirectSpeech = "\"Cậu gói cho tôi một chậu Hoa Lệ Biếc nhé, tôi cần nó để khơi gợi nước mắt và trút bỏ nỗi uất ức này.\"";
                    statusDesc = "Gương mặt cứng đờ vô cảm, lồng ngực phập phồng nghẹn ứ nhưng khóe mắt khô khốc.";
                    itemDesc = "Một bức thư chưa từng được gửi đi.";
                    break;

                case "ThuyTinh":
                    naturalSpeech = "\"Tôi chỉ muốn nói thêm với người đã khuất một câu thôi... Ở tiệm cậu có loài hoa nào giúp kết nối với linh hồn không?\"";
                    corruptedSpeech = "\"Tôi chỉ muốn nói thêm với người đã khuất một câu thôi... Ở tiệm cậu có loài hoa nào giúp [...] với [...] không?\"";
                    chimeDirectSpeech = "\"Xin cậu lấy giúp tôi Hoa Thủy Tinh Thảo, tôi cần nó để kết nối linh hồn và trò chuyện với người đã khuất.\"";
                    statusDesc = "Vẻ mặt bình thản lạ thường, ánh nhìn hướng về khoảng không bên cạnh như đang đi cùng ai đó.";
                    itemDesc = "Một chiếc đồng hồ quả quýt đã ngừng chạy.";
                    break;

                case "BangTam":
                    naturalSpeech = "\"Tim tôi đập loạn lên vì sợ hãi từ nãy tới giờ, tay chân chẳng thể làm chủ nổi... Cậu có loài cây nào giúp giữ bình tĩnh tuyệt đối không?\"";
                    corruptedSpeech = "\"Tim tôi đập loạn lên vì [...] từ nãy tới giờ, tay chân chẳng thể làm chủ nổi... Cậu có loài cây nào giúp giữ [...] tuyệt đối không?\"";
                    chimeDirectSpeech = "\"Làm ơn bán cho tôi Hoa Băng Tâm, tôi cần nó để giữ bình tĩnh tuyệt đối trước nỗi sợ này.\"";
                    statusDesc = "Hơi thở gấp gáp, bàn tay run rẩy bám chặt lấy mép bậu cửa sổ.";
                    itemDesc = "Một chùm chìa khóa sắt leng keng.";
                    break;

                case "TanTro":
                    naturalSpeech = "\"Cái lạnh vùng biên giới rút cạn hơi sức của bạn đồng hành tôi rồi... Cậu có loài hoa nào giúp hồi sinh hơi ấm cho người kiệt sức không?\"";
                    corruptedSpeech = "\"Cái lạnh vùng biên giới rút cạn hơi sức của bạn đồng hành tôi rồi... Cậu có loài hoa nào giúp [...] hơi ấm cho người [...] không?\"";
                    chimeDirectSpeech = "\"Cậu lấy nhanh giúp tôi Hoa Tàn Tro Đỏ, tôi cần nó để hồi sinh hơi ấm cứu người đang kiệt sức ngoài kia.\"";
                    statusDesc = "Môi tím tái, quần áo phủ một lớp băng mỏng như vừa vượt qua dãy núi tuyết.";
                    itemDesc = "Một hộp diêm ẩm ướt và chiếc bi đông rỗng.";
                    break;

                default:
                    naturalSpeech = "\"Vết thương sâu ở tay tôi mãi không chịu khép miệng... Cậu có loài cây nào giúp cầm máu nhanh chóng không?\"";
                    corruptedSpeech = "\"Vết thương sâu ở tay tôi mãi không chịu khép miệng... Cậu có loài cây nào giúp [...] nhanh chóng không?\"";
                    chimeDirectSpeech = "\"Xin cậu bán cho tôi Hoa Huyết Dụ Rừng, tôi cần nó để cầm máu vết thương sâu trên tay.\"";
                    statusDesc = "Cánh tay phải quấn chặt lớp vải thô đang rỉ máu tươi.";
                    itemDesc = "Một chiếc búa rèn nhỏ đeo bên thắt lưng.";
                    break;
            }

            return new CustomerDef
            {
                Name = name,
                RequiredPlantId = targetPlant.Id,
                HintPurpose = targetPlant.Purpose,
                FullDialogue = naturalSpeech,
                CorruptedDialogue = corruptedSpeech,
                RestoredChimeDialogue = chimeDirectSpeech,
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
                if (currentDay < MAX_DEMO_DAYS)
                {
                    EnterMerchantEvening();
                }
                else
                {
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
            tempSmellBoost = false;
            tempSoundBoost = false;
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
            AutoSaveGame();
            UpdateLiveDebugInfo();
        }

        private void UiMainTimer_Tick(object sender, EventArgs e)
        {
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
                pnlTopStatus.Invalidate();
                UpdateLiveDebugInfo();
                if (timeLeft <= 0)
                {
                    uiMainTimer.Stop();
                    TriggerRitualBacklash("Hết giờ! Vị khách rời đi vì chờ quá lâu.");
                    customerIndex++;
                    AutoSaveGame();
                    StartCustomerPhase();
                    uiMainTimer.Start();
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

                    string taxMsg = ApplyPerceptualTaxByDay();

                    if (pendingAnswerCorrect)
                    {
                        int reward = timeLeft >= 110 ? 20 : (timeLeft >= 60 ? 15 : 12);
                        string speedNote = timeLeft >= 110 ? " (Thưởng phục vụ thần tốc)" : (timeLeft >= 60 ? " (Thưởng phục vụ nhanh)" : "");
                        coins += reward;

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

                    customerIndex++;
                    AutoSaveGame();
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
                if (eyeDebuffLevel < 3) eyeDebuffLevel++;
                RefreshShelfSlotTexts();
                picPlayerCard.Invalidate();
                picWorkbench.Invalidate();

                if (eyeDebuffLevel == 1)
                    return "Sương mờ thị giác (Nấc 1/3): Hoa và lá mất hết sắc màu, đồng tử trong gương hơi bạc đi.";
                if (eyeDebuffLevel == 2)
                    return "Sương mờ thị giác (Nấc 2/3): Màu sắc của chậu cũng biến mất theo.";
                return "Mù thị giác (Nấc 3/3): Màn nhiễu sương che khuất hoàn toàn hình dáng của cây.";
            }
            else if (currentDay == 2)
            {
                List<int> senses = new List<int>();
                if (!debuffNoSound) senses.Add(0);
                if (!debuffNoSmell) senses.Add(1);
                if (!debuffNoTouch) senses.Add(2);

                if (senses.Count == 0) return "Cả thính giác, khứu giác và xúc giác của bạn đều đã tê liệt.";
                int pick = senses[rng.Next(senses.Count)];
                if (pick == 0)
                {
                    debuffNoSound = true;
                    if (!smellSoundDebuffOrder.Contains("sound")) smellSoundDebuffOrder.Add("sound");
                    return "Ù Tai: Không còn nghe được âm thanh từ chậu cây.";
                }
                if (pick == 1)
                {
                    debuffNoSmell = true;
                    if (!smellSoundDebuffOrder.Contains("smell")) smellSoundDebuffOrder.Add("smell");
                    return "Mất Khứu Giác: Không còn ngửi thấy mùi hương của cây.";
                }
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
            UpdateLiveDebugInfo();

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
                    "Hình hài và ký ức của bạn đã bị ăn mòn hoàn toàn. Kỳ thử việc thất bại — trò chơi sẽ quay về Ngày 1.",
                    "Đánh Mất Chính Mình");
                StartFreshSaveInSlot(activeSaveSlot);
            }
        }

        private string GetVisualInspectText(PlantDef plant, int effectiveEye)
        {
            if (effectiveEye <= 0)
                return $"[XEM]: {plant.LookDesc}";

            if (effectiveEye >= 3)
                return "[MÙ HÌNH DÁNG]: Làn sương nhiễu đặc quánh che khuất hoàn toàn hình dáng lẫn màu sắc của cây! (Dùng Kính Lọc Quang Phổ)";

            string text = PlantColorRegex.Replace(plant.LookDesc, "[xám mờ]");

            if (effectiveEye == 1)
            {
                return $"[XEM - MẤT MÀU CÂY]: {text}";
            }
            else
            {
                text = PotColorRegex.Replace(text, "[chậu xám]");
                return $"[XEM - MẤT MÀU CÂY & CHẬU]: {text}";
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
            UpdateLiveDebugInfo();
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
            UpdateLiveDebugInfo();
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

        private void PnlTopStatus_Paint(object sender, PaintEventArgs e)
        {
            BeginPerfMeasure();
            Graphics g = e.Graphics;
            SetupHighQualityGraphics(g);

            string centerPhaseText = currentPhase == DayPhase.PrepTime
                ? $"NGÀY {currentDay}/{MAX_DEMO_DAYS} (V4.5)   |   CHUẨN BỊ: {timeLeft / 60:D2}:{timeLeft % 60:D2}"
                : (currentPhase == DayPhase.MerchantEvening
                    ? $"ĐÊM NGÀY {currentDay}/{MAX_DEMO_DAYS}   |   LÃO THƯƠNG NHÂN GHÉ TIỆM"
                    : (currentPhase == DayPhase.Testing5Sec
                        ? $"NGÀY {currentDay}/{MAX_DEMO_DAYS}   |   KHÁCH ĐANG THỬ HOA... ({testDelayCounter}s)"
                        : $"NGÀY {currentDay}/{MAX_DEMO_DAYS}   |   KHÁCH {customerIndex + 1}/{DailyCustomers.Count}   |   ĐỢI: {timeLeft / 60:D2}:{timeLeft % 60:D2}"));

            Brush timeBrush = (timeLeft <= 30 && currentPhase == DayPhase.CustomerWaiting) ? Brushes.OrangeRed : Brushes.Wheat;
            SizeF textSize = g.MeasureString(centerPhaseText, GdiCache.Consolas105Bold);
            float centerX = (pnlTopStatus.Width - textSize.Width) / 2f - 45f;
            g.DrawString(centerPhaseText, GdiCache.Consolas105Bold, timeBrush, Math.Max(185, centerX), 8);
            EndPerfMeasure();
        }

        private void PicWorkbench_Paint(object sender, PaintEventArgs e)
        {
            BeginPerfMeasure();
            Graphics g = e.Graphics;
            SetupHighQualityGraphics(g);
            int w = picWorkbench.Width, h = picWorkbench.Height;

            Color woodTop = dimColorPenalty ? Color.FromArgb(34, 30, 28) : Color.FromArgb(48, 31, 22);
            Color woodBot = dimColorPenalty ? Color.FromArgb(24, 22, 20) : Color.FromArgb(32, 20, 14);
            using (LinearGradientBrush woodBrush = new LinearGradientBrush(new Rectangle(0, 0, w, h), woodTop, woodBot, LinearGradientMode.Vertical))
                g.FillRectangle(woodBrush, 0, 0, w, h);

            using (Pen plankPen = new Pen(Color.FromArgb(26, 16, 10), 1.5f))
            {
                for (int y = 0; y < h; y += 26)
                    g.DrawLine(plankPen, 0, y, w, y);
            }

            if (currentPhase == DayPhase.MerchantEvening)
            {
                g.DrawString("Cửa tiệm đã vắng khách. Bấm vào Lão Thương Nhân bên cửa sổ để xem hàng, hoặc khép cửa nghỉ ngơi.",
                    GdiCache.Segoe95Italic, Brushes.Wheat, new RectangleF(45, 75, 510, 50));
                EndPerfMeasure();
                return;
            }

            Rectangle clothShadow = new Rectangle(120, 47, 315, 215);
            g.FillRectangle(GdiCache.Shadow90, clothShadow);

            Rectangle clothRect = new Rectangle(115, 42, 315, 215);
            g.FillRectangle(GdiCache.ClothBrush, clothRect);
            g.DrawRectangle(GdiCache.ClothBorderPen, clothRect);
            g.DrawRectangle(GdiCache.ClothStitchPen, clothRect.X + 7, clothRect.Y + 7, clothRect.Width - 14, clothRect.Height - 14);

            if (selectedSlot >= 0 && selectedSlot < DailyShelfPlants.Count)
            {
                var p = DailyShelfPlants[selectedSlot].Def;
                int effectiveEye = GetEffectiveEyeLevel(true);
                DrawDetailedPlant(g, p, 272, 184, effectiveEye, isMini: false);
                g.DrawString($"[Chậu #{selectedSlot + 1}]", GdiCache.Consolas95Bold, Brushes.Gold, 235, 12);
            }
            else
            {
                g.DrawString("(Chưa đặt chậu hoa lên bàn)", GdiCache.Consolas95Italic, Brushes.LightGray, 178, 140);
            }

            Rectangle noteStripRect = new Rectangle(14, 272, 430, 82);
            g.FillRectangle(GdiCache.NotePaper, noteStripRect);
            using (Pen noteBorder = new Pen(Color.FromArgb(95, 72, 48), 2))
                g.DrawRectangle(noteBorder, noteStripRect);
            g.DrawString("GHI NHẬN CẢM QUAN:", GdiCache.Consolas8Bold, Brushes.SaddleBrown, noteStripRect.X + 8, noteStripRect.Y + 5);
            g.DrawString(currentInspectNote, GdiCache.Segoe86Bold, GdiCache.InkDark, new RectangleF(noteStripRect.X + 8, noteStripRect.Y + 22, noteStripRect.Width - 16, 54));
            EndPerfMeasure();
        }

        private void DrawDetailedPlant(Graphics g, PlantDef p, int cx, int baseY, int eyeLevel, bool isMini)
        {
            float scale = isMini ? 0.48f : 1.0f;

            if (eyeLevel >= 3)
            {
                int fw = (int)(96 * scale), fh = (int)(175 * scale);
                using (SolidBrush fogOuter = new SolidBrush(Color.FromArgb(145, 85, 85, 92)))
                using (SolidBrush fogInner = new SolidBrush(Color.FromArgb(185, 65, 65, 70)))
                using (Pen staticPen = new Pen(Color.FromArgb(165, 145, 145, 150), isMini ? 1.2f : 2f))
                {
                    g.FillEllipse(fogOuter, cx - fw / 2, baseY - (int)(120 * scale), fw, fh);
                    g.FillEllipse(fogInner, cx - (int)(32 * scale), baseY - (int)(105 * scale), (int)(64 * scale), (int)(145 * scale));

                    int step = isMini ? 7 : 11;
                    for (int ny = baseY - (int)(105 * scale); ny <= baseY + (int)(40 * scale); ny += step)
                    {
                        int offset = ((ny * 7) % 18) - 9;
                        g.DrawLine(staticPen, cx - (int)(32 * scale) + offset, ny, cx + (int)(32 * scale) + offset, ny);
                    }
                }
                return;
            }

            bool plantGrey = (eyeLevel >= 1);
            Color stemCol = plantGrey ? Color.FromArgb(88, 90, 88) : Color.FromArgb(48, 96, 44);
            Color leafCol = plantGrey ? Color.FromArgb(105, 108, 105) : Color.FromArgb(62, 118, 56);
            Color flowerCol = plantGrey ? Color.FromArgb(152, 152, 156) : p.FlowerColor;
            Color flowerDark = ControlPaint.Dark(flowerCol, 0.25f);
            Color flowerLight = ControlPaint.Light(flowerCol, 0.35f);

            g.FillEllipse(GdiCache.Shadow90, cx - 38 * scale, baseY + 46 * scale, 76 * scale, 14 * scale);

            int stemH = (int)(84 * scale);
            int stemW = Math.Max(3, (int)(8 * scale));
            using (SolidBrush stemB = new SolidBrush(stemCol))
            using (SolidBrush leafB = new SolidBrush(leafCol))
            {
                g.FillRectangle(stemB, cx - stemW / 2, baseY - stemH, stemW, stemH);
                g.FillEllipse(leafB, cx - 26 * scale, baseY - 48 * scale, 22 * scale, 11 * scale);
                g.FillEllipse(leafB, cx + 4 * scale, baseY - 56 * scale, 22 * scale, 11 * scale);
            }

            int fy = baseY - (int)(94 * scale);
            using (SolidBrush fb = new SolidBrush(flowerCol))
            using (SolidBrush fDark = new SolidBrush(flowerDark))
            using (SolidBrush fLight = new SolidBrush(flowerLight))
            using (Pen outline = new Pen(Color.FromArgb(30, 22, 18), isMini ? 1.2f : 1.8f))
            {
                switch (p.Id)
                {
                    case "ChuongMu":
                    case "LeBiec":
                        PointF[] bell = {
                            new PointF(cx, fy - 24 * scale),
                            new PointF(cx - 24 * scale, fy + 16 * scale),
                            new PointF(cx + 24 * scale, fy + 16 * scale)
                        };
                        g.FillPolygon(fb, bell);
                        g.DrawPolygon(outline, bell);
                        g.FillEllipse(fDark, cx - 8 * scale, fy + 10 * scale, 16 * scale, 12 * scale);
                        break;

                    case "GaiMatMeo":
                    case "HuyetDu":
                        for (int a = 0; a < 6; a++)
                        {
                            double rad = a * Math.PI / 3.0;
                            float px = cx + (float)(Math.Cos(rad) * 24 * scale);
                            float py = fy + (float)(Math.Sin(rad) * 20 * scale);
                            g.FillEllipse(fb, px - 10 * scale, py - 10 * scale, 20 * scale, 20 * scale);
                            g.DrawEllipse(outline, px - 10 * scale, py - 10 * scale, 20 * scale, 20 * scale);
                        }
                        g.FillEllipse(fDark, cx - 9 * scale, fy - 9 * scale, 18 * scale, 18 * scale);
                        break;

                    case "HongDai":
                    case "VongUu":
                        g.FillEllipse(fDark, cx - 28 * scale, fy - 22 * scale, 56 * scale, 44 * scale);
                        g.DrawEllipse(outline, cx - 28 * scale, fy - 22 * scale, 56 * scale, 44 * scale);
                        g.FillEllipse(fb, cx - 20 * scale, fy - 16 * scale, 40 * scale, 32 * scale);
                        g.FillEllipse(fLight, cx - 10 * scale, fy - 8 * scale, 20 * scale, 16 * scale);
                        break;

                    case "ThuyTinh":
                    case "BangTam":
                        PointF[] crystal = {
                            new PointF(cx, fy - 28 * scale),
                            new PointF(cx + 24 * scale, fy),
                            new PointF(cx, fy + 24 * scale),
                            new PointF(cx - 24 * scale, fy)
                        };
                        g.FillPolygon(fb, crystal);
                        g.DrawPolygon(outline, crystal);
                        using (Pen lightPen = new Pen(fLight, 1.5f))
                            g.DrawLine(lightPen, cx, fy - 22 * scale, cx, fy + 18 * scale);
                        break;

                    default:
                        g.FillEllipse(fb, cx - 28 * scale, fy - 14 * scale, 28 * scale, 28 * scale);
                        g.FillEllipse(fb, cx, fy - 14 * scale, 28 * scale, 28 * scale);
                        g.FillEllipse(fb, cx - 14 * scale, fy - 26 * scale, 28 * scale, 28 * scale);
                        g.FillEllipse(fb, cx - 14 * scale, fy - 2 * scale, 28 * scale, 28 * scale);
                        g.DrawEllipse(outline, cx - 26 * scale, fy - 24 * scale, 52 * scale, 48 * scale);
                        g.FillEllipse(fLight, cx - 8 * scale, fy - 8 * scale, 16 * scale, 16 * scale);
                        break;
                }
            }

            bool potGrey = (eyeLevel >= 2);
            Color potBase = potGrey
                ? Color.FromArgb(98, 98, 102)
                : (p.PotType == "porcelain" ? Color.FromArgb(115, 132, 148)
                : (p.PotType == "stone" ? Color.FromArgb(56, 58, 64) : Color.FromArgb(162, 86, 48)));

            Color potShade = ControlPaint.Dark(potBase, 0.25f);
            Rectangle potBody = new Rectangle((int)(cx - 32 * scale), baseY, (int)(64 * scale), (int)(52 * scale));
            Rectangle potRim = new Rectangle((int)(cx - 38 * scale), baseY - (int)(10 * scale), (int)(76 * scale), (int)(12 * scale));

            using (LinearGradientBrush potBrush = new LinearGradientBrush(potBody, potBase, potShade, LinearGradientMode.Horizontal))
            using (SolidBrush rimBrush = new SolidBrush(potBase))
            using (Pen potBorder = new Pen(Color.Black, isMini ? 1.2f : 1.8f))
            {
                g.FillRectangle(potBrush, potBody);
                g.DrawRectangle(potBorder, potBody);
                g.FillRectangle(rimBrush, potRim);
                g.DrawRectangle(potBorder, potRim);
            }
        }

        private void DrawMiniPotOnShelf(Graphics g, int slotIdx, int w, int h)
        {
            if (slotIdx >= DailyShelfPlants.Count) return;
            SetupHighQualityGraphics(g);
            var p = DailyShelfPlants[slotIdx].Def;
            int eyeLevel = GetEffectiveEyeLevel(false);
            DrawDetailedPlant(g, p, w / 2, 62, eyeLevel, isMini: true);
        }

        private void PicCustomerWindow_Paint(object sender, PaintEventArgs e)
        {
            BeginPerfMeasure();
            Graphics g = e.Graphics;
            SetupHighQualityGraphics(g);
            int w = picCustomerWindow.Width, h = picCustomerWindow.Height;

            using (LinearGradientBrush skyBrush = new LinearGradientBrush(
                new Rectangle(0, 0, w, 290),
                Color.FromArgb(16, 20, 32),
                Color.FromArgb(38, 46, 66),
                LinearGradientMode.Vertical))
            {
                g.FillRectangle(skyBrush, 0, 0, w, 290);
            }

            using (SolidBrush moonHalo = new SolidBrush(Color.FromArgb(35, 220, 230, 245)))
            using (SolidBrush moonCore = new SolidBrush(Color.FromArgb(135, 235, 240, 245)))
            using (SolidBrush mistBand = new SolidBrush(Color.FromArgb(80, 72, 84, 102)))
            {
                g.FillEllipse(moonHalo, 42, 24, 58, 58);
                g.FillEllipse(moonCore, 52, 34, 38, 38);
                g.FillRectangle(mistBand, 0, 175, w, 115);
            }

            for (int x = w / 4; x < w; x += w / 4) g.DrawLine(GdiCache.WoodMullionPen, x, 0, x, 290);
            for (int y = 95; y < 290; y += 95) g.DrawLine(GdiCache.WoodMullionPen, 0, y, w, y);

            using (LinearGradientBrush sillBrush = new LinearGradientBrush(
                new Rectangle(0, 290, w, 80),
                Color.FromArgb(52, 32, 22),
                Color.FromArgb(30, 18, 12),
                LinearGradientMode.Vertical))
            {
                g.FillRectangle(sillBrush, 0, 290, w, 80);
            }
            g.DrawLine(GdiCache.SillEdgePen, 0, 290, w, 290);

            Rectangle coinBox = new Rectangle(w - 135, h - 42, 122, 30);
            g.FillRectangle(GdiCache.BgDark26, coinBox);
            g.DrawRectangle(GdiCache.CoinBoxPen, coinBox);
            g.DrawString($"XU: {coins}", GdiCache.Consolas11Bold, Brushes.Gold, coinBox.X + 14, coinBox.Y + 6);

            if (currentPhase == DayPhase.PrepTime)
            {
                g.DrawString($"Cửa tiệm chưa mở đón khách... ({DailyCustomers.Count} vị khách sẽ ghé đêm nay)", GdiCache.Consolas95Italic, Brushes.LightSteelBlue, 95, 145);
                EndPerfMeasure();
                return;
            }

            if (currentPhase == DayPhase.MerchantEvening)
            {
                int mx = 165;
                using (SolidBrush cloakB = new SolidBrush(Color.FromArgb(68, 44, 78)))
                using (SolidBrush skinB = new SolidBrush(Color.FromArgb(202, 172, 144)))
                using (SolidBrush hoodB = new SolidBrush(Color.FromArgb(42, 28, 52)))
                using (Pen trimP = new Pen(Color.FromArgb(165, 125, 65), 2))
                {
                    g.FillPolygon(cloakB, new Point[] {
                        new Point(mx - 54, 290), new Point(mx - 42, 155), new Point(mx + 42, 155), new Point(mx + 54, 290)
                    });
                    g.DrawLine(trimP, mx, 158, mx, 290);
                    g.FillEllipse(skinB, mx - 24, 92, 48, 62);
                    g.FillPolygon(hoodB, new Point[] { new Point(mx - 44, 98), new Point(mx + 44, 98), new Point(mx, 44) });
                }
                g.FillEllipse(Brushes.Gold, mx - 13, 118, 7, 7);
                g.FillEllipse(Brushes.Gold, mx + 6, 118, 7, 7);

                g.DrawString("[Bấm vào người để xem hàng]", GdiCache.Consolas8Regular, Brushes.Gold, mx - 78, 302);

                Rectangle mSpeech = new Rectangle(245, 32, 292, 150);
                g.FillRectangle(GdiCache.MerchantSpeechFill, mSpeech);
                g.DrawRectangle(GdiCache.CoinBoxPen, mSpeech);
                g.DrawString($"Lão Thương Nhân\n{merchantDialogue}", GdiCache.Segoe9Bold, Brushes.Black, new RectangleF(253, 38, 278, 138));
                EndPerfMeasure();
                return;
            }

            if (customerIndex >= DailyCustomers.Count)
            {
                EndPerfMeasure();
                return;
            }
            var cust = DailyCustomers[customerIndex];

            int cx = 185;
            using (SolidBrush coatB = new SolidBrush(cust.CoatColor))
            using (SolidBrush scarfB = new SolidBrush(Color.FromArgb(225, 215, 195)))
            using (SolidBrush skinB = new SolidBrush(Color.FromArgb(214, 184, 158)))
            using (SolidBrush hairB = new SolidBrush(Color.FromArgb(58, 60, 70)))
            {
                g.FillPolygon(coatB, new Point[] {
                    new Point(cx - 48, 290), new Point(cx - 40, 165), new Point(cx + 40, 165), new Point(cx + 48, 290)
                });
                g.FillPolygon(scarfB, new Point[] {
                    new Point(cx - 14, 165), new Point(cx + 14, 165), new Point(cx, 195)
                });
                g.FillEllipse(skinB, cx - 25, 94, 50, 68);
                g.FillEllipse(hairB, cx - 28, 84, 56, 28);
            }
            g.FillEllipse(Brushes.Black, cx - 14, 120, 7, 7);
            g.FillEllipse(Brushes.Black, cx + 7, 120, 7, 7);
            g.FillEllipse(Brushes.White, cx - 12, 121, 2, 2);
            g.FillEllipse(Brushes.White, cx + 9, 121, 2, 2);

            g.DrawString("[Bấm vào khách để quan sát]", GdiCache.Consolas8Regular, Brushes.LightSteelBlue, cx - 78, 302);

            string displaySpeech = cust.IsDialogueRestored
                ? cust.RestoredChimeDialogue
                : (cust.IsDialogueCorrupted ? cust.CorruptedDialogue : cust.FullDialogue);

            Rectangle speechRect = new Rectangle(265, 36, 272, 130);
            g.FillRectangle(GdiCache.SpeechFill, speechRect);
            g.DrawRectangle(GdiCache.ClothBorderPen, speechRect);
            g.FillPolygon(GdiCache.SpeechFill, new Point[] { new Point(265, 95), new Point(242, 112), new Point(265, 115) });
            g.DrawString($"{cust.Name}\n{displaySpeech}", GdiCache.Segoe9Bold, Brushes.Black, new RectangleF(273, 42, 258, 118));

            if (currentPhase == DayPhase.Testing5Sec)
            {
                if (testDelayCounter > 0)
                {
                    using (SolidBrush fadeBrush = new SolidBrush(Color.FromArgb(165, 220, 225, 235)))
                        g.FillRectangle(fadeBrush, 0, 0, w, h);
                    g.DrawString($"Khách đang thử hoa... ({testDelayCounter}s)", GdiCache.Consolas13Bold, Brushes.Black, 145, 250);
                }
                else if (!pendingAnswerCorrect)
                {
                    using (SolidBrush blackout = new SolidBrush(Color.FromArgb(240, 8, 8, 10)))
                        g.FillRectangle(blackout, 0, 0, w, h);
                    g.DrawString("NGHI THỨC PHẢN TÁC DỤNG!", GdiCache.Consolas14Bold, Brushes.Crimson, 145, 165);
                }
            }
            EndPerfMeasure();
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
            if (currentPhase == DayPhase.MerchantEvening && merchantFigureRect.Contains(e.Location))
            {
                OpenMerchantShopWindow();
                return;
            }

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

        private void PicBookCanvas_Paint(object sender, PaintEventArgs e)
        {
            BeginPerfMeasure();
            Graphics g = e.Graphics;
            SetupHighQualityGraphics(g);
            int w = picBookCanvas.Width, h = picBookCanvas.Height;
            g.Clear(Color.FromArgb(34, 24, 18));
            tocHitboxes.Clear();
            deskLetterHitboxes.Clear();

            if (!isBookOpen)
            {
                g.DrawString("THƯ ĐÃ NHẬN TRÊN BÀN:", GdiCache.Consolas9Bold, Brushes.Wheat, 18, 16);
                if (DeskLetters.Count == 0)
                {
                    g.DrawString("(Chưa có lá thư nào trên bàn)", GdiCache.Segoe85Italic, Brushes.Tan, 18, 42);
                }
                else
                {
                    for (int i = 0; i < DeskLetters.Count; i++)
                    {
                        var let = DeskLetters[i];
                        Rectangle letRect = new Rectangle(18, 42 + i * 56, 285, 46);
                        deskLetterHitboxes.Add((letRect, let));

                        g.FillRectangle(GdiCache.Parchment226, letRect);
                        g.DrawRectangle(GdiCache.BookFramePen, letRect);
                        g.DrawString(let.ShortLabel, GdiCache.Consolas95Bold, Brushes.DarkRed, letRect.X + 10, letRect.Y + 6);
                        g.DrawString("[Bấm để đọc lại]", GdiCache.Segoe8Italic, GdiCache.InkDark, letRect.X + 10, letRect.Y + 25);
                    }
                }

                Rectangle closedCover = new Rectangle(w / 2, 12, w / 2 - 20, h - 24);
                using (SolidBrush spineB = new SolidBrush(Color.FromArgb(38, 22, 16)))
                using (SolidBrush coverB = new SolidBrush(Color.FromArgb(62, 36, 26)))
                using (Pen goldOuter = new Pen(Color.FromArgb(190, 150, 80), 4))
                using (Pen goldInner = new Pen(Color.FromArgb(130, 95, 50), 2))
                {
                    g.FillRectangle(spineB, closedCover.X - 14, closedCover.Y, 14, closedCover.Height);
                    g.FillRectangle(coverB, closedCover);
                    g.DrawRectangle(goldOuter, closedCover);
                    g.DrawRectangle(goldInner, closedCover.X + 10, closedCover.Y + 10, closedCover.Width - 20, closedCover.Height - 20);
                }

                g.DrawString("DƯỢC ĐIỂN\nBỜ QUÊN LÃNG", GdiCache.Consolas145Bold, Brushes.Gold, closedCover.X + 42, 62);
                g.DrawString("[Bấm vào bìa sách để mở]", GdiCache.Segoe95Italic, Brushes.Wheat, closedCover.X + 58, 178);
                EndPerfMeasure();
                return;
            }

            Rectangle leftPage = new Rectangle(12, 8, w / 2 - 14, h - 42);
            Rectangle rightPage = new Rectangle(w / 2 + 2, 8, w / 2 - 14, h - 42);

            g.FillRectangle(GdiCache.Parchment232, leftPage);
            g.FillRectangle(GdiCache.Parchment226, rightPage);
            g.DrawRectangle(GdiCache.BookFramePen, leftPage);
            g.DrawRectangle(GdiCache.BookFramePen, rightPage);

            if (bookSpread == 0)
            {
                g.DrawString("MỤC LỤC THẢO MỘC NGHI LỄ", GdiCache.Consolas10Bold, Brushes.SaddleBrown, leftPage.X + 14, 14);
                g.DrawLine(Pens.SaddleBrown, leftPage.X + 12, 34, leftPage.Right - 12, 34);

                for (int i = 0; i < AllEncyclopediaPlants.Count; i++)
                {
                    int targetSpread = (i / 2) + 1;
                    int pageNum = i + 1;
                    int colX = (i < 6) ? leftPage.X + 10 : leftPage.X + 166;
                    int rowY = 42 + (i % 6) * 30;
                    Rectangle r = new Rectangle(colX, rowY, 148, 25);
                    tocHitboxes.Add((r, targetSpread));

                    g.FillRectangle(GdiCache.Parchment218, r);
                    g.DrawRectangle(Pens.Tan, r);
                    string mark = AllEncyclopediaPlants[i].IsTextCorrupted ? " [!]" : "";
                    g.DrawString($"{i + 1}.{AllEncyclopediaPlants[i].Name.Replace("Hoa ", "")}{mark}", GdiCache.Segoe8Bold, AllEncyclopediaPlants[i].IsTextCorrupted ? Brushes.DarkRed : Brushes.Black, colX + 4, rowY + 4);
                    g.DrawString($"Tr.{pageNum}", GdiCache.Consolas75Regular, Brushes.SaddleBrown, r.Right - 32, rowY + 5);
                }

                int rx = rightPage.X + 14;
                g.DrawString("PHỤ LỤC GHI CHÚ TAY", GdiCache.Consolas10Bold, Brushes.SaddleBrown, rx, 14);
                g.DrawLine(Pens.SaddleBrown, rx, 34, rightPage.Right - 12, 34);

                Rectangle noteTocBox = new Rectangle(rx, 52, rightPage.Width - 28, 68);
                tocHitboxes.Add((noteTocBox, 7));
                g.FillRectangle(GdiCache.Parchment212, noteTocBox);
                g.DrawRectangle(new Pen(Color.DarkSlateBlue, 2), noteTocBox);
                g.DrawString("Lề Sổ Bút Lông Ngỗng (Tr.13–14)", GdiCache.Consolas95Bold, Brushes.DarkBlue, rx + 8, 62);
                g.DrawString($"Đã chép {PermanentQuillNotes.Count} dòng vĩnh viễn.", GdiCache.Segoe85Regular, Brushes.Black, rx + 8, 86);
                EndPerfMeasure();
                return;
            }

            if (bookSpread >= 1 && bookSpread <= 6)
            {
                int leftPlantIdx = (bookSpread - 1) * 2;
                int rightPlantIdx = leftPlantIdx + 1;

                DrawFullSinglePlantPage(g, AllEncyclopediaPlants[leftPlantIdx], leftPage, leftPlantIdx + 1);
                DrawFullSinglePlantPage(g, AllEncyclopediaPlants[rightPlantIdx], rightPage, rightPlantIdx + 1);
                EndPerfMeasure();
                return;
            }

            if (bookSpread == 7)
            {
                g.DrawString("LỀ SỔ GHI CHÚ BÚT LÔNG NGỖNG", GdiCache.Consolas95Bold, Brushes.DarkBlue, leftPage.X + 12, 14);
                g.DrawLine(Pens.DarkBlue, leftPage.X + 12, 34, leftPage.Right - 12, 34);

                string leftNotes = PermanentQuillNotes.Count == 0
                    ? "(Trang trống — dùng Bút Lông Ngỗng để chép ghi chú vĩnh viễn)"
                    : string.Join("\n\n", PermanentQuillNotes.Take(4));
                g.DrawString(leftNotes, GdiCache.Segoe88Bold, Brushes.DarkBlue, new RectangleF(leftPage.X + 12, 42, leftPage.Width - 24, leftPage.Height - 65));
                g.DrawString("Trang 13", GdiCache.Consolas8Regular, Brushes.SaddleBrown, leftPage.Right - 65, leftPage.Bottom - 18);

                int rx = rightPage.X + 12;
                g.DrawString("LỀ GHI CHÚ TIẾP THEO", GdiCache.Consolas95Bold, Brushes.DarkBlue, rx, 14);
                g.DrawLine(Pens.DarkBlue, rx, 34, rightPage.Right - 12, 34);

                if (PermanentQuillNotes.Count > 4)
                {
                    string rightNotes = string.Join("\n\n", PermanentQuillNotes.Skip(4));
                    g.DrawString(rightNotes, GdiCache.Segoe88Bold, Brushes.DarkBlue, new RectangleF(rx, 42, rightPage.Width - 24, rightPage.Height - 65));
                }
                g.DrawString("Trang 14", GdiCache.Consolas8Regular, Brushes.SaddleBrown, rightPage.Right - 65, rightPage.Bottom - 18);
            }
            EndPerfMeasure();
        }

        private void DrawFullSinglePlantPage(Graphics g, PlantDef p, Rectangle pageRect, int pageNumber)
        {
            int x = pageRect.X + 12;
            int w = pageRect.Width - 24;

            g.DrawString($"{pageNumber:D2}. {p.Name.ToUpper()}", GdiCache.Consolas105Bold, Brushes.DarkRed, x, 14);
            g.DrawLine(GdiCache.DividerGold15, x, 34, pageRect.Right - 12, 34);

            if (p.IsTextCorrupted)
            {
                g.DrawString("CÔNG DỤNG:\n████████████████████████", GdiCache.Segoe88Bold, Brushes.Black, new RectangleF(x, 42, w, 45));
                g.FillRectangle(Brushes.Black, x, 95, w, 105);
                g.DrawString("VẾT MỰC ĐEN ĂN MÒN CHỮ!", GdiCache.Consolas85Bold, Brushes.White, new RectangleF(x + 10, 125, w - 20, 40));
            }
            else if (debuffLangVisual)
            {
                g.DrawString("C~ng d#ng: ??? ??? (Mặt chữ đang nhòe đi do Thuế Ngôn Ngữ...)", GdiCache.Segoe85Italic, Brushes.DimGray, new RectangleF(x, 45, w, 140));
            }
            else
            {
                g.DrawString($"Công dụng: {p.Purpose}", GdiCache.Segoe86Bold, Brushes.Black, new RectangleF(x, 40, w, 40));
                g.DrawLine(Pens.Tan, x, 82, pageRect.Right - 12, 82);

                string details =
                    $"[Xem] {p.LookDesc}\n\n" +
                    $"[Ngửi] {p.SmellDesc}\n\n" +
                    $"[Nghe] {p.SoundDesc}\n\n" +
                    $"[Chạm] {p.TouchDesc}";
                g.DrawString(details, GdiCache.Segoe81Regular, GdiCache.InkDark, new RectangleF(x, 88, w, 128));
            }

            g.DrawString($"Trang {pageNumber}/14", GdiCache.Consolas8Regular, Brushes.SaddleBrown, pageRect.Right - 72, pageRect.Bottom - 18);
        }

        private void PicBookCanvas_MouseClick(object sender, MouseEventArgs e)
        {
            if (!isBookOpen)
            {
                foreach (var hit in deskLetterHitboxes)
                {
                    if (hit.Rect.Contains(e.Location))
                    {
                        MessageBox.Show(hit.Letter.Content, hit.Letter.Title);
                        return;
                    }
                }

                if (e.X >= picBookCanvas.Width / 2)
                {
                    isBookOpen = true;
                    bookSpread = 0;
                    UpdateBookButtons();
                    picBookCanvas.Invalidate();
                    UpdateLiveDebugInfo();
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
                        UpdateLiveDebugInfo();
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

        private void PicPlayerCard_Paint(object sender, PaintEventArgs e)
        {
            BeginPerfMeasure();
            Graphics g = e.Graphics;
            SetupHighQualityGraphics(g);
            g.Clear(Color.FromArgb(26, 22, 28));

            g.DrawString("GƯƠNG SOI", GdiCache.Consolas105Bold, Brushes.Wheat, 88, 10);

            Rectangle portraitRect = new Rectangle(24, 38, 206, 223);
            Color bgMirror = Color.FromArgb(182, 186, 184);
            using (LinearGradientBrush mirrorGrad = new LinearGradientBrush(portraitRect, Color.FromArgb(196, 200, 198), Color.FromArgb(162, 166, 164), LinearGradientMode.ForwardDiagonal))
                g.FillRectangle(mirrorGrad, portraitRect);

            using (Pen glareWide = new Pen(Color.FromArgb(75, 255, 255, 255), 14))
            using (Pen glareThin = new Pen(Color.FromArgb(45, 255, 255, 255), 6))
            {
                g.DrawLine(glareWide, 45, 50, 115, 130);
                g.DrawLine(glareThin, 68, 48, 138, 128);
            }

            if (dailyMistakes < 3)
            {
                using (SolidBrush robeB = new SolidBrush(Color.FromArgb(46, 42, 54)))
                using (SolidBrush collarB = new SolidBrush(Color.FromArgb(220, 212, 196)))
                using (SolidBrush mirrorMaskB = new SolidBrush(bgMirror))
                using (SolidBrush faceB = new SolidBrush(Color.FromArgb(228, 198, 172)))
                using (SolidBrush hairB = new SolidBrush(Color.FromArgb(32, 28, 30)))
                {
                    g.FillPolygon(robeB, new Point[] {
                        new Point(64, 261), new Point(76, 166), new Point(178, 166), new Point(190, 261)
                    });
                    g.FillPolygon(collarB, new Point[] {
                        new Point(110, 166), new Point(144, 166), new Point(127, 196)
                    });

                    if (dailyMistakes >= 1)
                    {
                        g.FillRectangle(mirrorMaskB, 68, 165, 32, 48);
                        g.FillRectangle(mirrorMaskB, 152, 195, 34, 66);
                    }

                    g.FillEllipse(faceB, 92, 82, 70, 84);
                    g.FillEllipse(hairB, 86, 66, 82, 34);

                    Color pupilColor = eyeDebuffLevel == 0 ? Color.Black
                        : (eyeDebuffLevel == 1 ? Color.FromArgb(135, 135, 140)
                        : (eyeDebuffLevel == 2 ? Color.FromArgb(215, 215, 220)
                        : Color.White));

                    using (SolidBrush eyeBrush = new SolidBrush(pupilColor))
                    using (Pen mouthPen = new Pen(Color.FromArgb(80, 50, 45), 2))
                    {
                        if (dailyMistakes == 0)
                        {
                            g.FillEllipse(eyeBrush, 105, 115, 9, 9);
                            g.FillEllipse(eyeBrush, 139, 115, 9, 9);
                            if (eyeDebuffLevel >= 2)
                            {
                                g.DrawEllipse(Pens.DimGray, 105, 115, 9, 9);
                                g.DrawEllipse(Pens.DimGray, 139, 115, 9, 9);
                            }
                            g.DrawLine(mouthPen, 118, 145, 136, 145);
                        }
                        else if (dailyMistakes == 1)
                        {
                            g.FillEllipse(eyeBrush, 105, 115, 9, 9);
                            g.FillEllipse(eyeBrush, 139, 115, 9, 9);
                            if (eyeDebuffLevel >= 2)
                            {
                                g.DrawEllipse(Pens.DimGray, 105, 115, 9, 9);
                                g.DrawEllipse(Pens.DimGray, 139, 115, 9, 9);
                            }
                            g.FillRectangle(mirrorMaskB, 92, 136, 70, 30);
                            g.FillRectangle(mirrorMaskB, 135, 66, 34, 22);
                        }
                        else if (dailyMistakes == 2)
                        {
                            g.FillRectangle(mirrorMaskB, 124, 66, 46, 100);
                            g.FillRectangle(mirrorMaskB, 92, 134, 36, 32);
                            Color leftEyeSingle = eyeDebuffLevel == 0 ? Color.FromArgb(90, 85, 85) : pupilColor;
                            using (SolidBrush singleEyeB = new SolidBrush(leftEyeSingle))
                                g.FillEllipse(singleEyeB, 105, 115, 8, 8);
                        }
                    }
                }
            }
            else
            {
                g.DrawString("...", GdiCache.Consolas14Italic, Brushes.DimGray, 112, 138);
            }

            g.DrawRectangle(GdiCache.MirrorFramePen, portraitRect);

            var fixedSlots = new (string Label, bool IsActive)[]
            {
                ("MẮT", eyeDebuffLevel > 0),
                ("TAI", debuffNoSound),
                ("MŨI", debuffNoSmell),
                ("TAY", debuffNoTouch)
            };

            using (SolidBrush activeSlotB = new SolidBrush(Color.FromArgb(195, 38, 48)))
            using (SolidBrush idleSlotB = new SolidBrush(Color.FromArgb(38, 34, 42)))
            using (Pen activeBorder = new Pen(Color.White, 2))
            using (Pen idleBorder = new Pen(Color.DimGray, 2))
            {
                for (int i = 0; i < 4; i++)
                {
                    Rectangle slotR = new Rectangle(248, 40 + i * 56, 46, 46);
                    bool active = fixedSlots[i].IsActive;
                    g.FillRectangle(active ? activeSlotB : idleSlotB, slotR);
                    g.DrawRectangle(active ? activeBorder : idleBorder, slotR);

                    if (active)
                    {
                        g.DrawString(fixedSlots[i].Label, GdiCache.Consolas9Bold, Brushes.White, slotR.X + 8, slotR.Y + 15);
                    }
                }
            }
            EndPerfMeasure();
        }

        private void PicPlayerCard_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.X >= 24 && e.X <= 230)
            {
                string selfStatus = dailyMistakes == 0 ? "Nhân dạng rõ nét trong gương."
                    : (dailyMistakes == 1 ? "Đường nét khuôn mặt bắt đầu bị ăn mòn biến mất..."
                    : "Hơn nửa khuôn mặt đã bị xóa rỗng — sắp đánh mất chính mình!");
                if (eyeDebuffLevel > 0)
                    selfStatus += $" (Đôi mắt đang trắng dần do mất thị giác nấc {eyeDebuffLevel}/3)";
                mainToolTip.SetToolTip(picPlayerCard, selfStatus);
            }
            else if (e.X >= 248 && e.X <= 294)
            {
                int slotIdx = (e.Y - 40) / 56;
                if (slotIdx == 0)
                {
                    string eyeTip = eyeDebuffLevel == 0 ? "Ô Thị Giác (Mắt): Đang bình thường."
                        : (eyeDebuffLevel == 1 ? "Mắt (Nấc 1/3): Mất màu sắc của hoa và lá."
                        : (eyeDebuffLevel == 2 ? "Mắt (Nấc 2/3): Mất cả màu hoa lẫn màu chậu."
                        : "Mắt (Nấc 3/3): Sương nhiễu che khuất hoàn toàn hình dáng cây."));
                    mainToolTip.SetToolTip(picPlayerCard, eyeTip);
                }
                else if (slotIdx == 1)
                    mainToolTip.SetToolTip(picPlayerCard, debuffNoSound ? "Tai: Đang bị ù tai, nút [Nghe] bị khóa." : "Ô Thính Giác (Tai): Đang bình thường.");
                else if (slotIdx == 2)
                    mainToolTip.SetToolTip(picPlayerCard, debuffNoSmell ? "Mũi: Mất khứu giác, nút [Ngửi] bị khóa." : "Ô Khứu Giác (Mũi): Đang bình thường.");
                else if (slotIdx == 3)
                    mainToolTip.SetToolTip(picPlayerCard, debuffNoTouch ? "Tay: Tê liệt xúc giác, nút [Chạm] bị khóa." : "Ô Xúc Giác (Tay): Đang bình thường.");
            }
        }
    }
}