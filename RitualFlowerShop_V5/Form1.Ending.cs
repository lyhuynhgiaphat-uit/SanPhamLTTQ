using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace RitualFlowerShop_V5
{
    partial class Form1
    {
        private const int SECRET_ENDING_COIN_THRESHOLD = 120;

        private Panel pnlEndingOverlay;
        private Panel pnlEndingCard;
        private Label lblEndingTitle;
        private Label lblEndingDesc;
        private Label lblEndingStats;
        private Button btnEndingNext;
        private Button btnEndingReplay;
        private Button btnEndingExit;
        private Image currentEndingBg = null;

        private Panel pnlGameOverOverlay;
        private Panel pnlGameOverCard;
        private Label lblGameOverTitle;
        private Label lblGameOverReason;
        private Label lblGameOverLore;
        private Button btnGameOverRetry;
        private Button btnGameOverMenu;

        private Panel pnlDay3KeyShopPanel;
        private Label lblDay3KeyShopTitle;
        private Label lblDay3KeyShopInfo;
        private Button btnBuyShopKey;
        private Button btnDeclineShopKey;
        private Button btnCloseShopForEnding;

        private bool isDay3MerchantFinale = false;
        private int day3MerchantTalkStep = 0;
        private string day3MerchantLine = null;
        private bool day3MerchantDeparted = false;
        private bool acceptedSecretMerchantDeal = false;

        private enum EndingType
        {
            TrueEnding,
            SecretEnding,
            BadEnding,
            NormalEnding
        }

        private void InitEndingOverlay()
        {
            InitEndingScreenControls();
            InitGameOverScreenControls();
            InitDay3KeyShopControls();
        }

        private void InitEndingScreenControls()
        {
            pnlEndingOverlay = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(18, 20, 26),
                BackgroundImageLayout = ImageLayout.Stretch,
                Visible = false
            };

            btnEndingNext = new Button
            {
                Text = "Next >",
                Font = new Font("Consolas", 11f, FontStyle.Bold),
                Size = new Size(120, 42),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                BackColor = Color.FromArgb(215, 178, 98),
                ForeColor = Color.FromArgb(24, 18, 12),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnEndingNext.FlatAppearance.BorderSize = 0;
            btnEndingNext.Click += (s, e) =>
            {
                btnEndingNext.Visible = false;
                pnlEndingCard.Visible = true;
                pnlEndingCard.BringToFront();
            };

            pnlEndingCard = new Panel
            {
                Size = new Size(640, 320),
                BackColor = Color.FromArgb(230, 22, 20, 26),
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false
            };

            lblEndingTitle = new Label
            {
                Location = new Point(24, 24),
                Size = new Size(592, 48),
                Font = new Font("Consolas", 14.5f, FontStyle.Bold),
                ForeColor = Color.Gold,
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblEndingDesc = new Label
            {
                Location = new Point(32, 82),
                Size = new Size(576, 108),
                Font = new Font("Segoe UI", 10.5f, FontStyle.Regular),
                ForeColor = Color.WhiteSmoke,
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblEndingStats = new Label
            {
                Location = new Point(32, 198),
                Size = new Size(576, 36),
                Font = new Font("Consolas", 9.5f, FontStyle.Bold),
                ForeColor = Color.Khaki,
                TextAlign = ContentAlignment.MiddleCenter
            };

            btnEndingReplay = new Button
            {
                Text = "Chơi lại",
                Font = new Font("Consolas", 10.5f, FontStyle.Bold),
                Size = new Size(150, 42),
                Location = new Point(155, 250),
                BackColor = Color.FromArgb(72, 130, 86),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnEndingReplay.FlatAppearance.BorderSize = 0;
            btnEndingReplay.Click += (s, e) =>
            {
                pnlEndingOverlay.Visible = false;
                StartFreshSaveInSlot(activeSaveSlot);
            };

            btnEndingExit = new Button
            {
                Text = "Thoát",
                Font = new Font("Consolas", 10.5f, FontStyle.Bold),
                Size = new Size(150, 42),
                Location = new Point(335, 250),
                BackColor = Color.FromArgb(148, 56, 56),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnEndingExit.FlatAppearance.BorderSize = 0;
            btnEndingExit.Click += (s, e) => Application.Exit();

            pnlEndingCard.Controls.Add(lblEndingTitle);
            pnlEndingCard.Controls.Add(lblEndingDesc);
            pnlEndingCard.Controls.Add(lblEndingStats);
            pnlEndingCard.Controls.Add(btnEndingReplay);
            pnlEndingCard.Controls.Add(btnEndingExit);

            pnlEndingOverlay.Controls.Add(pnlEndingCard);
            pnlEndingOverlay.Controls.Add(btnEndingNext);

            pnlEndingOverlay.Resize += (s, e) => CenterEndingControls();
            this.Controls.Add(pnlEndingOverlay);
        }

        private void InitGameOverScreenControls()
        {
            pnlGameOverOverlay = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(220, 14, 10, 12),
                Visible = false
            };

            pnlGameOverCard = new Panel
            {
                Size = new Size(620, 310),
                BackColor = Color.FromArgb(242, 26, 18, 20),
                BorderStyle = BorderStyle.FixedSingle
            };

            lblGameOverTitle = new Label
            {
                Location = new Point(24, 22),
                Size = new Size(572, 46),
                Font = new Font("Consolas", 16f, FontStyle.Bold),
                ForeColor = Color.IndianRed,
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblGameOverReason = new Label
            {
                Location = new Point(32, 78),
                Size = new Size(556, 54),
                Font = new Font("Consolas", 10f, FontStyle.Bold),
                ForeColor = Color.Wheat,
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblGameOverLore = new Label
            {
                Location = new Point(36, 138),
                Size = new Size(548, 86),
                Font = new Font("Segoe UI", 10f, FontStyle.Italic),
                ForeColor = Color.Gainsboro,
                TextAlign = ContentAlignment.MiddleCenter
            };

            btnGameOverRetry = new Button
            {
                Text = "Thử lại đêm nay",
                Font = new Font("Consolas", 10f, FontStyle.Bold),
                Size = new Size(180, 42),
                Location = new Point(120, 242),
                BackColor = Color.FromArgb(148, 56, 56),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnGameOverRetry.FlatAppearance.BorderSize = 0;
            btnGameOverRetry.Click += (s, e) =>
            {
                pnlGameOverOverlay.Visible = false;
                isGameOverMistakesPending = false;
                resolveStage = 0;
                hasPendingDebuffPopup = false;
                ClearSpeechOverride();
                StartNewDay(currentDay);
            };

            btnGameOverMenu = new Button
            {
                Text = "Về sảnh chính",
                Font = new Font("Consolas", 10f, FontStyle.Bold),
                Size = new Size(180, 42),
                Location = new Point(320, 242),
                BackColor = Color.FromArgb(62, 58, 54),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnGameOverMenu.FlatAppearance.BorderSize = 0;
            btnGameOverMenu.Click += (s, e) =>
            {
                pnlGameOverOverlay.Visible = false;
                isGameOverMistakesPending = false;
                isSessionActive = false;
                uiMainTimer.Stop();
                ShowStartScreen();
            };

            pnlGameOverCard.Controls.Add(lblGameOverTitle);
            pnlGameOverCard.Controls.Add(lblGameOverReason);
            pnlGameOverCard.Controls.Add(lblGameOverLore);
            pnlGameOverCard.Controls.Add(btnGameOverRetry);
            pnlGameOverCard.Controls.Add(btnGameOverMenu);

            pnlGameOverOverlay.Controls.Add(pnlGameOverCard);
            pnlGameOverOverlay.Resize += (s, e) => CenterGameOverControls();
            this.Controls.Add(pnlGameOverOverlay);
        }

        private void InitDay3KeyShopControls()
        {
            pnlDay3KeyShopPanel = new Panel
            {
                Size = new Size(440, 210),
                BackColor = Color.FromArgb(245, 24, 20, 26),
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false
            };

            lblDay3KeyShopTitle = new Label
            {
                Text = "SẠP GIAO KÈO ĐÊM III (KHÔNG BÁN VẬT PHẨM)",
                Location = new Point(16, 14),
                Size = new Size(408, 28),
                Font = new Font("Consolas", 10f, FontStyle.Bold),
                ForeColor = Color.Gold,
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblDay3KeyShopInfo = new Label
            {
                Text = $"Vật phẩm duy nhất: Chìa Khóa Tiệm ({SECRET_ENDING_COIN_THRESHOLD} Xu)\nMở ra ngã rẽ sang tay tiệm hoa cho Lão Thương Nhân.",
                Location = new Point(20, 52),
                Size = new Size(400, 68),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                ForeColor = Color.WhiteSmoke,
                TextAlign = ContentAlignment.MiddleCenter
            };

            btnBuyShopKey = new Button
            {
                Text = $"Mua Chìa Khóa ({SECRET_ENDING_COIN_THRESHOLD} Xu)",
                Location = new Point(24, 142),
                Size = new Size(215, 42),
                Font = new Font("Consolas", 9.5f, FontStyle.Bold),
                BackColor = Color.FromArgb(178, 134, 48),
                ForeColor = Color.FromArgb(20, 16, 10),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnBuyShopKey.FlatAppearance.BorderSize = 0;
            btnBuyShopKey.Click += BtnBuyShopKey_Click;

            btnDeclineShopKey = new Button
            {
                Text = "Từ chối",
                Location = new Point(256, 142),
                Size = new Size(156, 42),
                Font = new Font("Consolas", 9.5f, FontStyle.Bold),
                BackColor = Color.FromArgb(72, 64, 72),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnDeclineShopKey.FlatAppearance.BorderSize = 0;
            btnDeclineShopKey.Click += BtnDeclineShopKey_Click;

            pnlDay3KeyShopPanel.Controls.Add(lblDay3KeyShopTitle);
            pnlDay3KeyShopPanel.Controls.Add(lblDay3KeyShopInfo);
            pnlDay3KeyShopPanel.Controls.Add(btnBuyShopKey);
            pnlDay3KeyShopPanel.Controls.Add(btnDeclineShopKey);

            this.Controls.Add(pnlDay3KeyShopPanel);

            btnCloseShopForEnding = new Button
            {
                Text = "Đóng cửa tiệm",
                Size = new Size(180, 44),
                Font = new Font("Consolas", 10.5f, FontStyle.Bold),
                BackColor = Color.FromArgb(128, 72, 42),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Visible = false
            };
            btnCloseShopForEnding.FlatAppearance.BorderSize = 0;
            btnCloseShopForEnding.Click += (s, e) =>
            {
                btnCloseShopForEnding.Visible = false;
                isSessionActive = false;
                uiMainTimer.Stop();
                currentDay = MAX_DEMO_DAYS;
                AutoSaveGame($"[Hoàn thành V5 - Slot #{activeSaveSlot}]");
                EndingType ending = EvaluateEnding(allowSecret: true);
                ShowEndingScreen(ending);
            };
            this.Controls.Add(btnCloseShopForEnding);
        }

        private void CenterEndingControls()
        {
            if (pnlEndingOverlay == null) return;
            pnlEndingCard.Location = new Point(
                (pnlEndingOverlay.Width - pnlEndingCard.Width) / 2,
                (pnlEndingOverlay.Height - pnlEndingCard.Height) / 2
            );
            btnEndingNext.Location = new Point(
                pnlEndingOverlay.Width - btnEndingNext.Width - 36,
                pnlEndingOverlay.Height - btnEndingNext.Height - 32
            );
        }

        private void CenterGameOverControls()
        {
            if (pnlGameOverOverlay == null) return;
            pnlGameOverCard.Location = new Point(
                (pnlGameOverOverlay.Width - pnlGameOverCard.Width) / 2,
                (pnlGameOverOverlay.Height - pnlGameOverCard.Height) / 2
            );
        }

        private void EnterDay3MerchantFinale()
        {
            isDay3MerchantFinale = true;
            day3MerchantTalkStep = 0;
            day3MerchantDeparted = false;
            acceptedSecretMerchantDeal = false;
            day3MerchantLine = "\"Sương đã chạm đáy giếng... Lại gần ngọn nến đi, kẻ giữ tiệm.\"";

            isMerchantShopOpen = false;
            if (pnlMerchantShopOverlay != null) pnlMerchantShopOverlay.Visible = false;
            if (pnlDay3KeyShopPanel != null) pnlDay3KeyShopPanel.Visible = false;
            if (btnCloseShopForEnding != null) btnCloseShopForEnding.Visible = false;

            currentPhase = DayPhase.MerchantEvening;
            btnSleepAction.Visible = false;
            btnSkipPrep.Visible = false;
            UpdateWorkbenchControlsVisibility();
            InvalidateAllGameplayCanvases();
            AutoSaveGame($"[Đêm III — Gặp Lão Thương Nhân - Slot #{activeSaveSlot}]");
        }

        private void HandleDay3MerchantClick()
        {
            if (!isDay3MerchantFinale) return;

            if (pnlDay3KeyShopPanel != null && pnlDay3KeyShopPanel.Visible)
                return;

            if (day3MerchantTalkStep == 0)
            {
                day3MerchantTalkStep = 1;
                day3MerchantLine = "\"Ba đêm canh cửa đủ làm rỉ cả lưỡi hái. Ta có một món đổi chác sau cùng cho ngươi.\"";
                picCustomerWindow.Invalidate();
                return;
            }

            if (day3MerchantTalkStep == 1)
            {
                day3MerchantTalkStep = 2;
                if (coins >= SECRET_ENDING_COIN_THRESHOLD)
                {
                    day3MerchantLine = $"\"Trên sạp chỉ còn duy nhất Chìa Khóa Tiệm ({SECRET_ENDING_COIN_THRESHOLD} Xu). Ngươi mở cửa cho ta, hay tự khép lối về?\"";
                    ShowDay3KeyShopPanel();
                }
                else
                {
                    day3MerchantLine = $"\"Chỉ có {coins} Xu... Tiếng leng keng này không mua nổi một khe cửa. Giữ lấy phần rạng đông của ngươi đi.\"";
                    day3MerchantDeparted = true;
                    ShowCloseShopForEndingButton();
                }
                picCustomerWindow.Invalidate();
                return;
            }

            if (day3MerchantTalkStep == 3)
            {
                day3MerchantTalkStep = 4;
                day3MerchantLine = acceptedSecretMerchantDeal
                    ? "\"Chìa khóa đã sang tay. Khép cửa lại đi, kẻ từng giữ tiệm.\" [Nhấn Đóng cửa tiệm]"
                    : "\"Sương không giữ chân kẻ chối từ. Ta đi đây.\" [Nhấn Đóng cửa tiệm]";
                day3MerchantDeparted = true;
                ShowCloseShopForEndingButton();
                picCustomerWindow.Invalidate();
            }
        }

        private void ShowDay3KeyShopPanel()
        {
            if (pnlDay3KeyShopPanel == null) return;
            pnlDay3KeyShopPanel.Location = new Point(
                (this.ClientSize.Width - pnlDay3KeyShopPanel.Width) / 2,
                (this.ClientSize.Height - pnlDay3KeyShopPanel.Height) / 2
            );
            pnlDay3KeyShopPanel.Visible = true;
            pnlDay3KeyShopPanel.BringToFront();
        }

        private void ShowCloseShopForEndingButton()
        {
            if (btnCloseShopForEnding == null) return;
            btnCloseShopForEnding.Location = new Point(
                this.ClientSize.Width - btnCloseShopForEnding.Width - 28,
                this.ClientSize.Height - btnCloseShopForEnding.Height - 24
            );
            btnCloseShopForEnding.Visible = true;
            btnCloseShopForEnding.BringToFront();
        }

        private void BtnBuyShopKey_Click(object sender, EventArgs e)
        {
            if (coins < SECRET_ENDING_COIN_THRESHOLD) return;

            coins -= SECRET_ENDING_COIN_THRESHOLD;
            acceptedSecretMerchantDeal = true;
            pnlDay3KeyShopPanel.Visible = false;

            day3MerchantTalkStep = 3;
            day3MerchantLine = "\"Khế ước đã đóng sáp. Từ rạng đông này, những bóng người ngoài kia sẽ gọi tên ta.\"";
            picCustomerWindow.Invalidate();
            picPlayerCard.Invalidate();
        }

        private void BtnDeclineShopKey_Click(object sender, EventArgs e)
        {
            acceptedSecretMerchantDeal = false;
            pnlDay3KeyShopPanel.Visible = false;

            day3MerchantTalkStep = 3;
            day3MerchantLine = "\"Ngươi vẫn tin ngọn nến nhỏ bé đó hơn ngân lượng à... Mong nó đủ sáng đến lúc bình minh.\"";
            picCustomerWindow.Invalidate();
        }

        private EndingType EvaluateEnding(bool allowSecret = false)
        {
            if (allowSecret && acceptedSecretMerchantDeal)
                return EndingType.SecretEnding;

            int erosionScore = eyeDebuffLevel
                + (debuffNoSmell ? 1 : 0)
                + (debuffNoSound ? 1 : 0)
                + (debuffNoTouch ? 1 : 0)
                + (debuffLangVisual ? 1 : 0);

            if (erosionScore <= 1 && totalCustomersServed >= totalCustomersEncountered)
                return EndingType.TrueEnding;

            if (erosionScore >= 3)
                return EndingType.BadEnding;

            return EndingType.NormalEnding;
        }

        private Image LoadEndingBackground(int endingIndex)
        {
            string path = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Assets",
                "BG",
                $"sprt_bgEnding{endingIndex}.png"
            );

            if (!File.Exists(path))
                return null;

            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var temp = Image.FromStream(fs))
            {
                return new Bitmap(temp);
            }
        }

        private void ShowEndingScreen(EndingType ending)
        {
            string title;
            string desc;
            Color bgColor;
            int endingIndex;

            switch (ending)
            {
                case EndingType.TrueEnding:
                    endingIndex = 1;
                    title = "ENDING 1/4 — TRUE ENDING\n(NGƯỜI GÁC TIỆM TỈNH THỨC)";
                    desc = "Bình minh rọi qua khung cửa gỗ. Đôi mắt bạn vẫn giữ trọn sắc màu của từng cánh hoa, và những lời dặn trong Dược Điển vẫn sáng rõ. Bạn đã bước qua 3 đêm sương mù mà không đánh mất chính mình.";
                    bgColor = Color.FromArgb(62, 52, 34);
                    break;

                case EndingType.SecretEnding:
                    endingIndex = 2;
                    title = "ENDING 2/4 — SECRET ENDING\n(GIAO KÈO LÃO THƯƠNG NHÂN)";
                    desc = "Chiếc chìa khóa tiệm nằm gọn trên mặt gỗ sau khi ngân lượng được sang tay. Khi màn sương tan dần, Lão Thương Nhân khẽ mỉm cười trước ngưỡng cửa — từ đêm nay, tiệm hoa này thuộc về một giao kèo mới.";
                    bgColor = Color.FromArgb(30, 34, 48);
                    break;

                case EndingType.BadEnding:
                    endingIndex = 3;
                    title = "ENDING 3/4 — BAD ENDING\n(MỘT PHẦN CỦA MÀN SƯƠNG)";
                    desc = "Mực đen đã nuốt chửng trang sách cuối cùng, và khung cửa vỡ nát chỉ còn lại hơi lạnh. Giác quan của bạn tan dần vào lớp sương dày đặc... trở thành một bóng hình lặng lẽ đứng ngoài tiệm hoa.";
                    bgColor = Color.FromArgb(38, 42, 46);
                    break;

                default:
                    endingIndex = 4;
                    title = "ENDING 4/4 — NORMAL ENDING\n(BÌNH MINH TRÊN BỜ QUÊN LÃNG)";
                    desc = "Tấm biển CLOSED treo lại trên cánh cửa gỗ. Ba đêm trông tiệm cuối cùng cũng khép lại; con đường đất dẫn ra khỏi vùng biên giới dần hiện rõ dưới ánh nắng sớm dịu dàng.";
                    bgColor = Color.FromArgb(52, 46, 40);
                    break;
            }

            pnlEndingOverlay.BackgroundImage = null;
            pnlEndingOverlay.BackColor = bgColor;

            if (SpriteManager.TryGetEndingBackground(endingIndex, out Image endBg) && endBg != null)
            {
                pnlEndingOverlay.BackgroundImage = endBg;
                pnlEndingOverlay.BackgroundImageLayout = ImageLayout.Stretch;
            }

            lblEndingTitle.Text = title;
            lblEndingDesc.Text = desc;
            lblEndingStats.Text = $"Khách đã phục vụ: {totalCustomersServed}/{totalCustomersEncountered}  |  Xu còn lại: {coins}";

            pnlEndingCard.Visible = false;
            btnEndingNext.Visible = true;

            CenterEndingControls();
            pnlEndingOverlay.Visible = true;
            pnlEndingOverlay.BringToFront();
        }

        private void ShowGameOverScreen(string reason)
        {
            isSessionActive = false;
            isGameOverMistakesPending = true;
            uiMainTimer.Stop();
            SoundManager.PlayFail();

            int maxMistakes = GetMaxMistakesForCurrentDay();
            lblGameOverTitle.Text = $"NGHI LỄ ĐỔ VỠ — GAME OVER ({dailyMistakes}/{maxMistakes})";
            lblGameOverReason.Text = reason;
            lblGameOverLore.Text =
                "Ngọn nến trên quầy phụt tắt trước gió biên giới. Giới hạn sai phạm đã khép lại cơn kiên nhẫn của sương mù — " +
                "cánh cửa gỗ khép chặt, để lại phiên canh dang dở trong tĩnh lặng.";

            CenterGameOverControls();
            pnlGameOverOverlay.Visible = true;
            pnlGameOverOverlay.BringToFront();
        }
    }
}