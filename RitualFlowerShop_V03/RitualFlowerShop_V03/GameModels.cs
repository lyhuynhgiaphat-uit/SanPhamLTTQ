using System.Collections.Generic;
using System.Drawing;

namespace RitualFlowerShop_V03
{
    public class PlantDef
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Purpose { get; set; }
        public string LookDesc { get; set; }
        public string SmellDesc { get; set; }
        public string SoundDesc { get; set; }
        public string TouchDesc { get; set; }
        public string PotType { get; set; }
        public Color FlowerColor { get; set; }
        public bool IsTextCorrupted { get; set; } = false;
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
        public string FullDialogue { get; set; }
        public string CorruptedDialogue { get; set; }
        public bool IsDialogueCorrupted { get; set; } = false;
        public bool IsDialogueRestored { get; set; } = false;
        public string RequiredPlantId { get; set; }
        public string HintPurpose { get; set; }
        public string InspectStatus { get; set; }   // Trạng thái quan sát được khi bấm vào khách
        public string CarriedItem { get; set; }     // Đồ vật khách mang theo
        public Color CoatColor { get; set; }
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

    public class SavedLetter
    {
        public string Title { get; set; }
        public string ShortLabel { get; set; }
        public string Content { get; set; }
    }

    public static class GameDatabase
    {
        public static List<PlantDef> GetAllPlants() => new List<PlantDef>
        {
            new PlantDef {
                Id = "DangTieu", Name = "Hoa Đăng Tiêu Bạc",
                Purpose = "Dẫn lối ký ức lạc (Giúp tìm lại tên người đã khuất).",
                LookDesc = "Chậu đất nung nứt. Hoa đèn lồng trắng ngà rủ xuống, ĐÚNG 4 cánh khép kín.",
                SmellDesc = "Mùi hương trầm cũ và sáp nến ấm áp.",
                SoundDesc = "Lắc nhẹ nghe tiếng chuông bạc ngân thanh thoát.",
                TouchDesc = "Cánh hoa mát lạnh và mịn như lụa ướt.",
                PotType = "clay", FlowerColor = Color.FromArgb(235, 232, 220)
            },
            new PlantDef {
                Id = "ChuongMu", Name = "Hoa Chuông Mù",
                Purpose = "Gây mê tạm thời (Xoa dịu cơn đau thể xác kịch phát).",
                LookDesc = "Chậu đất nung nứt. Hoa chuông vàng nhạt hướng lên trên, 5 cánh xòe tròn.",
                SmellDesc = "Mùi phấn hoa hăng nồng gây choáng nhẹ.",
                SoundDesc = "Rỗng ruột, không phát ra tiếng vang khi lắc.",
                TouchDesc = "Cánh hoa dày, hơi dính nhựa ở mép.",
                PotType = "clay", FlowerColor = Color.FromArgb(240, 225, 140)
            },
            new PlantDef {
                Id = "NgaiTro", Name = "Hoa Ngải Tro",
                Purpose = "Thanh tẩy ám ảnh (Xua tan bóng ma bám theo người sống).",
                LookDesc = "Chậu sứ xám. Lá dài có MÉP RĂNG CƯA sắc nhọn, hoa xám tro rủ xuống.",
                SmellDesc = "Mùi khói bếp lạnh và gỗ cháy tàn.",
                SoundDesc = "Lá cọ vào nhau kêu sột soạt như giấy khô.",
                TouchDesc = "Bề mặt lá phủ bụi tro mịn, ráp nhẹ ở viền răng cưa.",
                PotType = "porcelain", FlowerColor = Color.FromArgb(165, 170, 178)
            },
            new PlantDef {
                Id = "TuyetMu", Name = "Hoa Tuyết Mù",
                Purpose = "Hạ sốt hàn khí (Chữa chứng phát cuồng do nhiễm lạnh sương đêm).",
                LookDesc = "Chậu sứ xám. Lá dài MÉP TRƠN NHẴN hoàn toàn, hoa trắng bạc rủ xuống.",
                SmellDesc = "Không mùi, chỉ thấy hơi lạnh buốt sống mũi.",
                SoundDesc = "Im lìm tuyệt đối ngay cả khi rung mạnh.",
                TouchDesc = "Lá trơn tuột và lạnh buốt như mảnh băng mỏng.",
                PotType = "porcelain", FlowerColor = Color.FromArgb(205, 215, 225)
            },
            new PlantDef {
                Id = "GaiMatMeo", Name = "Hoa Gai Mắt Mèo",
                Purpose = "Nhìn thấu lời dối trá (Phá giải bùa mê hoặc ảo giác).",
                LookDesc = "Chậu đá đen vuông. Thân gỗ không lá, GAI QUẶP XUỐNG đất, hoa đỏ thẫm nhụy dọc.",
                SmellDesc = "Mùi sắt rỉ sét pha lẫn mùi mưa đêm.",
                SoundDesc = "Thân gỗ cứng gõ vào chậu đá kêu cộc cộc trầm đục.",
                TouchDesc = "Đầu gai quặp xuống nên vuốt từ trên xuống không bị đâm.",
                PotType = "stone", FlowerColor = Color.FromArgb(155, 25, 35)
            },
            new PlantDef {
                Id = "HongDai", Name = "Hoa Hồng Dại Độc",
                Purpose = "Gây ngủ sâu không mộng mị (Dùng cho người mất ngủ kinh niên).",
                LookDesc = "Chậu đá đen vuông. Thân gỗ không lá, GAI CHĨA LÊN trời, hoa đỏ tươi cánh xoăn.",
                SmellDesc = "Mùi ngọt gắt như mật ong lên men.",
                SoundDesc = "Tiếng rít gió khẽ qua các kẽ gai nhọn.",
                TouchDesc = "Gai chĩa ngược cực sắc, chạm nhẹ là rớm máu.",
                PotType = "stone", FlowerColor = Color.FromArgb(215, 45, 65)
            },
            new PlantDef {
                Id = "VongUu", Name = "Hoa Vong Ưu",
                Purpose = "Cắt đứt nỗi đau buồn (Xóa bỏ một ký ức đau khổ cụ thể).",
                LookDesc = "Chậu sứ xám. Thân ống rỗng KHÔNG CÓ LÁ, hoa xanh lam 3 cánh nhọn tam giác.",
                SmellDesc = "Mùi nước mưa đọng trên mái ngói cũ.",
                SoundDesc = "Thổi nhẹ qua thân ống nghe tiếng sáo trầm buồn.",
                TouchDesc = "Thân ống phình mềm, bóp nhẹ thấy rỗng bên trong.",
                PotType = "porcelain", FlowerColor = Color.FromArgb(100, 150, 235)
            },
            new PlantDef {
                Id = "LeBiec", Name = "Hoa Lệ Biếc",
                Purpose = "Khơi gợi nước mắt (Giải tỏa uất ức dồn nén trong lồng ngực).",
                LookDesc = "Chậu sứ xám. Thân mảnh CÓ 2 LÁ NHỎ sát gốc, hoa xanh lam 4 cánh tròn.",
                SmellDesc = "Mùi muối biển mặn chát.",
                SoundDesc = "Nghe tiếng nước tí tách bên trong bầu hoa.",
                TouchDesc = "Cánh hoa ẩm ướt như luôn đọng sương.",
                PotType = "porcelain", FlowerColor = Color.FromArgb(120, 175, 245)
            },
            new PlantDef {
                Id = "ThuyTinh", Name = "Hoa Thủy Tinh Thảo",
                Purpose = "Kết nối linh hồn (Cho phép trò chuyện ngắn với người đã mất).",
                LookDesc = "Chậu đất nung. RỄ TRẮNG TRỒI LÊN mặt đất, hoa 6 cánh trong suốt pha lê.",
                SmellDesc = "Mùi ozone thanh khiết sau cơn giông.",
                SoundDesc = "Cánh hoa va vào nhau kêu leng keng như thủy tinh.",
                TouchDesc = "Cứng và sắc cạnh như mảnh pha lê mỏng.",
                PotType = "clay", FlowerColor = Color.FromArgb(135, 235, 215)
            },
            new PlantDef {
                Id = "BangTam", Name = "Hoa Băng Tâm",
                Purpose = "Giữ bình tĩnh tuyệt đối (Trấn an tinh thần trước nỗi sợ hãi).",
                LookDesc = "Chậu đất nung. Mặt đất phẳng KHÔNG LỘ RỄ, hoa 6 cánh trắng đục như sữa.",
                SmellDesc = "Mùi bạc hà hoang dã thoang thoảng.",
                SoundDesc = "Tiếng rạn nứt rất khẽ như băng đang đông lại.",
                TouchDesc = "Mịn như sáp nến và tỏa hơi mát dịu.",
                PotType = "clay", FlowerColor = Color.FromArgb(230, 245, 245)
            },
            new PlantDef {
                Id = "TanTro", Name = "Hoa Tàn Tro Đỏ",
                Purpose = "Hồi sinh hơi ấm (Cứu người kiệt sức nơi vùng biên giới lạnh giá).",
                LookDesc = "Chậu đá đen. LÁ KIM mảnh, hoa đỏ cam VIỀN CHÁY ĐEN và nhụy rỗng.",
                SmellDesc = "Mùi lưu huỳnh ấm và gỗ thông cháy.",
                SoundDesc = "Tiếng nổ lép bép cực nhỏ như than hồng.",
                TouchDesc = "Bầu hoa ấm nóng rõ rệt khi áp lòng bàn tay vào.",
                PotType = "stone", FlowerColor = Color.FromArgb(235, 85, 35)
            },
            new PlantDef {
                Id = "HuyetDu", Name = "Hoa Huyết Dụ Rừng",
                Purpose = "Cầm máu vết thương sâu (Dùng cho thợ rèn và lính gác đêm).",
                LookDesc = "Chậu đá đen. HAI LÁ BẢN TO, hoa đỏ san hô có nhụy vàng phình to giữa.",
                SmellDesc = "Mùi nhựa cây đắng ngắt và đất ẩm.",
                SoundDesc = "Lá bản to vỗ vào nhau phát tiếng bồm bộp.",
                TouchDesc = "Nhụy vàng tiết ra chất bột mịn bám đầu ngón tay.",
                PotType = "stone", FlowerColor = Color.FromArgb(230, 105, 85)
            }
        };

