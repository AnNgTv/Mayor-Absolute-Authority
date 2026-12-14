# Mayor: Absolute Authority

Mod mở rộng vai trò thị trưởng cho Stardew Valley, phát triển riêng cho AnNgTv.

## Bản 1.0.0
- Bảng điều hành mở bằng phím M (có thể đổi trong config) hoặc lệnh /mayor. Bảng hiển thị trạng thái ngân sách, thuế, chính sách, tự phù phép và quan chức.
- `/mayor help` liệt kê đầy đủ lệnh quản trị.
- Chức danh và hồ sơ bổ nhiệm: /mayor title, /mayor appoint, /mayor dismiss.
- Ngân sách thị trấn lưu riêng theo từng bản save.
- Thuế theo ngày: /mayor tax on|off|status|rate|flat|cap. Thuế mặc định tắt.
- Thuế được tính theo phần tăng vàng ròng so với mốc đối chiếu, có phí cố định và giới hạn mỗi ngày.
- Thuế thực thu được trừ từ ví người chơi và chuyển vào ngân sách.
- Đóng góp quỹ: /mayor fund donate <số vàng>.
- Trợ cấp từ quỹ: /mayor fund grant <số vàng> [lý do]. Tiền được chuyển thật giữa ngân sách và ví người chơi.
- Giao dịch thuế, đóng góp và trợ cấp được ghi vào lịch sử ngân sách.
- Chính sách phúc lợi: `/mayor policy welfare on|off`. Khi bật, quỹ tự cấp 100g vào đầu ngày nếu đủ ngân sách.
- Chính sách y tế: `/mayor policy recovery on|off`. Khi bật, hồi phục thêm 25 năng lượng vào đầu ngày.
- Xem trạng thái: `/mayor policy status`. Hai chính sách mặc định tắt; khoản phúc lợi chuyển vàng thật từ quỹ sang ví.
- Bổ nhiệm NPC thật bằng `/mayor appoint <chức vụ> <tên NPC>`; NPC phải tồn tại trong dữ liệu nhân vật.
- Bãi nhiệm bằng `/mayor dismiss <chức vụ>`; xem danh sách và trạng thái xác thực bằng `/mayor officials`.
- Chức vụ được gắn vào `modData` của NPC và được đồng bộ lại khi tải save/đầu ngày. Lịch trình và AI gốc chưa bị chỉnh sửa.
- Tự động phù phép công cụ nông trại chưa có phù phép vào đầu ngày; có thể bật/tắt bằng `/mayor enchant on|off`, xem trạng thái bằng `/mayor enchant status`, hoặc chạy thủ công bằng `/mayor enchant now`.
- Chỉ áp dụng phù phép hợp lệ có sẵn trong game cho rìu, cuốc, vòi tưới, cần câu và chảo; không tự thay phù phép đang có.
- Sắc lệnh welcome bật/tắt lời chào thị trưởng đầu ngày; các sắc lệnh tùy chỉnh khác vẫn là hồ sơ quản trị.

## Giới hạn hiện tại
- Thuế dựa trên biến động vàng ròng của người chơi, không phân biệt doanh thu từng cửa hàng/NPC.
- Chưa xây dựng/cải tạo công trình trong thị trấn.
- Lewis chưa bị thay khỏi vai trò cốt truyện.
- Chức vụ bổ nhiệm hiện chỉ là hồ sơ, chưa thay đổi lịch hoặc AI NPC.
- Cấp phù phép 255 chưa được triển khai. Mod chỉ chọn phù phép hợp lệ của game và không thay đổi cấp độ phù phép.
- Chưa tích hợp tab riêng vào CJB Cheats Menu; dùng bảng điều hành tích hợp và lệnh SMAPI.
- Chưa kiểm thử trực tiếp trên SMAPI Android 4.3.2.3.

## Trạng thái v1.0.0\nĐây là mốc phát hành 1.0.0 của dự án. Các tính năng được mô tả ở trên đã được biên dịch qua GitHub Actions; vẫn cần kiểm thử trực tiếp trong game và trên SMAPI Android trước khi xác nhận tương thích runtime.\n\n## Mục tiêu tương thích
Stardew Valley 1.6.15.2, SMAPI Android 4.3.2.3 ưu tiên kiểm thử, .NET 6.0. Build bằng GitHub Actions.

## Cài đặt
Giải nén ZIP vào thư mục Mods. Sao lưu save và thử trên bản sao trước khi dùng save chính.
