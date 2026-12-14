# Mayor: Absolute Authority

Mod mở rộng vai trò thị trưởng cho Stardew Valley, phát triển riêng cho AnNgTv.

## Mục tiêu tương thích
- Stardew Valley 1.6.15.2 (Android là nền tảng ưu tiên kiểm thử).
- SMAPI Android 4.3.2.3.
- .NET 6.0.
- Biên dịch bằng GitHub Actions; không cần cài SDK hoặc Terminal trên điện thoại.

## Bản 0.1.0
Đây là **bản nền thử nghiệm**, chưa phải bản mod hoàn chỉnh:
- Có manifest và cấu hình riêng.
- Lệnh `/mayor` mở bảng điều hành nền.
- Phím mở menu mặc định: `M`.
- Hiển thị lời chào thị trưởng khi bắt đầu ngày mới.
- Chưa thay Lewis khỏi vai trò cốt truyện.
- Chưa triển khai quyền quản lý NPC, kinh tế, công trình hoặc enchant +255.

## Kế hoạch phát triển
1. Xác minh API và hành vi trên SMAPI Android 4.3.2.3.
2. Xây hệ thống chức danh/quyền thị trưởng, có lưu dữ liệu riêng và cơ chế an toàn cho save.
3. Bảng điều hành, sắc lệnh, hội đồng và quản lý NPC.
4. Kinh tế, ngân sách, công trình và sự kiện thị trấn.
5. Nghiên cứu cơ chế enchant thực tế của Stardew 1.6; không giả định vanilla hỗ trợ cấp enchant 255.
6. Đánh giá khả năng tích hợp CJB Cheats Menu. CJB không mặc định cung cấp API thêm tab tùy ý, nên không chỉnh sửa trực tiếp mod CJB.

## Build
GitHub Actions chạy khi push lên `main`, sau đó đóng gói ZIP làm artifact. Bản phát hành chỉ được tạo sau khi build thành công.

## Cài đặt
Giải nén thư mục mod vào `Mods` của SMAPI. Sao lưu save và thử trên bản sao trước khi dùng save chính.
