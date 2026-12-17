# Ứng Dụng Quản Lý Cửa Hàng Xe Máy (Công Nghệ XML)

Đồ án môn học **Công nghệ XML** — Xây dựng hệ thống **Quản lý Cửa hàng Xe máy** bằng **.NET 10** chạy song song cả **WinForms** và **ASP.NET Core MVC (Web)**, dùng chung thư viện lõi `QLCuaHangXeMay.Core` với **XML, XSD, XPath, XSLT, RSS 2.0** và **đồng bộ 2 chiều với SQL Server**.

## 1. Các yêu cầu môn học đã đáp ứng

| STT | Yêu cầu môn học | Chi tiết cài đặt trong dự án |
| :-: | :--- | :--- |
| 1 | **Cơ sở dữ liệu (SQL Server)** | Script `Database/QLCuaHangXeMay.sql` gồm 6 bảng có khóa chính/ngoại, ràng buộc và dữ liệu mẫu tiếng Việt |
| 2 | **Dữ liệu XML** | 6 file XML chuẩn UTF-8 dùng chung tại `QLCuaHangXeMay.Core/Data/Xml/`: `TaiKhoan`, `NhanVien`, `KhachHang`, `XeMay`, `HoaDon`, `CTHoaDon` |
| 3 | **Lược đồ XSD & Kiểm tra hợp lệ** | 6 file `.xsd` tại `QLCuaHangXeMay.Core/Data/Xsd/` + kiểm tra hợp lệ bằng `XmlSchemaSet` báo lỗi theo dòng/cột (cả file hệ thống và file tải lên trên Web) |
| 4 | **CRUD & Tìm kiếm trên XML** | Thêm, Sửa, Xóa, Tìm kiếm dùng `XmlDocument` (DOM) và `XPath`, tự sinh mã (`XE001`, `NV001`, `KH001`, `HD001`) |
| 5 | **Biến đổi XSLT & Hiển thị trình duyệt** | 7 file `.xslt` tại `QLCuaHangXeMay.Core/Data/Xslt/` biến đổi ra HTML5 có định dạng tiền tệ VNĐ, hỗ trợ xem trước iframe và in chuẩn A4 |
| 6 | **Đồng bộ Database ↔ XML** | Xuất bảng từ SQL Server sang XML kiểm chứng XSD và đồng bộ ngược XML → SQL Server theo khóa ngoại 3 tầng trong 1 `SqlTransaction` |
| 7 | **RSS 2.0 XML (Điểm cộng)** | Xuất bảng tin danh sách xe mới/nổi bật chuẩn RSS 2.0 (`XeMayRss.xml`) và trình đọc/kiểm chuẩn RSS ngay trong app |
| 8 | **Phân quyền người dùng** | Đăng nhập phân quyền `Admin` (Chủ cửa hàng) và `NhanVien` (Nhân viên bán hàng); bản Web dùng cookie authentication và claims |

## 2. Tài khoản đăng nhập mặc định (dữ liệu XML mẫu)

| Vai trò | Tên đăng nhập | Mật khẩu | Quyền hạn |
| :--- | :---: | :---: | :--- |
| **Chủ cửa hàng (Admin)** | `admin` | `123456` | Toàn quyền (Xe máy, Hóa đơn, Khách hàng, Nhân viên, Tài khoản, XSLT/XSD/RSS, Đồng bộ DB) |
| **Nhân viên bán hàng** | `nv001` | `123456` | Xem/tra cứu Xe máy, Quản lý Khách hàng, Lập & xem Hóa đơn, Thống kê, Tra cứu XSLT/XSD/RSS |
| **Nhân viên bán hàng** | `nv002` | `123456` | Tương tự `nv001` |

## 3. Hướng dẫn chạy dự án

### Cách 1: Chạy bản Web (ASP.NET Core MVC)
1. Mở terminal tại thư mục gốc của repo (cài sẵn **.NET 10 SDK**):
   ```powershell
   dotnet run --project QLCuaHangXeMay.Web
   ```
2. Mở trình duyệt truy cập **`http://localhost:5080`**.
3. Đăng nhập bằng tài khoản `admin` / `123456` (hoặc `nv001` / `123456`).

### Cách 2: Chạy bản WinForms song song
1. Mở `QLCuaHangXeMay.sln` bằng **Visual Studio 2022/2026** hoặc chạy:
   ```powershell
   dotnet run --project QLCuaHangXeMay\QLCuaHangXeMay.csproj
   ```
