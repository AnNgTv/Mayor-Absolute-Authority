# Mayor: Absolute Authority

Mod mở rộng vai trò thị trưởng cho Stardew Valley, phát triển riêng cho AnNgTv.

## Bản 0.4.0
- Bảng điều hành mở bằng phím M hoặc lệnh `/mayor`.
- Đổi chức danh: `/mayor title <chức danh>`.
- Bổ nhiệm/bãi nhiệm hồ sơ chức vụ: `/mayor appoint <chức vụ> <tên>` và `/mayor dismiss <chức vụ>`.
- Sổ ngân sách riêng: `/mayor budget add|spend <số tiền> [lý do]`.
- Quản lý sắc lệnh: `/mayor decree list`, `add <id> <tên>`, `toggle <id>`, `remove <id>`.
- Sắc lệnh đặc biệt `welcome` bật/tắt lời chào thị trưởng đầu ngày.
- Chức vụ, ngân sách, giao dịch và sắc lệnh được lưu theo từng bản save.

## Giới hạn hiện tại
- Sắc lệnh tùy chỉnh là hồ sơ quản trị có trạng thái bật/tắt; chưa tự áp dụng thuế, giá bán, lịch NPC hoặc thay đổi gameplay khác.
- Sổ ngân sách không tự cộng/trừ vàng người chơi.
- Lewis chưa bị thay khỏi vai trò cốt truyện.
- Chưa có quyền xây dựng, thuế thực tế, điều khiển NPC hoặc lịch lễ hội.
- Enchant cấp 255 chưa được triển khai; cần xác minh API enchant của Stardew 1.6 trước khi can thiệp.
- Chưa tích hợp tab riêng vào CJB Cheats Menu.
- Chưa kiểm thử trực tiếp trên SMAPI Android 4.3.2.3.

## Mục tiêu tương thích
- Stardew Valley 1.6.15.2.
- SMAPI Android 4.3.2.3 ưu tiên kiểm thử.
- .NET 6.0.
- Build trên GitHub Actions.

## Cài đặt
Giải nén ZIP vào thư mục `Mods`. Sao lưu save và thử trên bản sao trước khi dùng save chính.
