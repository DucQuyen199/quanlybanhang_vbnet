# Hệ thống Quản lý Bán hàng - WinForms Application

## Mô tả dự án
Ứng dụng quản lý bán hàng được xây dựng bằng VB.NET WinForms và SQL Server, bao gồm 4 form chính:
1. **Form Menu chính** - Điều hướng các chức năng
2. **Form Quản lý Sản phẩm** - Thêm, sửa, xóa, tìm kiếm sản phẩm
3. **Form Quản lý Khách hàng** - Quản lý thông tin khách hàng
4. **Form Quản lý Bán hàng** - Tạo hóa đơn, xem chi tiết bán hàng
5. **Form Báo cáo** - Báo cáo doanh thu, sản phẩm, khách hàng

## Cơ sở dữ liệu
Hệ thống sử dụng 4 bảng chính:
- **Categories** - Danh mục sản phẩm
- **Products** - Thông tin sản phẩm
- **Customers** - Thông tin khách hàng
- **Sales** - Hóa đơn bán hàng
- **SaleDetails** - Chi tiết hóa đơn

## Cài đặt và Chạy ứng dụng

### 1. Yêu cầu hệ thống
- .NET 8.0 hoặc cao hơn
- SQL Server (LocalDB, Express, hoặc Full version)
- Visual Studio 2022 hoặc cao hơn

### 2. Thiết lập cơ sở dữ liệu
1. Mở SQL Server Management Studio
2. Thực thi file `Database_SalesManagement.sql` để tạo cơ sở dữ liệu và dữ liệu mẫu
3. Cập nhật chuỗi kết nối trong file `DatabaseConnection.vb`:
   ```vb
   Private Shared connectionString As String = "Data Source=.;Initial Catalog=SalesManagement;Integrated Security=True"
   ```

### 3. Chạy ứng dụng
1. Mở file `WinFormsApp2.sln` trong Visual Studio
2. Build solution (Ctrl + Shift + B)
3. Chạy ứng dụng (F5)

## Tính năng chính

### Form Quản lý Sản phẩm
- ✅ Thêm sản phẩm mới
- ✅ Chỉnh sửa thông tin sản phẩm
- ✅ Xóa sản phẩm
- ✅ Tìm kiếm sản phẩm theo tên/danh mục
- ✅ Hiển thị danh sách sản phẩm

### Form Quản lý Khách hàng
- ✅ Thêm khách hàng mới
- ✅ Chỉnh sửa thông tin khách hàng
- ✅ Xóa khách hàng
- ✅ Tìm kiếm khách hàng
- ✅ Validation email

### Form Quản lý Bán hàng
- ✅ Tạo hóa đơn mới
- ✅ Chọn khách hàng và sản phẩm
- ✅ Tự động tính tổng tiền
- ✅ Kiểm tra tồn kho
- ✅ Cập nhật tồn kho sau bán hàng
- ✅ Xem danh sách hóa đơn
- ✅ Xem chi tiết hóa đơn

### Form Báo cáo
- ✅ Báo cáo doanh thu theo thời gian
- ✅ Báo cáo sản phẩm bán chạy
- ✅ Báo cáo khách hàng VIP
- ✅ Báo cáo sản phẩm sắp hết hàng
- ✅ Xuất báo cáo ra file CSV
- ✅ Lọc theo khoảng thời gian

## Cấu trúc dự án
```
WinFormsApp2/
├── Database_SalesManagement.sql     # Script tạo CSDL
├── DatabaseConnection.vb            # Class kết nối CSDL
├── Form1.vb                        # Form menu chính
├── Form1.Designer.vb
├── ProductManagementForm.vb        # Form quản lý sản phẩm
├── ProductManagementForm.Designer.vb
├── CustomerManagementForm.vb       # Form quản lý khách hàng
├── CustomerManagementForm.Designer.vb
├── SalesManagementForm.vb          # Form quản lý bán hàng
├── SalesManagementForm.Designer.vb
├── ReportsForm.vb                  # Form báo cáo
├── ReportsForm.Designer.vb
├── WinFormsApp2.vbproj            # File project
└── README.md                       # Hướng dẫn sử dụng
```

## Dữ liệu mẫu
Hệ thống được cài đặt sẵn với:
- 4 danh mục sản phẩm (Điện thoại, Laptop, Phụ kiện, Tablet)
- 6 sản phẩm mẫu
- 4 khách hàng mẫu
- 3 hóa đơn mẫu với chi tiết

## Hướng dẫn sử dụng

### 1. Menu chính
- Click vào các nút để mở form tương ứng
- Mỗi form có thể mở độc lập

### 2. Quản lý sản phẩm
- Chọn sản phẩm trong danh sách để chỉnh sửa
- Sử dụng ô tìm kiếm để lọc sản phẩm
- Click "Thêm" để tạo sản phẩm mới
- Click "Sửa" để cập nhật sản phẩm đã chọn
- Click "Xóa" để xóa sản phẩm (có xác nhận)

### 3. Quản lý khách hàng
- Tương tự như quản lý sản phẩm
- Email sẽ được validate tự động

### 4. Bán hàng
- Chọn khách hàng và sản phẩm
- Nhập số lượng (hệ thống sẽ kiểm tra tồn kho)
- Click "Tạo hóa đơn" để lưu
- Xem danh sách hóa đơn và chi tiết

### 5. Báo cáo
- Chọn khoảng thời gian
- Click "Tạo báo cáo" để cập nhật dữ liệu
- Sử dụng các tab để xem báo cáo khác nhau
- Click "Xuất Excel" để xuất file CSV

## Lưu ý kỹ thuật
- Ứng dụng sử dụng SqlClient để kết nối SQL Server
- Tất cả câu lệnh SQL đều sử dụng Parameters để tránh SQL Injection
- Form validation được thực hiện trước khi lưu dữ liệu
- Tự động cập nhật tồn kho khi bán hàng
- Hỗ trợ xuất báo cáo định dạng CSV

## Liên hệ hỗ trợ
Nếu có vấn đề trong quá trình sử dụng, vui lòng kiểm tra:
1. Kết nối SQL Server
2. Cơ sở dữ liệu đã được tạo
3. Chuỗi kết nối trong DatabaseConnection.vb
