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
    }
}
