# Mayor: Absolute Authority

Mod mở rộng vai trò thị trưởng cho Stardew Valley, phát triển riêng cho AnNgTv.

## Bản bảo trì 1.0.2
- Sửa xuống dòng trong bảng điều hành để nội dung dễ đọc.
- Đồng bộ dấu chức vụ khi thay NPC giữ chức hoặc chuyển NPC sang chức vụ khác.
- Cấu hình mặc định bật tự phù phép, đúng với mô tả trong game và README.
- Đăng ký lệnh chat gốc của Stardew Valley: dùng trực tiếp `/mayor` trong khung chat, không cần mod Chat Commands.
- Phản hồi của lệnh chat hiển thị ngay trong khung chat; lệnh SMAPI Console `mayor` vẫn được giữ.
- Sửa quy trình GitHub Actions: build trên main/PR, chỉ phát hành khi push tag phiên bản mới.
- Không thay đổi cấu trúc dữ liệu save của bản 1.0.0.

## Tính năng hiện có
- Bảng điều hành mở bằng phím M (có thể đổi trong config) hoặc gõ `/mayor` trong khung chat.
- `/mayor help` liệt kê đầy đủ lệnh quản trị.
- Chức danh và hồ sơ bổ nhiệm: `/mayor title`, `/mayor appoint`, `/mayor dismiss`.
- Ngân sách thị trấn lưu riêng theo từng bản save.
- Thuế theo ngày: `/mayor tax on|off|status|rate|flat|cap`. Thuế mặc định tắt.
- Thuế tính theo phần tăng vàng ròng so với mốc đối chiếu, có phí cố định và giới hạn mỗi ngày.
- Thuế thực thu được trừ từ ví người chơi và chuyển vào ngân sách.
- Đóng góp quỹ: `/mayor fund donate <số vàng>`.
- Trợ cấp từ quỹ: `/mayor fund grant <số vàng> [lý do]`.
- Chính sách phúc lợi: `/mayor policy welfare on|off`. Khi bật, quỹ cấp 100g vào đầu ngày nếu đủ ngân sách.
- Chính sách y tế: `/mayor policy recovery on|off`. Khi bật, hồi phục thêm 25 năng lượng vào đầu ngày.
- Bổ nhiệm NPC bằng `/mayor appoint <chức vụ> <tên NPC>`; bãi nhiệm bằng `/mayor dismiss <chức vụ>`; xem danh sách bằng `/mayor officials`.
- Chức vụ được gắn vào `modData` của NPC và đồng bộ khi tải save/đầu ngày. Lịch trình và AI gốc chưa bị chỉnh sửa.
- Tự động phù phép công cụ nông trại chưa có phù phép; bật/tắt bằng `/mayor enchant on|off`, xem bằng `/mayor enchant status`, chạy thủ công bằng `/mayor enchant now`.
- Sắc lệnh welcome bật/tắt lời chào thị trưởng đầu ngày; sắc lệnh tùy chỉnh khác chỉ lưu hồ sơ.

## Giới hạn hiện tại
- Thuế dựa trên biến động vàng ròng của người chơi, không phân biệt doanh thu từng cửa hàng/NPC.
- Chưa xây dựng/cải tạo công trình trong thị trấn.
- Lewis chưa bị thay khỏi vai trò cốt truyện.
- Chức vụ bổ nhiệm hiện chỉ là hồ sơ, chưa thay đổi lịch hoặc AI NPC.
- Cấp phù phép 255 chưa được triển khai; mod dùng phù phép hợp lệ có sẵn trong game.
- Chưa tích hợp tab riêng vào CJB Cheats Menu.
- Lệnh chat gốc dùng API ChatCommands của Stardew Valley 1.6; vẫn cần kiểm thử trực tiếp trên Android sau khi cài bản mới.

## Mục tiêu tương thích
- Stardew Valley 1.6.15.2
- SMAPI Android 4.3.2.3
- .NET 6.0
- Build qua GitHub Actions.

## Cài đặt và kiểm thử
Giải nén ZIP vào thư mục Mods. Sao lưu save và thử trên bản sao trước khi dùng save chính. Sau khi cài, kiểm tra SMAPI có nạp mod không, mở khung chat và gõ `/mayor`, thử `/mayor help` và các lệnh trên một save phụ và gửi log nếu có lỗi.
