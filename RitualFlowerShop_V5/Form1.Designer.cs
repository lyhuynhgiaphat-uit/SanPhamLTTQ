using RitualFlowerShop_V5;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace RitualFlowerShop_V5
{
    partial class Form1
    {
        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int wMsg, bool wParam, int lParam);
        [DllImport("user32.dll")]
        private static extern int GetScrollPos(IntPtr hWnd, int nBar);
        [DllImport("user32.dll")]
        private static extern int SetScrollPos(IntPtr hWnd, int nBar, int nPos, bool bRedraw);

        private const int WM_SETREDRAW = 0x000B;
        private const int WM_VSCROLL = 0x0115;
        private const int SB_VERT = 1;
        private const int SB_THUMBPOSITION = 4;

        private System.ComponentModel.IContainer components = null;

        private GameBox picWorkbench;
        private GameBox picCustomerWindow;
        private GameBox picBookCanvas;
        private GameBox picPlayerCard;

        private List<Button> shelfSlotButtons = new List<Button>();
        private List<GameButton> itemSlotButtons = new List<GameButton>();

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                uiMainTimer?.Stop();
                uiMainTimer?.Dispose();
                mainToolTip?.Dispose();
                components?.Dispose();
                SpriteManager.DisposeAll();
                SoundManager.DisposeAll();
            }
            base.Dispose(disposing);
        }

        private GameButton CreateSideToolBtn(string text, Point loc, int size, Action onClick)
        {
            GameButton b = new GameButton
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

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (pnlStartScreen != null && pnlStartScreen.Visible) return;

            if (e.KeyCode == Keys.Escape)
            {
                if (pnlSettingsOverlay.Visible)
                {
                    pnlSettingsOverlay.Visible = false;
                    if (isSessionActive && currentPhase != DayPhase.MerchantEvening) uiMainTimer.Start();
                }
                else OpenSettingsMenu();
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
                    UpdateLiveDebugInfo(force: true);
                    pnlLiveDebugPanel.BringToFront();
                }
            }
        }

        private void PnlStartScreen_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            SetupHighQualityGraphics(g);

            if (SpriteManager.TryGetBackground("sprt_bgMainMenu", out Image menuBg) && menuBg != null)
            {
                SpriteManager.DrawPixelImage(g, menuBg, new Rectangle(0, 0, pnlStartScreen.Width, pnlStartScreen.Height));

                using (var dim = new SolidBrush(Color.FromArgb(90, 10, 8, 12)))
                    g.FillRectangle(dim, 0, 0, pnlStartScreen.Width, pnlStartScreen.Height);
            }
            else
            {
                using (LinearGradientBrush bgBrush = new LinearGradientBrush(
                    new Rectangle(0, 0, 1280, 765),
                    Color.FromArgb(14, 12, 18),
                    Color.FromArgb(28, 20, 26),
                    LinearGradientMode.Vertical))
                {
                    g.FillRectangle(bgBrush, 0, 0, 1280, 765);
                }
            }

            using (GraphicsPath glowPath = new GraphicsPath())
            {
                glowPath.AddEllipse(330, 30, 620, 360);
                using (PathGradientBrush pgb = new PathGradientBrush(glowPath))
                {
                    pgb.CenterColor = Color.FromArgb(46, 215, 165, 85);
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

            string sub = "Ba Đêm Giữ Nến Bên Bờ Quên Lãng";
            SizeF szSub = g.MeasureString(sub, GdiCache.SubItalic115);
            g.DrawString(sub, GdiCache.SubItalic115, Brushes.Wheat, (1264 - szSub.Width) / 2f, 166);
        }

        private void ShowStartScreen()
        {
            isSessionActive = false;
            uiMainTimer.Stop();
            pnlSettingsOverlay.Visible = false;
            pnlSaveSelectBox.Visible = false;

            int latest = SaveManager.FindLatestSaveSlot();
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
                Text = "CHỌN Ô LƯU TRỮ V5 (AUTO-SAVE TỰ ĐỘNG)",
                Location = new Point(22, 14),
                AutoSize = true,
                ForeColor = Color.Gold,
                Font = GdiCache.Consolas105Bold
            };
            pnlSaveSelectBox.Controls.Add(lblHeader);

            for (int slot = 1; slot <= 3; slot++)
            {
                int currentSlot = slot;
                string filePath = SaveManager.GetSaveFilePath(currentSlot);
                bool hasSave = File.Exists(filePath);
                string summary = hasSave ? SaveManager.ReadSaveSummary(filePath, MAX_DEMO_DAYS) : "(Ô trống — Chưa có dữ liệu lưu)";

                Panel card = new Panel
                {
                    Location = new Point(22, 48 + (slot - 1) * 90),
                    Size = new Size(534, 80),
                    BackColor = Color.FromArgb(38, 30, 36),
                    BorderStyle = BorderStyle.FixedSingle
                };

                Label lblSlotInfo = new Label
                {
                    Text = $"V5 SLOT #{currentSlot}\n{summary}",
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
                        var confirm = MessageBox.Show($"Ghi đè hành trình mới lên V5 Slot #{currentSlot}?", "Xác Nhận Chơi Mới", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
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
                Text = "CÀI ĐẶT & HỆ THỐNG (V5)",
                Location = new Point(82, 16),
                AutoSize = true,
                ForeColor = Color.Gold,
                Font = GdiCache.Consolas115Bold
            };

            Button btnResume = CreateSettingsBtn("TIẾP TỤC CHƠI (RESUME)", 56, Color.FromArgb(48, 90, 62), () =>
            {
                pnlSettingsOverlay.Visible = false;
                if (isSessionActive && currentPhase != DayPhase.MerchantEvening) uiMainTimer.Start();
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
                AutoSaveGame($"Đã lưu thủ công vào V5 Slot #{activeSaveSlot}");
                MessageBox.Show($"Đã lưu tiến độ Ngày {currentDay} vào V5 Slot #{activeSaveSlot}!", "Lưu Thành Công");
            });

            Button btnBackToMenu = CreateSettingsBtn("VỀ MÀN HÌNH CHÍNH (BACK TO MENU)", 212, Color.FromArgb(70, 52, 76), () =>
            {
                AutoSaveGame($"Auto-save V5 Slot #{activeSaveSlot}");
                ShowStartScreen();
            });

            Button btnExitGame = CreateSettingsBtn("THOÁT GAME (EXIT)", 264, Color.FromArgb(102, 40, 40), () =>
            {
                AutoSaveGame($"Auto-save V5 Slot #{activeSaveSlot}");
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

        private void PnlTopStatus_Paint(object sender, PaintEventArgs e)
        {
            BeginPerfMeasure();
            Graphics g = e.Graphics;
            SetupHighQualityGraphics(g);

            string centerPhaseText = currentPhase == DayPhase.PrepTime
                ? $"NGÀY {currentDay}/{MAX_DEMO_DAYS} (V5)   |   CHUẨN BỊ: {timeLeft / 60:D2}:{timeLeft % 60:D2}"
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

        private void PopulateAdminAndDebugControls()
        {
            Label lblAdm = new Label { Text = "ADMIN PANEL V5 (F11)", ForeColor = Color.Cyan, Font = GdiCache.Consolas10Bold, Location = new Point(10, 10), AutoSize = true };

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
                UpdateLiveDebugInfo(force: true);
            };

            Button bEyeStep = new Button { Text = "Tăng +1 nấc giảm thị giác (Mắt 0->2)", Location = new Point(10, 145), Size = new Size(315, 28), BackColor = Color.Indigo, ForeColor = Color.White };
            bEyeStep.Click += (s, e) =>
            {
                eyeDebuffLevel = (eyeDebuffLevel + 1) % 3;
                RefreshShelfSlotTexts();
                picPlayerCard.Invalidate();
                picWorkbench.Invalidate();
                UpdateLiveDebugInfo(force: true);
            };

            Button bTime = new Button { Text = "+60 giây đồng hồ", Location = new Point(10, 180), Size = new Size(315, 28), BackColor = Color.DarkGoldenrod, ForeColor = Color.White };
            bTime.Click += (s, e) => { timeLeft += 60; pnlTopStatus.Invalidate(); UpdateLiveDebugInfo(force: true); };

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
                UpdateLiveDebugInfo(force: true);
            };

            pnlAdminPanel.Controls.AddRange(new Control[] { lblAdm, bReveal, bShopNow, bItems, bEyeStep, bTime, bClear });

            Label lblDbgHeader = new Label { Text = "TELEMETRY & RUNTIME DEBUGGER V5 (F12)", ForeColor = Color.LimeGreen, Font = GdiCache.Consolas95Bold, Location = new Point(10, 8), AutoSize = true };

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
                UpdateLiveDebugInfo(force: true);
            };

            pnlLiveDebugPanel.Controls.AddRange(new Control[] { lblDbgHeader, btnCopyTelemetry, btnForceGc, txtLiveDebugConsole });
        }

        private void UpdateLiveDebugInfo(bool force = false)
        {
            if (pnlLiveDebugPanel == null || !pnlLiveDebugPanel.Visible) return;
            if (isUserScrollingDebug && !force) return;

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

            string newContent =
                $"=== [1] HIỆU SUẤT & BỘ NHỚ (PERFORMANCE V5) ===\r\n" +
                $"• Render Speed : {lastFrameMs:F2} ms/paint | {currentPaintsPerSec:F1} paints/s (Total: {totalPaintCalls})\r\n" +
                $"• Memory (RAM) : WorkingSet = {workingSetMb:F1} MB | Managed Heap = {managedMb:F2} MB\r\n" +
                $"• GC Collections: Gen0={GC.CollectionCount(0)} | Gen1={GC.CollectionCount(1)} | Gen2={GC.CollectionCount(2)}\r\n\r\n" +
                $"=== [2] TRẠNG THÁI VÒNG LẶP & LƯU TRỮ ===\r\n" +
                $"• Save Slot    : V5 Slot #{activeSaveSlot} ({Path.GetFileName(SaveManager.GetSaveFilePath(activeSaveSlot))})\r\n" +
                $"• Phase / Ngày : {currentPhase} | Ngày {currentDay}/{MAX_DEMO_DAYS} | Timer: {timeLeft}s (Test5s: {testDelayCounter}s)\r\n" +
                $"• Kinh tế / Sai: Coins = {coins} Xu | Phục vụ = {totalCustomersServed} | Sai = {dailyMistakes}/{MAX_DAILY_MISTAKES}\r\n" +
                $"• UI Overlays  : ShelfOpen={isShelfOpen} | BookOpen={isBookOpen} (Spread={bookSpread}) | ShopOpen={isMerchantShopOpen}\r\n" +
                $"• Bàn làm việc : {tablePlant}\r\n" +
                $"• Khách hiện tại: {activeCustStr}\r\n\r\n" +
                $"=== [3] THUẾ NHẬN THỨC & BOOST TẠM THỜI ===\r\n" +
                $"• Thị giác (Mắt): RawLevel={eyeDebuffLevel}/2 | Effective(Bàn)={GetEffectiveEyeLevel(true)}/2 | Effective(Tủ)={GetEffectiveEyeLevel(false)}/2\r\n" +
                $"• Giác quan khác: ÙTai={debuffNoSound} | MấtMũi={debuffNoSmell} | TêTay={debuffNoTouch} | NhòeSách={debuffLangVisual} | PhaiMàu={dimColorPenalty}\r\n" +
                $"• Thứ tự Mũi/Tai: {(smellSoundDebuffOrder.Count > 0 ? string.Join(" -> ", smellSoundDebuffOrder) : "Trống")}\r\n" +
                $"• Boost hiện tại: Prism={tempPrismBoost} | Smell={tempSmellBoost} | Sound={tempSoundBoost} | Oil={tempOilBoost}\r\n" +
                $"• Trang sách đen: {corruptedStr} | Ghi chú Bút Lông: {PermanentQuillNotes.Count} dòng\r\n\r\n" +
                $"=== [4] 8 CHẬU TRONG TỦ KÍNH HÔM NAY ===\r\n{shelfLines}\r\n" +
                $"=== [5] HÀNG ĐỢI KHÁCH HÀNG ({DailyCustomers.Count} KHÁCH) ===\r\n{queueLines}\r\n" +
                $"=== [6] KHO VẬT PHẨM HỖ TRỢ ===\r\n{itemLines}";

            if (newContent == lastDebugSnapshot) return;
            lastDebugSnapshot = newContent;

            int savedScroll = GetScrollPos(txtLiveDebugConsole.Handle, SB_VERT);
            SendMessage(txtLiveDebugConsole.Handle, WM_SETREDRAW, false, 0);
            try
            {
                txtLiveDebugConsole.Text = newContent;
                SetScrollPos(txtLiveDebugConsole.Handle, SB_VERT, savedScroll, true);
                SendMessage(txtLiveDebugConsole.Handle, WM_VSCROLL, false, SB_THUMBPOSITION + (savedScroll << 16));
            }
            finally
            {
                SendMessage(txtLiveDebugConsole.Handle, WM_SETREDRAW, true, 0);
                txtLiveDebugConsole.Invalidate();
            }
        }
    }
}