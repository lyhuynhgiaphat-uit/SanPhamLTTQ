/*
using System.Collections.Generic;
using System.Drawing;

namespace RitualFlowerShop_V5
{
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

        public static CustomerDef CreateCustomer(string name, PlantDef targetPlant, Color coat)
        {
            string naturalSpeech, corruptedSpeech, chimeDirectSpeech, statusDesc, itemDesc;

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
    }
}
*/