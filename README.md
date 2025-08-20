# 🏪 Hệ thống Quản lý Bán hàng - Sales Management System

[![.NET](https://img.shields.io/badge/.NET-8.0-blue.svg)](https://dotnet.microsoft.com/download)
[![License](https://img.shields.io/badge/License-Apache%202.0-green.svg)](LICENSE)
[![VB.NET](https://img.shields.io/badge/Language-VB.NET-purple.svg)](https://docs.microsoft.com/en-us/dotnet/visual-basic/)

## 📖 Mô tả dự án (Project Description)

Ứng dụng quản lý bán hàng toàn diện được xây dựng bằng **VB.NET WinForms** và **SQL Server**. Hệ thống cung cấp các tính năng quản lý hoàn chỉnh cho doanh nghiệp nhỏ và vừa.

**A comprehensive sales management application built with VB.NET WinForms and SQL Server, providing complete management features for small to medium businesses.**

### 🚀 Tính năng chính (Key Features)
1. **🏠 Form Menu chính** - Điều hướng các chức năng (Main Menu Navigation)
2. **📦 Form Quản lý Sản phẩm** - CRUD operations cho sản phẩm (Product Management)
3. **👥 Form Quản lý Khách hàng** - Quản lý thông tin khách hàng (Customer Management)
4. **💰 Form Quản lý Bán hàng** - Tạo hóa đơn, xem chi tiết (Sales Management)
5. **📊 Form Báo cáo** - Báo cáo doanh thu, thống kê (Reports & Analytics)

## 🗄️ Cơ sở dữ liệu (Database Schema)
Hệ thống sử dụng 5 bảng chính:
- **Categories** - Danh mục sản phẩm (Product Categories)
- **Products** - Thông tin sản phẩm (Product Information)
- **Customers** - Thông tin khách hàng (Customer Information)
- **Sales** - Hóa đơn bán hàng (Sales Orders)
- **SaleDetails** - Chi tiết hóa đơn (Order Details)

## 🚀 Cài đặt và Chạy ứng dụng (Installation & Setup)

### 📋 1. Yêu cầu hệ thống (System Requirements)
- **.NET 8.0** hoặc cao hơn
- **SQL Server** (LocalDB, Express, hoặc Full version)
- **Visual Studio 2022** hoặc cao hơn

### 🔧 2. Thiết lập cơ sở dữ liệu (Database Setup)
1. Mở **SQL Server Management Studio**
2. Thực thi file `Database_SalesManagement.sql` để tạo cơ sở dữ liệu và dữ liệu mẫu
3. Cập nhật chuỗi kết nối trong file `DatabaseConnection.vb`:
   ```vb
   Private Shared connectionString As String = "Data Source=.;Initial Catalog=SalesManagement;Integrated Security=True"
   ```

### ▶️ 3. Chạy ứng dụng (Running the Application)
1. Mở file `WinFormsApp2.sln` trong Visual Studio
2. Build solution (`Ctrl + Shift + B`)
3. Chạy ứng dụng (`F5`)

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

## 🤝 Đóng góp (Contributing)
Chúng tôi hoan nghênh các đóng góp! Vui lòng tạo pull request hoặc mở issue để thảo luận về các thay đổi bạn muốn thực hiện.

**We welcome contributions! Please feel free to submit pull requests or open issues to discuss changes you'd like to make.**

## 📝 License
Dự án này được cấp phép theo **Apache License 2.0**. Xem file [LICENSE](LICENSE) để biết thêm chi tiết.

**This project is licensed under the Apache License 2.0 - see the [LICENSE](LICENSE) file for details.**

## 🆘 Liên hệ hỗ trợ (Support)
Nếu có vấn đề trong quá trình sử dụng, vui lòng kiểm tra:
1. Kết nối SQL Server
2. Cơ sở dữ liệu đã được tạo
3. Chuỗi kết nối trong `DatabaseConnection.vb`

**If you encounter issues, please check:**
1. SQL Server connection
2. Database has been created
3. Connection string in `DatabaseConnection.vb`

---
⭐ **Nếu dự án hữu ích, hãy cho một star! (If this project helps you, please give it a star!)**