2. Đăng nhập bằng tài khoản `admin` / `123456`.

### Cách 3: Kết hợp đồng bộ SQL Server ↔ XML
1. Mở **SQL Server Management Studio (SSMS)** và chạy file `Database/QLCuaHangXeMay.sql`.
2. Trên **bản Web**: đăng nhập quyền **Admin** → chọn menu **Đồng bộ SQL Server** → nhập Server (`.`, `.\SQLEXPRESS` hoặc `(localdb)\MSSQLLocalDB`) → **Lưu cấu hình** & **Kiểm tra kết nối** → thực hiện **SQL → XML** hoặc **XML → SQL**.
3. Trên **bản WinForms**: vào mục **XML / XSLT / Đồng bộ DB** → tab **Đồng bộ SQL Server ↔ XML** với thao tác tương tự.

## 4. Lịch sử nhánh Git

- `main`: Nhánh chính ổn định dùng để demo và nộp bài.
- `feat/base-setup`: Khung dự án, CSDL SQL, XML/XSD mẫu, Models, Services lõi, Đăng nhập, FrmMain, Dashboard.
- `feat/ql-xemay`: Module Quản lý Xe máy.
- `feat/ql-nhanvien-taikhoan`: Module Quản lý Nhân viên, Tài khoản (phân quyền) & Khách hàng.
- `feat/ql-hoadon`: Module Quản lý Hóa đơn & Chi tiết hóa đơn (bán xe, trừ tồn kho).
- `feat/timkiem-xslt`: Tìm kiếm XPath/XSLT mở trình duyệt, Kiểm tra hợp lệ XSD, RSS 2.0, Đồng bộ SQL Server ↔ XML.
- `feat/web-version`: Tách `QLCuaHangXeMay.Core` dùng chung và xây dựng bản Web `QLCuaHangXeMay.Web` (ASP.NET Core MVC): đăng nhập cookie, phân quyền Admin/NhanVien, CRUD XML/XPath/XSD, lập hóa đơn & trừ tồn kho, Dashboard, thống kê Chart.js, tra cứu XSLT/XSD/RSS 2.0 và đồng bộ 2 chiều SQL Server.

## 5. Cấu trúc thư mục

```text
XML_QuanLyCuaHangXeMay/
├── Database/
│   └── QLCuaHangXeMay.sql          # Script tạo DB SQL Server + dữ liệu mẫu
├── QLCuaHangXeMay.sln              # Visual Studio Solution (Core, WinForms, Web)
├── QLCuaHangXeMay.Core/            # Thư viện dùng chung (.NET 10)
│   ├── Data/
│   │   ├── Config/DbConfig.xml     # Cấu hình chuỗi kết nối SQL Server bằng XML
│   │   ├── TestSample/*.xml        # Tệp XML mẫu lỗi phục vụ kiểm thử XSD
│   │   ├── Xml/*.xml               # 6 file dữ liệu XML + XeMayRss.xml
│   │   ├── Xsd/*.xsd               # 6 lược đồ XSD kiểm tra hợp lệ
│   │   └── Xslt/*.xslt             # 7 stylesheet XSLT hiển thị HTML/in ấn
│   ├── Models/Entities.cs          # Các lớp thực thể dùng chung
│   └── Services/                   # XmlData, XmlValidator, XsltReport, ThongKe, RssFeed, DatabaseSync
├── QLCuaHangXeMay/                 # Project WinForms (.NET 10)
│   ├── QLCuaHangXeMay.csproj
│   ├── Program.cs
│   ├── Models/AppSession.cs
│   ├── Services/UiHelper.cs
│   ├── Forms/                      # FrmDangNhap, FrmDoiMatKhau, FrmMain
│   └── Controls/                   # Các UserControl chức năng
├── QLCuaHangXeMay.Web/             # Project Web ASP.NET Core MVC (.NET 10)
│   ├── QLCuaHangXeMay.Web.csproj
│   ├── Program.cs
│   ├── Controllers/                # Home, Account, XeMay, KhachHang, NhanVien, TaiKhoan, HoaDon, ThongKe, TraCuu, DongBo
│   ├── Helpers/XmlCrudHelper.cs    # Hỗ trợ lọc XPath và kiểm tra XSD trước khi lưu
│   ├── ViewModels/
│   ├── Views/                      # Giao diện Bootstrap 5 + Chart.js
│   └── wwwroot/                    # CSS, JS tĩnh
├── docs/                           # Sơ đồ ERD và tài liệu báo cáo
└── README.md
```