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

        private void UpdateBookButtons()
        {
            btnBookPrev.Visible = isBookOpen;
            btnBookToc.Visible = isBookOpen;
            btnBookNext.Visible = isBookOpen;
            btnBookClose.Visible = isBookOpen;
        }

        
    }
}