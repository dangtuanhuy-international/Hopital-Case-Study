# Hướng dẫn sử dụng ứng dụng quản trị bệnh viện

## 1. Giới thiệu

Hospital Admin Desktop là ứng dụng Windows dành cho nhân viên quản trị. Ứng dụng sử dụng dữ liệu thật từ máy chủ Hospital API; không kết nối trực tiếp cơ sở dữ liệu và không hiển thị số liệu giả.

## 2. Yêu cầu hệ thống

Máy Windows 10/11 có .NET 8 Desktop Runtime, mạng truy cập máy chủ và tài khoản được cấp quyền Admin. Với môi trường Development, PostgreSQL, Identity và API phải được khởi động trước.

## 3. Khởi động ứng dụng

Mở `Hospital.Admin.Desktop.exe`. Lập trình viên có thể chạy `dotnet run --project desktop/Hospital.Admin.Desktop`. Chờ màn hình đăng nhập xuất hiện.

## 4. Đăng nhập

1. Nhập email tài khoản bệnh viện.
2. Nhập mật khẩu.
3. Nhấn **Sign in**.
4. Chờ Dashboard tải dữ liệu.

Tài khoản Development: `admin@hospital.local` / `Admin@123456`, vai trò Admin và SuperAdmin. Đây chỉ là dữ liệu seed cục bộ, không phải tài khoản production.

## 5. Đăng xuất

Nhấn **Sign out** ở cuối thanh menu trái. Token sẽ bị xóa khỏi bộ nhớ và màn hình đăng nhập xuất hiện lại.

## 6. Tổng quan màn hình chính

Menu chức năng nằm bên trái, tiêu đề màn hình ở phía trên và vùng dữ liệu ở giữa. Cửa sổ hỗ trợ thay đổi kích thước nhưng không nên nhỏ hơn 1100 × 700.

## 7. Thanh điều hướng

Các mục được nhóm theo Bệnh nhân, Lịch hẹn, Nhập viện, Xét nghiệm, Dược, Thanh toán, Nhân viên, Lâm sàng, Chẩn đoán hình ảnh, Kho và Hệ thống. Nhấn tên mục để tải danh sách tương ứng.

## 8. Dashboard

Dashboard lấy trực tiếp số liệu tổng hợp qua stored procedure: tổng bệnh nhân, bác sĩ, lịch hẹn hôm nay, ca nhập viện đang hoạt động, phòng trống/đang dùng, doanh thu và hóa đơn chưa thanh toán. Nếu API không trả một chỉ số, ứng dụng không tự tạo số liệu thay thế.

## 9. Quản lý bệnh nhân

Chọn nhóm **Patients**, sau đó chọn **Patient**, địa chỉ, dị ứng, mã định danh, liên hệ khẩn cấp hoặc tiền sử bệnh. Để thêm bệnh nhân: nhấn **Add new**, nhập mã hồ sơ, họ tên, ngày sinh `yyyy-MM-dd`, giới tính và thông tin liên hệ, rồi nhấn **Save**.

## 10. Quản lý bác sĩ và nhân viên

Chọn nhóm **Employees** rồi chọn Doctor, Employee, Nurse, Pharmacist, Technician hoặc Receptionist. Mã khoa/phòng và mã nhân viên phải là GUID hợp lệ. Chỉ tạo/xóa khi đã hiểu quan hệ dữ liệu.

## 11. Quản lý lịch hẹn

Trong **Appointments**, quản lý Appointment, loại lịch hẹn, lịch bác sĩ, ca làm, khung giờ và hàng đợi. Thời gian dùng định dạng ISO, ví dụ `2026-09-02T09:00:00+07:00`. Trạng thái phải thuộc danh sách backend hỗ trợ.

## 12. Quản lý khoa/phòng

Trong **System**, chọn Department, Branch hoặc Hospital Site; Room nằm trong nhóm Admissions. Nhập đúng mã đơn vị cha trước khi lưu.

## 13. Quản lý hồ sơ bệnh án

Trong **Clinical**, chọn Medical Record, Encounter, Clinical Note, Diagnosis, Vital Sign hoặc Treatment Plan. Mỗi bản ghi cần mã bệnh nhân/ca khám liên quan. Nội dung chuyên môn phải được kiểm tra theo quy trình bệnh viện.

