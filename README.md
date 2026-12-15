# Mayor: Absolute Authority

Mod mở rộng quyền điều hành thị trấn trong Stardew Valley 1.6.15.2, tương thích mục tiêu SMAPI Android 4.3.2.x.

## Phiên bản 1.1.2
- Chặn phím M của bản đồ gốc; chỉ mở bảng thị trưởng sau khi người chơi nhả phím, tránh menu lóe lên rồi tự đóng.
- Nếu một menu khác đang mở, phím M không ghi đè menu đó.

## Phiên bản 1.1.0
- Phím **M** mở bảng điều hành dạng menu có nút bấm.
- Không cần nhập lệnh trong chat hoặc SMAPI Console để dùng chức năng.
- Menu chia thành các khu vực: Quan chức, Kinh tế, Chính sách, Phù phép và Sắc lệnh.
- Bổ nhiệm NPC qua danh sách chọn trực tiếp, có phân trang.
- Điều khiển thuế, mức thuế, đóng góp quỹ, trợ cấp, phúc lợi và hồi phục bằng nút.
- Bật/tắt tự phù phép hoặc thực hiện phù phép ngay trong menu.
- Giữ nguyên dữ liệu save của các phiên bản trước.

## Cách sử dụng
1. Cài mod và tải một bản lưu.
2. Nhấn **M** để mở Văn phòng Thị trưởng.
3. Chọn từng khu vực bằng các nút lựa chọn trong game.
4. Dùng nút quay lại hoặc Trang chính để điều hướng.

## Các khu vực chức năng
- **Quan chức:** bổ nhiệm NPC vào các chức vụ Phó thị trưởng, Nông nghiệp, Khai khoáng, Ngư nghiệp và Cộng đồng.
- **Kinh tế:** bật/tắt thuế, chọn tỷ lệ 5% hoặc 10%, đóng góp 1.000g/5.000g và cấp trợ cấp 1.000g.
- **Chính sách:** bật/tắt trợ cấp phúc lợi, hồi phục năng lượng; luân phiên mức trợ cấp 0g/500g/1.000g.
- **Phù phép:** bật/tắt tự phù phép hoặc chạy thủ công.
- **Sắc lệnh:** ban hành/thu hồi lời chào thị trưởng đầu ngày.
- **Chức danh:** chuyển giữa “Thị trưởng” và “Thị trưởng tối cao”.

## Giới hạn hiện tại
- Bổ nhiệm NPC hiện lưu chức vụ trong modData; chưa thay đổi lịch trình hoặc AI gốc.
- Thuế dựa trên biến động vàng ròng của người chơi, không phân biệt doanh thu từng cửa hàng/NPC.
- Chưa xây dựng hoặc cải tạo công trình trong thị trấn.
- Lewis chưa bị thay khỏi vai trò cốt truyện.
- Cấp phù phép 255 chưa được triển khai; mod dùng phù phép hợp lệ có sẵn trong game.
- Chưa tích hợp tab riêng vào CJB Cheats Menu.
- Menu dùng hộp lựa chọn gốc của Stardew Valley; chưa phải giao diện đồ họa tùy biến hoàn toàn.

## Kiểm thử
CI build thành công là bước kiểm tra biên dịch. Cần kiểm thử trực tiếp trong game Android: mở menu bằng M, đi qua từng trang, bổ nhiệm NPC, thay đổi thuế/chính sách và xác nhận dữ liệu vẫn còn sau khi lưu rồi tải lại.
