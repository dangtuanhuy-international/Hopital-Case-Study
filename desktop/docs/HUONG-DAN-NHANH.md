# Hướng dẫn nhanh

1. Bảo đảm PostgreSQL, dịch vụ đăng nhập và API đã chạy; sau đó mở `Hospital.Admin.Desktop.exe` hoặc chạy `dotnet run --project desktop/Hospital.Admin.Desktop`.
2. Môi trường Development: đăng nhập bằng `admin@hospital.local` / `Admin@123456` (vai trò Admin, SuperAdmin). Không dùng tài khoản này cho production.
3. Chọn Dashboard hoặc nhóm chức năng ở menu trái. Dùng ô tìm kiếm, chọn dòng rồi nhấn **Edit** hoặc **Delete**; nhấn **Add new** để tạo mới.
4. Nhấn **Sign out** ở cuối menu để đăng xuất và xóa token khỏi phiên ứng dụng.
5. Nếu mất kết nối, kiểm tra API `https://localhost:7002/swagger`. Nếu gặp 401, đăng nhập lại; nếu 403, kiểm tra quyền quản trị.