## 14. Quản lý thuốc/đơn thuốc

Trong **Pharmacy**, quản lý Medication, Medication Category, Prescription, Prescription Item và tồn thuốc. Form chung chỉnh sửa trường đơn; đơn thuốc có nhiều chi tiết nên ưu tiên workflow chuyên biệt trên Admin Portal khi cần tạo toàn bộ đơn trong một thao tác.

## 15. Quản lý xét nghiệm

Trong **Laboratory**, chọn Lab Order, Lab Order Item, Lab Test, Lab Sample, Lab Result hoặc Reference Range. Kiểm tra đúng mã chỉ định/mẫu trước khi nhập kết quả.

## 16. Quản lý nhập viện/phòng/giường

Trong **Admissions**, quản lý Admission, Ward, Room, Bed, Bed Assignment, Ward Transfer và Discharge. Kiểm tra giường trống và quan hệ nhập viện trước khi phân giường; quy tắc xung đột do máy chủ kiểm soát.

## 17. Quản lý hóa đơn/thanh toán

Trong **Billing**, quản lý Invoice, Invoice Item, Payment, Payment Method, bảo hiểm và bảng giá. Số tiền dùng dấu chấm thập phân. Tổng hóa đơn và quy tắc thanh toán do backend/stored procedure xử lý.

## 18. Quản lý người dùng/phân quyền

Phiên bản desktop này quản lý 81 tài nguyên nghiệp vụ. Endpoint người dùng/vai trò nằm ở dịch vụ Identity riêng và chưa được đưa vào giao diện desktop; dùng Admin Portal cho tác vụ Identity. Không chia sẻ tài khoản hoặc tự ý thay đổi quyền.

## 19. Tìm kiếm

Nhập nội dung vào ô tìm kiếm phía trên bảng. Tìm kiếm áp dụng cho trang dữ liệu đang tải. Xóa nội dung để hiện lại toàn bộ dòng của trang.

## 20. Lọc dữ liệu

Form hiện hỗ trợ lọc nhanh theo văn bản trên trang. Lọc nghiệp vụ nâng cao theo stored procedure tiếp tục thực hiện trên Admin Portal/Swagger.

## 21. Tạo mới dữ liệu

1. Mở đúng tài nguyên.
2. Nhấn **Add new**.
3. Điền các trường bắt buộc.
4. Dùng GUID, ngày, giờ và số đúng định dạng.
5. Nhấn **Save** và chờ danh sách tải lại.

## 22. Chỉnh sửa

Chọn một dòng, nhấn **Edit**, sửa các trường cần thiết rồi nhấn **Save**. Không thay đổi mã liên kết nếu chưa xác minh bản ghi liên quan.

## 23. Xóa dữ liệu

Chọn dòng, nhấn **Delete**, đọc cảnh báo và chọn **Yes**. Thao tác không thể hoàn tác; máy chủ có thể từ chối nếu dữ liệu đang được tham chiếu.

## 24. Xử lý lỗi thường gặp

Lỗi trường bắt buộc/GUID/ngày/số được hiển thị tại form. Lỗi 403 là thiếu quyền; 404 là dữ liệu không còn tồn tại; 409 là xung đột; 422 là vi phạm quy tắc. Ghi lại mã Reference để bộ phận kỹ thuật tra log.

## 25. Mất kết nối máy chủ

Kiểm tra mạng và địa chỉ `https://localhost:7002/swagger` (Development), sau đó nhấn **Refresh**. Không nhập lại dữ liệu nhiều lần khi chưa biết yêu cầu trước đã thành công hay chưa.

## 26. Phiên đăng nhập hết hạn

Ứng dụng quay về màn hình đăng nhập khi nhận 401. Đăng nhập lại; mật khẩu và token không được lưu trên máy.

## 27. Liên hệ hỗ trợ

Cung cấp thời gian xảy ra lỗi, tên màn hình, thao tác vừa thực hiện và mã Reference. Không gửi mật khẩu hoặc token qua email/tin nhắn.