        public static List<SubItemDef> GetDefaultSubItems() => new List<SubItemDef>
        {
            new SubItemDef {
                Id = "PrismLens", Name = "Kính Lọc Quang Phổ",
                HoverShortTip = "Kính Lọc Quang Phổ: Hồi màu sắc thật của chậu hoa (Chống mù màu).",
                MerchantPitch = "Kính Lọc Quang Phổ: Xuyên qua lớp sương mù thị giác, trả lại màu sắc nguyên bản cho một chậu hoa.",
                Price = 0, IsOwned = true, IsConsumable = false, StockCount = 0,
                CooldownMax = 1, CurrentCooldown = 0, DailyChargesMax = -1, DailyChargesLeft = -1
            },
            new SubItemDef {
                Id = "QuillPen", Name = "Bút Lông Ngỗng",
                HoverShortTip = "Bút Lông Ngỗng: Ghi chú tay bất tử vào lề Dược Điển (Tối đa 2 dòng/ngày).",
                MerchantPitch = "Bút Lông Ngỗng: Mực ngỗng trời không bao giờ bị bóng tối trong sổ ăn mòn.",
                Price = 0, IsOwned = true, IsConsumable = false, StockCount = 0,
                CooldownMax = 0, CurrentCooldown = 0, DailyChargesMax = 2, DailyChargesLeft = 2
            },
            new SubItemDef {
                Id = "MintDrops", Name = "Thuốc Nhỏ Bạc Hà",
                HoverShortTip = "Thuốc Nhỏ Bạc Hà (Tiêu hao): Hồi phục mũi và tai, mở khóa lại Ngửi & Nghe.",
                MerchantPitch = "Thuốc Nhỏ Bạc Hà — 12 Xu một lọ. Nhỏ vào mũi và tai để xua khói độc nghi lễ, giúp ngươi ngửi và nghe lại rõ ràng trên một chậu hoa.",
                Price = 12, IsOwned = false, IsConsumable = true, StockCount = 0,
                CooldownMax = 0, CurrentCooldown = 0, DailyChargesMax = -1, DailyChargesLeft = -1
            },
            new SubItemDef {
                Id = "MedicatedOil", Name = "Dầu Gió",
                HoverShortTip = "Dầu Gió (Tiêu hao): Xoa ấm đầu ngón tay, mở khóa lại nút Chạm bị tê liệt.",
                MerchantPitch = "Dầu Gió — 15 Xu một chai. Xoa lên đầu ngón tay tê cứng để đánh thức lại xúc giác khi chạm vào cây.",
                Price = 15, IsOwned = false, IsConsumable = true, StockCount = 0,
                CooldownMax = 0, CurrentCooldown = 0, DailyChargesMax = -1, DailyChargesLeft = -1
            },
            new SubItemDef {
                Id = "BlottingPaper", Name = "Giấy Thấm Mực Cổ",
                HoverShortTip = "Giấy Thấm Mực Cổ (Tiêu hao): Hút sạch vết mực đen che chữ trên trang sách đang mở.",
                MerchantPitch = "Giấy Thấm Mực Cổ — 18 Xu một tờ. Đặt lên trang sách bị mực đen trào ngược, nó sẽ hút cạn bóng tối che mặt chữ.",
                Price = 18, IsOwned = false, IsConsumable = true, StockCount = 0,
                CooldownMax = 0, CurrentCooldown = 0, DailyChargesMax = -1, DailyChargesLeft = -1
            },
            new SubItemDef {
                Id = "BrassChime", Name = "Chuông Gió Đồng Thau",
                HoverShortTip = "Chuông Gió Đồng Thau: Khôi phục từ khóa bị mất trong câu thoại của khách (1 lần/ngày).",
                MerchantPitch = "Chuông Gió Đồng Thau: Tiếng chuông xua tan sự mất nghĩa trong lời nói của khách.",
                Price = 0, IsOwned = false, IsConsumable = false, StockCount = 0,
                CooldownMax = 0, CurrentCooldown = 0, DailyChargesMax = 1, DailyChargesLeft = 1
            }
        };
    }
}