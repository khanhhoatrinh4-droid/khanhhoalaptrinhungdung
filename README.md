# 🛒 Hệ thống quản lý siêu thị mini

**Môn học** Lập trình Ứng dụng .NET Core (229162)  
**Bài thực hành buổi 1** Xây dựng RESTful Web API lưu dữ liệu trong bộ nhớ và kết nối ứng dụng Windows Forms.

## 1. Kiến trúc và phân tích đề

Tại quầy, nhân viên nhập thông tin vào WinForms. Khi nhấn **Thêm**, form chuyển dữ liệu sang JSON và gửi POST bằng HttpClient. Controller kiểm tra đầu vào, cấp mã, ghi vào danh sách rồi trả về bản ghi mới cùng mã HTTP 201. Form tải lại danh sách bằng GET và gán kết quả vào DataGridView. Nhấn vào một dòng để lấy mã phục vụ sửa hoặc xóa.

| Phân hệ | Đầu vào | Xử lý và đầu ra |
|---|---|---|
| Nhóm hàng, bắt buộc | Tên nhóm bắt buộc, mô tả tùy chọn | CRUD, tra theo mã, lọc theo một phần tên không phân biệt hoa thường |
| Khách hàng, bài mở rộng được chấm điểm | Tên, điện thoại bắt buộc, địa chỉ tùy chọn, điểm nguyên không âm, hạng thành viên | CRUD, tra theo mã, tìm theo tên hoặc điện thoại. Mỗi số điện thoại thuộc một khách hàng |
| Nộp bài | Solution, hai project và README cùng cấp tệp .sln | Đẩy lên kho GitHub và kiểm tra nội dung từ trình duyệt |

Mỗi phân hệ có 2 điểm API qua Swagger và 2 điểm giao diện. Phần GitHub kèm README chiếm 2 điểm. Hai danh sách độc lập chứa dữ liệu mẫu khi API khởi động. Khởi động lại API sẽ khôi phục dữ liệu mẫu. Buổi này dùng In-Memory theo đề nên không cần tạo cơ sở dữ liệu ltud.

## 2. Công nghệ và môi trường

Windows, Visual Studio 2026 với hai workload **ASP.NET and web development** và **.NET desktop development**, SDK hỗ trợ đích .NET 8, runtime ASP.NET Core 8 và Windows Desktop 8. Backend dùng C#, controller, LINQ và Swagger UI (Swashbuckle.AspNetCore). Client dùng System.Net.Http.Json tích hợp trong .NET 8.

## 3. Cấu trúc solution

~~~text
Mini-SuperMarket-khanhhoa.sln
MiniSupermarket.API/
  MiniSupermarket.API.csproj
  Program.cs                         Đăng ký controller, Swagger và định tuyến
  Properties/launchSettings.json     Cổng chạy và trang Swagger
  Models/Category.cs                 Dữ liệu nhóm hàng
  Models/Customer.cs                 Dữ liệu khách hàng và ràng buộc
  Controllers/CategoriesController.cs
  Controllers/CustomersController.cs
MiniSupermarket.WinForms/
  MiniSupermarket.WinForms.csproj
  Program.cs                         Mở màn hình nhóm hàng
  FormCategoryManagement.cs          Sự kiện CRUD, tìm kiếm và CategoryDto
  FormCategoryManagement.Layout.cs   Điều khiển và nút mở màn hình khách hàng
  FormCustomerManagement.cs          Sự kiện CRUD, tìm kiếm và CustomerDto
  FormCustomerManagement.Layout.cs   Bảng, ô nhập và hộp chọn hạng
tests/Test-Api.ps1                   Kiểm thử tích hợp trên API đang chạy
README.md
~~~

## 4. Thực hiện, chạy và kiểm thử

