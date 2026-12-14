# Mayor: Absolute Authority

Mod mở rộng vai trò thị trưởng cho Stardew Valley, phát triển riêng cho AnNgTv.

## Bản 0.5.0
- Bảng điều hành mở bằng phím M hoặc lệnh /mayor.
- Đổi chức danh: /mayor title <chức danh>.
- Bổ nhiệm/bãi nhiệm hồ sơ chức vụ: /mayor appoint <chức vụ> <tên> và /mayor dismiss <chức vụ>.
- Sổ ngân sách riêng: /mayor budget add|spend <số tiền> [lý do].
- Thuế thực tế theo ngày: /mayor tax on|off|status.
- Tùy chỉnh tỷ lệ: /mayor tax rate <0-100>, phí cố định: /mayor tax flat <vàng>, trần thuế: /mayor tax cap <vàng>.
- Thuế tính trên phần tăng vàng ròng so với mốc đầu ngày trước, cộng phí cố định; chỉ thu khi chuyển sang ngày mới.
- Thuế được trừ từ vàng người chơi và chuyển vào ngân sách thị trấn. Mặc định thuế tắt.
- Chống thu trùng khi tải lại cùng ngày; thiết lập thuế và mốc đối chiếu lưu theo từng save.
- Quản lý sắc lệnh và sắc lệnh welcome bật/tắt lời chào đầu ngày.

## Giới hạn hiện tại
- Thuế tính theo biến động vàng ròng của người chơi, không phải hệ thống thuế riêng từng cửa hàng/NPC.
- Sắc lệnh tùy chỉnh là hồ sơ quản trị; chưa tự áp dụng hiệu ứng gameplay.
- Lewis chưa bị thay khỏi vai trò cốt truyện.
- Chưa có quyền xây dựng, điều khiển NPC hoặc lịch lễ hội.
- Enchant cấp 255 chưa được triển khai; cần xác minh API Stardew 1.6.
- Chưa tích hợp tab riêng vào CJB Cheats Menu.
- Chưa kiểm thử trực tiếp trên SMAPI Android 4.3.2.3.

## Mục tiêu tương thích
- Stardew Valley 1.6.15.2, SMAPI Android 4.3.2.3 ưu tiên kiểm thử, .NET 6.0.
- Build trên GitHub Actions.

## Cài đặt
Giải nén ZIP vào thư mục Mods. Thuế mặc định tắt. Sao lưu save và thử trên bản sao trước khi dùng save chính.
