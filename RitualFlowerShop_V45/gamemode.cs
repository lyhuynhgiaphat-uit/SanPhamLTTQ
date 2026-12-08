using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RitualFlowerShop_V45
{
    public enum DayPhase
    {
        PrepTime,
        CustomerWaiting,
        Testing5Sec,
        MerchantEvening
    }

    public static class GdiCache
    {
        public static readonly Font Title27 = new Font("Consolas", 27f, FontStyle.Bold);
        public static readonly Font SubItalic115 = new Font("Segoe UI", 11.5f, FontStyle.Italic);
        public static readonly Font Consolas145Bold = new Font("Consolas", 14.5f, FontStyle.Bold);
        public static readonly Font Consolas14Bold = new Font("Consolas", 14f, FontStyle.Bold);
        public static readonly Font Consolas14Italic = new Font("Consolas", 14f, FontStyle.Italic);
        public static readonly Font Consolas13Bold = new Font("Consolas", 13f, FontStyle.Bold);
        public static readonly Font Consolas115Bold = new Font("Consolas", 11.5f, FontStyle.Bold);
        public static readonly Font Consolas11Bold = new Font("Consolas", 11f, FontStyle.Bold);
        public static readonly Font Consolas105Bold = new Font("Consolas", 10.5f, FontStyle.Bold);
        public static readonly Font Consolas10Bold = new Font("Consolas", 10f, FontStyle.Bold);
        public static readonly Font Consolas95Bold = new Font("Consolas", 9.5f, FontStyle.Bold);
        public static readonly Font Consolas95Regular = new Font("Consolas", 9.5f, FontStyle.Regular);
        public static readonly Font Consolas95Italic = new Font("Consolas", 9.5f, FontStyle.Italic);
        public static readonly Font Consolas9Bold = new Font("Consolas", 9f, FontStyle.Bold);
        public static readonly Font Consolas9Regular = new Font("Consolas", 9f, FontStyle.Regular);
        public static readonly Font Consolas85Bold = new Font("Consolas", 8.5f, FontStyle.Bold);
        public static readonly Font Consolas85Regular = new Font("Consolas", 8.5f, FontStyle.Regular);
        public static readonly Font Consolas85Italic = new Font("Consolas", 8.5f, FontStyle.Italic);
        public static readonly Font Consolas8Bold = new Font("Consolas", 8f, FontStyle.Bold);
        public static readonly Font Consolas8Regular = new Font("Consolas", 8f, FontStyle.Regular);
        public static readonly Font Consolas75Regular = new Font("Consolas", 7.5f, FontStyle.Regular);
        public static readonly Font Segoe95Italic = new Font("Segoe UI", 9.5f, FontStyle.Italic);
        public static readonly Font Segoe9Bold = new Font("Segoe UI", 9f, FontStyle.Bold);
        public static readonly Font Segoe9Regular = new Font("Segoe UI", 9f, FontStyle.Regular);
        public static readonly Font Segoe88Bold = new Font("Segoe UI", 8.8f, FontStyle.Bold);
        public static readonly Font Segoe86Bold = new Font("Segoe UI", 8.6f, FontStyle.Bold);
        public static readonly Font Segoe85Italic = new Font("Segoe UI", 8.5f, FontStyle.Italic);
        public static readonly Font Segoe85Regular = new Font("Segoe UI", 8.5f, FontStyle.Regular);
        public static readonly Font Segoe81Regular = new Font("Segoe UI", 8.1f, FontStyle.Regular);
        public static readonly Font Segoe8Bold = new Font("Segoe UI", 8f, FontStyle.Bold);
        public static readonly Font Segoe8Italic = new Font("Segoe UI", 8f, FontStyle.Italic);

        public static readonly SolidBrush BgDark26 = new SolidBrush(Color.FromArgb(26, 22, 28));
        public static readonly SolidBrush Parchment232 = new SolidBrush(Color.FromArgb(232, 220, 194));
        public static readonly SolidBrush Parchment226 = new SolidBrush(Color.FromArgb(226, 213, 186));
        public static readonly SolidBrush Parchment218 = new SolidBrush(Color.FromArgb(218, 204, 174));
        public static readonly SolidBrush Parchment212 = new SolidBrush(Color.FromArgb(212, 195, 160));
        public static readonly SolidBrush NotePaper = new SolidBrush(Color.FromArgb(236, 226, 202));
        public static readonly SolidBrush ClothBrush = new SolidBrush(Color.FromArgb(124, 118, 112));
        public static readonly SolidBrush Shadow90 = new SolidBrush(Color.FromArgb(90, 0, 0, 0));
        public static readonly SolidBrush InkDark = new SolidBrush(Color.FromArgb(30, 22, 18));
        public static readonly SolidBrush SpeechFill = new SolidBrush(Color.FromArgb(246, 241, 232));
        public static readonly SolidBrush MerchantSpeechFill = new SolidBrush(Color.FromArgb(245, 238, 222));

        public static readonly Pen BorderGold25 = new Pen(Color.FromArgb(135, 102, 58), 2.5f);
        public static readonly Pen BorderGold1 = new Pen(Color.FromArgb(75, 58, 38), 1f);
        public static readonly Pen DividerGold15 = new Pen(Color.FromArgb(145, 112, 65), 1.5f);
        public static readonly Pen BookFramePen = new Pen(Color.FromArgb(85, 58, 38), 3f);
        public static readonly Pen MirrorFramePen = new Pen(Color.FromArgb(145, 112, 72), 3f);
        public static readonly Pen WoodMullionPen = new Pen(Color.FromArgb(34, 22, 16), 6f);
        public static readonly Pen SillEdgePen = new Pen(Color.FromArgb(88, 58, 38), 3f);
        public static readonly Pen CoinBoxPen = new Pen(Color.FromArgb(195, 150, 65), 2f);
        public static readonly Pen ClothBorderPen = new Pen(Color.FromArgb(72, 68, 62), 2.5f);
        public static readonly Pen ClothStitchPen = new Pen(Color.FromArgb(88, 82, 76), 1f) { DashStyle = DashStyle.Dash };
    }

    public class PlantDef
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Purpose { get; set; }
        public string LookDesc { get; set; }
        public string SmellDesc { get; set; }
        public string SoundDesc { get; set; }
        public string TouchDesc { get; set; }
        public Color FlowerColor { get; set; }
        public string PotType { get; set; }
        public bool IsTextCorrupted { get; set; }
    }

    public class PottedInstance
    {
        public int SlotIndex { get; set; }
        public PlantDef Def { get; set; }
        public string PlayerNote { get; set; } = "";
    }

    public class CustomerDef
    {
        public string Name { get; set; }
        public string RequiredPlantId { get; set; }
        public string HintPurpose { get; set; }
        public string FullDialogue { get; set; }
        public string CorruptedDialogue { get; set; }
        public string RestoredChimeDialogue { get; set; }
        public bool IsDialogueCorrupted { get; set; }
        public bool IsDialogueRestored { get; set; }
        public string InspectStatus { get; set; }
        public string CarriedItem { get; set; }
        public Color CoatColor { get; set; }
    }

    public class SavedLetter
    {
        public string ShortLabel { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
    }

    public class SubItemDef
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string HoverShortTip { get; set; }
        public string MerchantPitch { get; set; }
        public int Price { get; set; }
        public bool IsOwned { get; set; }
        public bool IsConsumable { get; set; }
        public int StockCount { get; set; }
        public int CooldownMax { get; set; }
        public int CurrentCooldown { get; set; }
        public int DailyChargesMax { get; set; }
        public int DailyChargesLeft { get; set; }
    }

    public class BufferedPanel : Panel
    {
        public BufferedPanel()
        {
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            this.UpdateStyles();
        }
    }

    public static class GameDatabase
    {
        public static List<PlantDef> GetAllPlants()
        {
            return new List<PlantDef>
            {
                new PlantDef { Id = "DangTieu", Name = "Hoa Đăng Tiêu Bạc", Purpose = "Dẫn lối tìm lại ký ức bị thất lạc.", LookDesc = "Cánh hoa trắng bạc mỏng như giấy, đặt trong chậu đất nung đỏ.", SmellDesc = "Mùi sáp nến cũ quyện hương trầm nhẹ.", SoundDesc = "Tiếng lách tách nhỏ như tim đèn dầu sắp cạn.", TouchDesc = "Cánh hoa khô và ấm nhẹ ở đầu ngón tay.", FlowerColor = Color.FromArgb(228, 232, 240), PotType = "terracotta" },
                new PlantDef { Id = "ChuongMu", Name = "Hoa Chuông Mù", Purpose = "Gây mê tạm thời và xoa dịu cơn đau thể xác.", LookDesc = "Đóa hoa vàng nhạt rủ xuống hình chuông, trồng trong chậu sứ xám lạnh.", SmellDesc = "Mùi thảo mộc đắng ngắt xộc thẳng lên mũi.", SoundDesc = "Im bặt, không phát ra bất kỳ âm thanh nào.", TouchDesc = "Thân cây trơn nhớt và lạnh ngắt.", FlowerColor = Color.FromArgb(226, 206, 118), PotType = "porcelain" },
                new PlantDef { Id = "NgaiTro", Name = "Hoa Ngải Tro", Purpose = "Thanh tẩy ám ảnh và xua tan tà khí bám theo.", LookDesc = "Cụm hoa xám tro khô khốc như tàn lửa, cắm trong chậu đá đen thô.", SmellDesc = "Mùi khói bếp củi và tro tàn sau cơn mưa.", SoundDesc = "Tiếng sột soạt khô khốc như giấy bị vò nát.", TouchDesc = "Bề mặt thô ráp, để lại bụi tro trên da.", FlowerColor = Color.FromArgb(148, 144, 142), PotType = "stone" },
                new PlantDef { Id = "TuyetMu", Name = "Hoa Tuyết Mù", Purpose = "Hạ cơn sốt hàn khí do nhiễm sương biên giới.", LookDesc = "Bông hoa trắng đục phủ lớp phấn mịn, đặt trong chậu sứ xám lạnh.", SmellDesc = "Mùi bạc hà lạnh buốt như gió núi.", SoundDesc = "Tiếng răng rắc khẽ như băng mỏng nứt ra.", TouchDesc = "Lạnh buốt làm tê nhẹ đầu ngón tay.", FlowerColor = Color.FromArgb(204, 226, 238), PotType = "porcelain" },
                new PlantDef { Id = "GaiMatMeo", Name = "Hoa Gai Mắt Mèo", Purpose = "Phá giải ảo giác và nhìn thấu lời dối trá.", LookDesc = "Cánh hoa vàng sắc nhọn như móng vuốt, đặt trong chậu đất nung đỏ.", SmellDesc = "Mùi nhựa cây hăng nồng như vỏ cam dại.", SoundDesc = "Tiếng rít khẽ khi gió lùa qua kẽ gai.", TouchDesc = "Mép lá sắc lẹm, dễ làm xước da nếu chạm mạnh.", FlowerColor = Color.FromArgb(218, 178, 54), PotType = "terracotta" },
                new PlantDef { Id = "HongDai", Name = "Hoa Hồng Dại Độc", Purpose = "Đưa người mất ngủ vào giấc ngủ sâu không mộng mị.", LookDesc = "Đóa hồng đỏ thẫm nhiều lớp cánh dày, trồng trong chậu đá đen thô.", SmellDesc = "Hương hoa hồng ngọt đậm đến mức hơi choáng váng.", SoundDesc = "Tiếng nhịp đập trầm đục vang lên từ gốc cây.", TouchDesc = "Cánh hoa mềm mượt như nhung nhưng thân đầy gai nhỏ.", FlowerColor = Color.FromArgb(156, 36, 52), PotType = "stone" },
                new PlantDef { Id = "VongUu", Name = "Hoa Vong Ưu", Purpose = "Cắt đứt nỗi đau buồn và ký ức bi thương.", LookDesc = "Đóa hoa trắng ngà xếp tầng tĩnh lặng, đặt trong chậu sứ xám lạnh.", SmellDesc = "Không mùi, chỉ có cảm giác trống rỗng khi hít sâu.", SoundDesc = "Tiếng ngân dài như tiếng chuông đồng ở rất xa.", TouchDesc = "Mát dịu và phẳng lặng như mặt nước tĩnh.", FlowerColor = Color.FromArgb(236, 230, 214), PotType = "porcelain" },
                new PlantDef { Id = "LeBiec", Name = "Hoa Lệ Biếc", Purpose = "Khơi gợi nước mắt để giải tỏa nỗi uất ức dồn nén.", LookDesc = "Cánh hoa xanh lam rủ xuống như giọt nước, trồng trong chậu đất nung đỏ.", SmellDesc = "Mùi đất ẩm sau cơn mưa rào đầu mùa.", SoundDesc = "Tiếng tí tách như giọt nước rơi xuống mặt đá.", TouchDesc = "Luôn đọng một lớp sương ẩm ướt trên cánh hoa.", FlowerColor = Color.FromArgb(74, 126, 198), PotType = "terracotta" },
                new PlantDef { Id = "ThuyTinh", Name = "Hoa Thủy Tinh Thảo", Purpose = "Kết nối linh hồn để gửi lời nhắn tới người đã khuất.", LookDesc = "Cánh hoa trong suốt phản chiếu ánh đèn, đặt trong chậu sứ xám lạnh.", SmellDesc = "Mùi hương thanh khiết như sương sớm trên kính.", SoundDesc = "Tiếng leng keng trong trẻo như pha lê chạm nhau.", TouchDesc = "Cứng cáp và trơn láng như chạm vào mảnh thủy tinh.", FlowerColor = Color.FromArgb(182, 224, 232), PotType = "porcelain" },
                new PlantDef { Id = "BangTam", Name = "Hoa Băng Tâm", Purpose = "Giữ nhịp tim và tâm trí bình tĩnh tuyệt đối trước nỗi sợ.", LookDesc = "Đóa hoa xanh lam kết tinh góc cạnh, đặt trong chậu đá đen thô.", SmellDesc = "Mùi tuyết tan lạnh lẽo, không chút tạp hương.", SoundDesc = "Tiếng gió thổi vi vu như qua khe núi tuyết.", TouchDesc = "Cứng lạnh như khối băng không tan.", FlowerColor = Color.FromArgb(118, 178, 224), PotType = "stone" },
                new PlantDef { Id = "TanTro", Name = "Hoa Tàn Tro Đỏ", Purpose = "Hồi sinh hơi ấm cơ thể cho người kiệt sức vì giá rét.", LookDesc = "Cánh hoa đỏ cam rực lên như than hồng, trồng trong chậu đất nung đỏ.", SmellDesc = "Mùi quế khô và nhựa thông cháy ấm áp.", SoundDesc = "Tiếng lép bép nhỏ như củi khô đang bén lửa.", TouchDesc = "Tỏa ra hơi ấm rõ rệt ngay khi đưa tay lại gần.", FlowerColor = Color.FromArgb(218, 92, 42), PotType = "terracotta" },
                new PlantDef { Id = "HuyetDu", Name = "Hoa Huyết Dụ Rừng", Purpose = "Cầm máu nhanh chóng và khép miệng vết thương sâu.", LookDesc = "Lá và hoa đỏ tươi sắc cạnh, trồng trong chậu đá đen thô.", SmellDesc = "Mùi tanh nhẹ của rỉ sắt quyện vị thảo dược.", SoundDesc = "Tiếng rì rào khẽ như dòng chảy chậm trong thân.", TouchDesc = "Gân lá nổi rõ, cứng cáp và hơi rít tay.", FlowerColor = Color.FromArgb(184, 34, 38), PotType = "stone" }
            };
        }

        public static List<SubItemDef> GetDefaultSubItems()
        {
            return new List<SubItemDef>
            {
                new SubItemDef
                {
                    Id = "PrismLens",
                    Name = "Kính Lọc Quang Phổ",
                    HoverShortTip = "Soi thấu màu sắc và hình dáng thật của chậu hoa đang đặt trên bàn (Hồi: 2 lượt khách).",
                    MerchantPitch = "Thấu kính mài từ pha lê biên giới, giúp nhìn xuyên qua lớp sương nhiễu thị giác.",
                    Price = 0,
                    IsOwned = true,
                    IsConsumable = false,
                    CooldownMax = 2,
                    CurrentCooldown = 0
                },
                new SubItemDef
                {
                    Id = "QuillPen",
                    Name = "Bút Lông Ngỗng",
                    HoverShortTip = "Chép ghi chú vĩnh viễn vào trang cuối Dược Điển (1 lần/ngày).",
                    MerchantPitch = "Mực từ lông ngỗng này không bao giờ bị bóng tối trong Dược Điển nuốt mất.",
                    Price = 0,
                    IsOwned = true,
                    IsConsumable = false,
                    DailyChargesMax = 1,
                    DailyChargesLeft = 1
                },
                new SubItemDef
                {
                    Id = "MintDrops",
                    Name = "Thuốc Nhỏ Bạc Hà",
                    HoverShortTip = "Tạm thời thông mũi (khứu giác) hoặc thông tai (thính giác) cho chậu hoa hiện tại.",
                    MerchantPitch = "Chiết xuất bạc hà núi tuyết, chỉ một giọt là đánh thức khứu giác hoặc thính giác đang tê liệt.",
                    Price = 10,
                    IsOwned = false,
                    IsConsumable = true,
                    StockCount = 0
                },
                new SubItemDef
                {
                    Id = "MedicatedOil",
                    Name = "Dầu Gió Thảo Mộc",
                    HoverShortTip = "Làm ấm đầu ngón tay, tạm thời hồi phục xúc giác cho chậu hoa hiện tại.",
                    MerchantPitch = "Thoa lên đầu ngón tay để xua tan cơn tê cóng, giúp cậu cảm nhận lại từng thớ lá.",
                    Price = 10,
                    IsOwned = false,
                    IsConsumable = true,
                    StockCount = 0
                },
                new SubItemDef
                {
                    Id = "BlottingPaper",
                    Name = "Giấy Thấm Mực Cổ",
                    HoverShortTip = "Hút sạch vết mực đen ăn mòn chữ trên trang Dược Điển đang mở.",
                    MerchantPitch = "Loại giấy bổi cổ xưa hút sạch thứ mực đen trào ngược trong cuốn Dược Điển.",
                    Price = 14,
                    IsOwned = false,
                    IsConsumable = true,
                    StockCount = 0
                },
                new SubItemDef
                {
                    Id = "BrassChime",
                    Name = "Chuông Gió Đồng Thau",
                    HoverShortTip = "Xua tan sự đứt quãng trong lời khách nói, nhưng khiến cảnh vật nhạt màu đi (1 lần/ngày).",
                    MerchantPitch = "Tiếng chuông đồng xua tan sự hỗn loạn ngôn từ, nhưng đổi lại thế giới quanh cậu sẽ phai nhạt sắc màu.",
                    Price = 0,
                    IsOwned = false,
                    IsConsumable = false,
                    DailyChargesMax = 1,
                    DailyChargesLeft = 1
                }
            };
        }
    }
}