1. Khi tự dựng lại, tạo Blank Solution rồi thêm ASP.NET Core Web API dùng controllers và Windows Forms App. Chọn .NET 8 cho cả hai. Xây dựng model, controller và dữ liệu mẫu trước. Kiểm tra API trên Swagger rồi nối từng sự kiện WinForms với HttpClient.
2. Để chạy bài có sẵn, mở Mini-SuperMarket-khanhhoa.sln trong Visual Studio 2026. Chọn **Build → Build Solution** để phục hồi NuGet và biên dịch.
3. Mở **Properties** của solution, chọn **Multiple startup projects**, đặt API trước WinForms và chọn **Start** cho cả hai. Dùng profile **https**, nhấn **F5**. Nếu Visual Studio yêu cầu xác nhận chứng chỉ HTTPS phát triển, chọn tin cậy trên máy cá nhân.
4. Mở [Swagger UI](https://localhost:7123/swagger). Mỗi tài nguyên dưới /api/categories và /api/customers hỗ trợ GET danh sách, GET /{id}, GET /search?keyword=..., POST, PUT /{id} và DELETE /{id}. Chọn **Try it out → Execute** để xem mã HTTP và JSON.
5. Trong WinForms, màn hình đầu là **Nhóm hàng**. Nút **Khách hàng →** mở màn hình thứ hai. Đóng màn hình khách hàng để quay lại.
6. Chạy bộ kiểm thử với API đang mở và dữ liệu mẫu ban đầu. Từ thư mục solution, dùng PowerShell 7 chạy `./tests/Test-Api.ps1`. Kịch bản tạo dữ liệu tạm, xóa bản ghi thử và in **categories OK**, **customers OK** khi đạt.

### Nghiệm thu tại giao diện

| Thao tác | Kết quả mong đợi |
|---|---|
| Tải lại nhóm hàng, nhập tên “Đồ dùng học tập”, mô tả rồi thêm | Có thông báo thành công và dòng mới có mã |
| Tìm “HỌC”, chọn dòng, sửa mô tả, tải lại | Hiện đúng nhóm và giữ mô tả mới |
| Chọn nhóm vừa tạo, xóa, thử hủy rồi xác nhận | Hủy giữ nguyên dòng. Xác nhận xóa dòng |
| Thêm khách “Mai Anh”, số điện thoại mới, điểm 10, hạng Bạc | Có mã khách mới. Tìm “mai” hoặc một phần số điện thoại đều thấy dòng |
| Chọn khách vừa tạo, đổi điểm thành 25 rồi sửa | Bảng và GET theo mã cùng trả về 25 |
| Thêm một khách có cùng số điện thoại | API trả 409 và số dòng giữ nguyên |
| Nhập điểm âm, tên trống hoặc sửa khi chưa chọn dòng | Thông báo lỗi, dữ liệu cũ được giữ |
| Xóa khách rồi tìm lại | Bảng tìm kiếm rỗng, GET theo mã trả 404 |

**Lỗi thường gặp.** Nếu WinForms mở trước API, đợi Swagger sẵn sàng rồi nhấn **Tải lại**. Nếu lỗi chứng chỉ, chạy `dotnet dev-certs https --trust` trên máy phát triển. Nếu cổng 7123 đang được dùng, đổi cổng HTTPS trong launchSettings.json, BaseAddress của hai form và đường dẫn trong kịch bản kiểm thử. Nếu thiếu SDK hoặc runtime, bổ sung thành phần .NET 8 trong Visual Studio Installer.

### Câu hỏi bảo vệ

- **Vì sao kiểm tra điện thoại ở API?** Cả Swagger và WinForms đều gửi được yêu cầu. Kiểm tra ở controller giúp áp dụng cùng quy tắc cho mọi client. Khi sửa, phép kiểm tra bỏ qua chính mã khách đang sửa.
- **LINQ tìm khách như thế nào?** Where giữ các khách có tên chứa từ khóa hoặc số điện thoại chứa từ khóa. ToList tạo danh sách kết quả để trả JSON. Từ khóa rỗng trên giao diện sẽ tải lại toàn bộ danh sách.
- **Vì sao dùng async/await?** Trong lúc đợi HTTP, luồng giao diện có thể tiếp tục xử lý thông điệp Windows. Khi có kết quả, form cập nhật bảng hoặc báo lỗi.
- **Tại sao cần lock?** Hai yêu cầu có thể đến cùng lúc. Khóa bao quanh kiểm tra trùng, cấp mã và ghi danh sách giúp hai yêu cầu thêm đồng thời không nhận cùng mã hoặc cùng số điện thoại.
- **Phân biệt 201, 204, 400, 404 và 409 thế nào?** 201 xác nhận tạo mới, 204 xác nhận sửa hoặc xóa thành công, 400 chỉ đầu vào không hợp lệ, 404 chỉ mã không tồn tại, 409 chỉ xung đột số điện thoại.

## 5. Tác giả

- **Họ và tên:** Trịnh Khánh Hòa
- **MSSV:** 2124110293
- **Lớp:** CCQ2411E
- **Tài khoản GitHub:** khanhhoatrinh4-droid
