# Hướng dẫn sử dụng hệ thống bệnh viện

## Khởi động

1. Khởi động PostgreSQL.
2. Chạy Identity (`https://localhost:7001`), API (`https://localhost:7002`) và BFF (`https://localhost:7003`).
3. Chạy Admin Portal (`http://localhost:5173`), Patient Portal (`http://localhost:5174`) hoặc ứng dụng Windows Desktop.
4. Kiểm tra Swagger tại `https://localhost:7002/swagger`.

## Tài khoản Development

- Quản trị web/desktop: `admin@hospital.local` / `Admin@123456`.
- Bệnh nhân: `user@hospital.local` / `User@1234567`.
- Swagger/API: `apitest@hospital.local` / `ApiTest@123456`.

Các tài khoản này chỉ dùng ở môi trường Development và được tạo tự động khi Identity khởi động.

## Admin Portal

Mở địa chỉ 5173, chọn đăng nhập, nhập tài khoản quản trị và hoàn tất trang Identity. Dashboard hiển thị số liệu thật. Chọn nhóm chức năng ở menu trái để tìm kiếm, xem, thêm, sửa hoặc xóa dữ liệu; xác nhận kỹ trước khi xóa.

## Patient Portal

Mở địa chỉ 5174 và đăng nhập bằng tài khoản bệnh nhân. Người dùng có thể xem tổng quan, lịch hẹn, hồ sơ lâm sàng, đơn thuốc, kết quả xét nghiệm, hóa đơn/thanh toán, bảo hiểm, thông báo và tài liệu theo quyền được cấp.

## Windows Desktop

Mở `Hospital.Admin.Desktop.exe` hoặc chạy project desktop, nhập tài khoản quản trị, rồi chọn Dashboard hoặc tài nguyên ở menu trái. Dùng **Add new**, **Edit**, **Delete**, **Refresh**, ô tìm kiếm và nút chuyển trang. Nhấn **Sign out** để xóa token khỏi phiên.

## Swagger

Mở Swagger, chọn **Authorize**, đăng nhập bằng tài khoản API qua client `hospital-swagger`, sau đó thử các endpoint `/api/v1`. Hoặc trong Development dùng `/api/dev/token` để lấy token thật cho Postman.

## Xử lý lỗi

- Không kết nối được: kiểm tra các URL, PostgreSQL và chứng chỉ HTTPS (`dotnet dev-certs https --trust`).
- 401: đăng nhập lại và kiểm tra cấu hình Authority/client secret.
- 403: tài khoản không đủ vai trò.
- 409/422: dữ liệu xung đột hoặc vi phạm quy tắc; sửa dữ liệu và thử lại.
- Khi liên hệ hỗ trợ, cung cấp mã correlation/reference; không gửi mật khẩu hoặc token.
