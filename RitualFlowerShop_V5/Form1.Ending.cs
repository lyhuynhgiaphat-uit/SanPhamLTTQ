using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RitualFlowerShop_V5
{
    public enum EndingType
    {
        GameOverMistakes,
        TrueEnding,       // Giữ được tỉnh táo (ít debuff)
        MerchantEnding,   // Giàu có, tích lũy nhiều Xu
        FogErosionEnding, // Bị màn sương ăn mòn giác quan nặng
        NormalEnding      // Sống sót qua 3 đêm bình thường
    }

    partial class Form1
    {
        private GamePanel pnlEndingOverlay;
        private Label lblEndingTag;
        private Label lblEndingTitle;
        private Label lblEndingBody;
        private Label lblEndingStats;
        private Button btnEndingActionPrimary;
        private Button btnEndingActionHome;

        private EndingType activeEndingType = EndingType.NormalEnding;

        private void InitEndingOverlay()
        {
            pnlEndingOverlay = new GamePanel
            {
                Location = new Point(0, 0),
                Size = this.ClientSize,
                BackColor = Color.FromArgb(14, 12, 16),
                Visible = false
            };
            pnlEndingOverlay.Paint += PnlEndingOverlay_Paint;

            lblEndingTag = new Label
            {
                Text = "KẾT THÚC",
                Location = new Point(0, 120),
                Size = new Size(this.ClientSize.Width, 28),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.Gold,
                Font = GdiCache.Consolas105Bold,
                BackColor = Color.Transparent
            };

            lblEndingTitle = new Label
            {
                Text = "",
                Location = new Point(0, 158),
                Size = new Size(this.ClientSize.Width, 56),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.Wheat,
                Font = GdiCache.Title27,
                BackColor = Color.Transparent
            };

            lblEndingBody = new Label
            {
                Text = "",
                Location = new Point(232, 238),
                Size = new Size(800, 160),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.Gainsboro,
                Font = GdiCache.SubItalic115,
                BackColor = Color.Transparent
            };

            lblEndingStats = new Label
            {
                Text = "",
                Location = new Point(232, 415),
                Size = new Size(800, 48),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.MediumAquamarine,
                Font = GdiCache.Consolas10Bold,
                BackColor = Color.Transparent
            };

            btnEndingActionPrimary = new Button
            {
                Text = "CHƠI LẠI NGÀY",
                Location = new Point(402, 505),
                Size = new Size(220, 46),
                BackColor = Color.FromArgb(52, 105, 68),
                ForeColor = Color.White,
                Font = GdiCache.Consolas105Bold,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnEndingActionPrimary.FlatAppearance.BorderColor = Color.Gold;
            btnEndingActionPrimary.Click += BtnEndingActionPrimary_Click;

            btnEndingActionHome = new Button
            {
                Text = "VỀ MÀN HÌNH CHÍNH",
                Location = new Point(642, 505),
                Size = new Size(220, 46),
                BackColor = Color.FromArgb(62, 48, 56),
                ForeColor = Color.Wheat,
                Font = GdiCache.Consolas105Bold,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnEndingActionHome.FlatAppearance.BorderColor = Color.FromArgb(145, 112, 65);
            btnEndingActionHome.Click += BtnEndingActionHome_Click;

            pnlEndingOverlay.Controls.AddRange(new Control[]
            {
                lblEndingTag,
                lblEndingTitle,
                lblEndingBody,
                lblEndingStats,
                btnEndingActionPrimary,
                btnEndingActionHome
            });

            this.Controls.Add(pnlEndingOverlay);
        }

        private void PnlEndingOverlay_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int w = pnlEndingOverlay.Width;
            int h = pnlEndingOverlay.Height;

            Color topCol = activeEndingType == EndingType.GameOverMistakes
                ? Color.FromArgb(36, 12, 14)
                : (activeEndingType == EndingType.TrueEnding
                    ? Color.FromArgb(18, 32, 28)
                    : Color.FromArgb(18, 15, 22));

            using (var bg = new LinearGradientBrush(new Rectangle(0, 0, w, h), topCol, Color.FromArgb(10, 8, 12), LinearGradientMode.Vertical))
                g.FillRectangle(bg, 0, 0, w, h);

            // Khung viền đôi cổ điển
            Rectangle outer = new Rectangle(90, 72, w - 180, h - 144);
            Rectangle inner = new Rectangle(98, 80, w - 196, h - 160);
            Color borderCol = activeEndingType == EndingType.GameOverMistakes ? Color.IndianRed : Color.FromArgb(165, 130, 72);

            using (Pen pOuter = new Pen(borderCol, 2.5f))
                g.DrawRectangle(pOuter, outer);
            using (Pen pInner = new Pen(Color.FromArgb(95, borderCol), 1f))
                g.DrawRectangle(pInner, inner);

            // Đường kẻ ngang trang trí dưới tiêu đề
            g.DrawLine(GdiCache.DividerGold15, 360, 224, w - 360, 224);
        }

        private int CalculateErosionScore()
        {
            return eyeDebuffLevel
                + (debuffNoSmell ? 1 : 0)
                + (debuffNoSound ? 1 : 0)
                + (debuffNoTouch ? 1 : 0)
                + (debuffLangVisual ? 1 : 0);
        }

        private EndingType EvaluateEnding()
        {
            int erosion = CalculateErosionScore();

            // 1. Sương mù ăn mòn nặng (gần như mất hết giác quan)
            if (erosion >= 4)
                return EndingType.FogErosionEnding;

            // 2. Giữ được phần lớn giác quan & không sai phạm nhiều
            if (erosion <= 1 && dailyMistakes == 0)
                return EndingType.TrueEnding;

            // 3. Tích lũy nhiều Xu sau 3 đêm
            if (coins >= 45)
                return EndingType.MerchantEnding;

            // 4. Kết thúc thường: sống sót qua 3 đêm
            return EndingType.NormalEnding;
        }

        private void ShowGameOverScreen(string reason)
        {
            uiMainTimer?.Stop();
            isSessionActive = false;
            isGameOverMistakesPending = false;
            activeEndingType = EndingType.GameOverMistakes;

            SoundManager.PlayFail();

            lblEndingTag.Text = "GAME OVER — NHÂN DẠNG TAN BIẾN";
            lblEndingTag.ForeColor = Color.OrangeRed;

            lblEndingTitle.Text = "SƯƠNG MÙ NUỐT CHỬNG TIỆM HOA";
            lblEndingTitle.ForeColor = Color.LightCoral;

            lblEndingBody.Text =
                $"{reason}\n\n" +
                $"Ba lần sai lệch nghi thức đã khiến ranh giới giữa bạn và màn sương sụp đổ.\n" +
                $"Mùi hương trong tiệm tan biến, chỉ còn lại tiếng gió rít qua khung cửa gỗ.";

            lblEndingStats.Text = $"Ngày {currentDay}  |  Sai phạm: {dailyMistakes}/{MAX_DAILY_MISTAKES}  |  Xu hiện có: {coins}  |  Xói mòn: {CalculateErosionScore()}/6";
            lblEndingStats.ForeColor = Color.Silver;

            btnEndingActionPrimary.Text = $"CHƠI LẠI NGÀY {currentDay}";
            btnEndingActionPrimary.BackColor = Color.FromArgb(115, 42, 42);

            pnlEndingOverlay.Visible = true;
            pnlEndingOverlay.BringToFront();
            pnlEndingOverlay.Invalidate();
        }

        private void ShowEndingScreen(EndingType type)
        {
            uiMainTimer?.Stop();
            isSessionActive = false;
            activeEndingType = type;

            if (type == EndingType.FogErosionEnding)
                SoundManager.PlayDebuff();
            else
                SoundManager.PlaySuccess();

            switch (type)
            {
                case EndingType.TrueEnding:
                    lblEndingTag.Text = "ENDING 1/4 — TRUE ENDING";
                    lblEndingTag.ForeColor = Color.MediumAquamarine;
                    lblEndingTitle.Text = "NGƯỜI GÁC TIỆM TỈNH THỨC";
                    lblEndingTitle.ForeColor = Color.Gold;
                    lblEndingBody.Text =
                        "Khi bình minh đầu tiên xuyên qua màn sương biên giới tĩnh lặng,\n" +
                        "bạn vẫn nhớ rõ từng tên hoa, từng mùi hương và cả khuôn mặt chính mình trong gương.\n" +
                        "Những vị khách rời đi với nỗi nhớ trọn vẹn, còn bạn bước qua được cái giá của Thuế Nhận Thức.";
                    break;

                case EndingType.MerchantEnding:
                    lblEndingTag.Text = "ENDING 2/4 — SECRET ENDING";
                    lblEndingTag.ForeColor = Color.Gold;
                    lblEndingTitle.Text = "GIAO KÈO CỦA LÃO THƯƠNG NHÂN";
                    lblEndingTitle.ForeColor = Color.Wheat;
                    lblEndingBody.Text =
                        "Túi xu bạc đầy ắp trên mặt bàn gỗ. Lão Thương Nhân khẽ mỉm cười trong bóng tối\n" +
                        "và để lại chiếc chìa khóa đồng mới trên quầy hàng.\n" +
                        "Bạn không còn chỉ là người bán hoa — bạn đã trở thành chủ nhân mới của khu chợ đêm.";
                    break;

                case EndingType.FogErosionEnding:
                    lblEndingTag.Text = "ENDING 3/4 — BAD ENDING";
                    lblEndingTag.ForeColor = Color.IndianRed;
                    lblEndingTitle.Text = "MỘT PHẦN CỦA MÀN SƯƠNG";
                    lblEndingTitle.ForeColor = Color.LightGray;
                    lblEndingBody.Text =
                        "Bạn vẫn sống sót qua đêm thứ ba, nhưng đôi mắt đã mờ đục, đôi tai ù đặc,\n" +
                        "và những dòng chữ trong Dược Điển chỉ còn là vệt mực đen loang lổ.\n" +
                        "Sáng hôm sau, tiệm hoa vẫn mở cửa... nhưng chẳng ai còn nhớ người đứng sau quầy là ai.";
                    break;

                default:
                    lblEndingTag.Text = "ENDING 4/4 — NORMAL ENDING";
                    lblEndingTag.ForeColor = Color.Wheat;
                    lblEndingTitle.Text = "BÌNH MINH TRÊN BỜ QUÊN LÃNG";
                    lblEndingTitle.ForeColor = Color.White;
                    lblEndingBody.Text =
                        "Cánh cửa tiệm khép lại sau ba đêm dài giữa sương mù.\n" +
                        "Dù phải đánh đổi một phần ký ức và giác quan cho những nghi thức bí ẩn,\n" +
                        "bạn vẫn hoàn thành trọn vẹn công việc của mình khi ánh nắng sớm chạm vào bậc thềm.";
                    break;
            }

            int erosion = CalculateErosionScore();
            lblEndingStats.Text = $"Hoàn thành 3 Đêm  |  Xu cuối: {coins}  |  Xói mòn giác quan: {erosion}/6  |  Sai phạm ngày cuối: {dailyMistakes}/{MAX_DAILY_MISTAKES}";
            lblEndingStats.ForeColor = Color.MediumAquamarine;

            btnEndingActionPrimary.Text = "CHƠI LẠI TỪ ĐẦU";
            btnEndingActionPrimary.BackColor = Color.FromArgb(52, 105, 68);

            pnlEndingOverlay.Visible = true;
            pnlEndingOverlay.BringToFront();
            pnlEndingOverlay.Invalidate();
        }

        private void BtnEndingActionPrimary_Click(object sender, EventArgs e)
        {
            pnlEndingOverlay.Visible = false;
            SetSaturation(1f);

            if (activeEndingType == EndingType.GameOverMistakes)
            {
                // Chơi lại đúng ngày bị thua
                StartNewDay(currentDay);
            }
            else
            {
                // Chơi lại từ đầu sau khi đạt Ending
                StartNewDay(1);
            }
        }

        private void BtnEndingActionHome_Click(object sender, EventArgs e)
        {
            pnlEndingOverlay.Visible = false;
            SetSaturation(1f);
            isMerchantShopOpen = false;
            pnlMerchantShopOverlay.Visible = false;
            pnlStartScreen.Visible = true;
            pnlStartScreen.BringToFront();
        }
    }
}