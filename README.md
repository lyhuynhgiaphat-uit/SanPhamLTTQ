# SanPhamLTTQ

## Thông tin nhóm
- Lý Huỳnh Gia Phát — 25521362
- Mai Anh Tuấn — 25522011
- Nguyễn Đăng Trường Sơn — 25521596

## Thông tin sản phẩm
**Trò chơi:** Tiệm hoa bên bờ quên lãng (Ritual Flower Shop V5)

### Tổng quan Gameplay
- Trò chơi vận hành theo vòng lặp **3 ngày/đêm** với cơ chế quản lý tiệm hoa nghi lễ kết hợp yếu tố kinh dị tâm lý nhẹ.
- Người chơi đọc thư đầu ngày, mở tủ chọn chậu hoa đặt lên bàn làm việc, đối chiếu **Dược Điển Biên Giới** và sử dụng các giác quan (**Ngửi**, **Chạm**, **Nghe**) cùng vật phẩm hỗ trợ để giao đúng hoa trước khi hết giờ.
- Giao đúng nhận Xu để mua vật phẩm ở **Đêm Thương Nhân** (cuối Ngày 1 và Ngày 2); giao sai hoặc hết giờ tăng sai phạm (vượt ngưỡng sẽ dẫn đến Game Over).
- Qua mỗi lượt, **Thuế Nhận Thức** làm suy giảm các giác quan (debuff Mắt cấp 1 đen trắng, cấp 2 nhiễu/glitch, cùng các hiệu ứng giác quan khác), và **Ngày 3** có 14 khách, Bùa Hộ Mệnh, cơ chế **Ăn mòn Ngôn ngữ**, giao kèo Chìa Khóa Tiệm (ngưỡng 120 Xu) cùng **4 nhánh kết cục** (True, Secret, Bad, Normal).
- Hỗ trợ lưu/tải 3 slot (`.sav`), ghi chú cho từng chậu hoa và ghi chú vĩnh viễn.

### Công nghệ
1. Ngôn ngữ C#
2. Windows Forms (WinForms)
3. .NET 8 (GDI+ tùy biến, JSON, WinMM API cho âm thanh)

### Yêu cầu hệ thống
1. Hệ điều hành Windows
2. .NET 8 SDK
3. Visual Studio 2022 (workload `.NET desktop development`; Có thể mở tham khảo trên VS 2019 tùy cấu hình project)

### Cách chạy
1. Tải hoặc clone dự án về máy.
2. Đảm bảo thư mục `Assets/` và `Sounds/` được sao chép đầy đủ ra thư mục build.
3. Mở file `.sln` bằng Visual Studio và nhấn `F5` để chạy.

## Link GitHub
https://github.com/lyhuynhgiaphat-uit/SanPhamLTTQ.git
