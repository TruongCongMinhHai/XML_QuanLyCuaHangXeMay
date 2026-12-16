# Ứng Dụng Quản Lý Cửa Hàng Xe Máy (Công Nghệ XML)

Đồ án môn học **Công nghệ XML** — Xây dựng ứng dụng **Quản lý Cửa hàng Xe máy** bằng **C# WinForms (.NET 10)** kết hợp **XML, XSD, XPath, XSLT, RSS 2.0** và **đồng bộ 2 chiều với SQL Server**.

---

## 1. Các yêu cầu môn học đã đáp ứng

| STT | Yêu cầu môn học | Chi tiết cài đặt trong dự án |
| :-: | :--- | :--- |
| 1 | **Cơ sở dữ liệu (SQL Server)** | Script `Database/QLCuaHangXeMay.sql` gồm 6 bảng có khóa chính/ngoại, ràng buộc và dữ liệu mẫu tiếng Việt |
| 2 | **Dữ liệu XML** | 6 file XML chuẩn UTF-8 tại `QLCuaHangXeMay/Data/Xml/`: `TaiKhoan`, `NhanVien`, `KhachHang`, `XeMay`, `HoaDon`, `CTHoaDon` |
| 3 | **Lược đồ XSD & Kiểm tra hợp lệ** | 6 file `.xsd` tại `QLCuaHangXeMay/Data/Xsd/` + kiểm tra hợp lệ bằng `XmlSchemaSet` trực tiếp trong ứng dụng |
| 4 | **CRUD & Tìm kiếm trên XML** | Thêm, Sửa, Xóa, Tìm kiếm dùng `XmlDocument` (DOM) và `XPath`, tự sinh mã (`XE001`, `NV001`, `KH001`, `HD001`) |
| 5 | **Biến đổi XSLT & Hiển thị trình duyệt** | 6 file `.xslt` tại `QLCuaHangXeMay/Data/Xslt/` biến đổi ra HTML5 có định dạng tiền tệ VNĐ, bảng đẹp, in được |
| 6 | **Đồng bộ Database ↔ XML** | Xuất bảng từ SQL Server sang XML (`WriteXml` + Schema) và cập nhật dữ liệu từ XML ngược lên SQL Server |
| 7 | **RSS 2.0 XML (Điểm cộng)** | Xuất bảng tin danh sách xe mới/nổi bật chuẩn RSS 2.0 (`XeMayRss.xml`) và trình đọc RSS ngay trong app |
| 8 | **Phân quyền người dùng** | Đăng nhập phân quyền `Admin` (Chủ cửa hàng) và `NhanVien` (Nhân viên bán hàng) |

---

## 2. Tài khoản đăng nhập mặc định (dữ liệu XML mẫu)

| Vai trò | Tên đăng nhập | Mật khẩu | Quyền hạn |
| :--- | :---: | :---: | :--- |
| **Chủ cửa hàng (Admin)** | `admin` | `123456` | Toàn quyền (Xe máy, Hóa đơn, Khách hàng, Nhân viên, Tài khoản, XSLT/XSD/RSS, Đồng bộ DB) |
| **Nhân viên bán hàng** | `nv001` | `123456` | Xem/tra cứu Xe máy, Quản lý Khách hàng, Lập & xem Hóa đơn, Tra cứu XSLT/RSS |

---

## 3. Hướng dẫn chạy dự án

### Cách 1: Chạy trực tiếp bằng XML (không cần cài SQL Server ngay)
1. Mở `QLCuaHangXeMay.sln` bằng **Visual Studio 2022/2026** (hoặc dùng terminal `.NET 10 SDK`):
   ```powershell
   dotnet run --project QLCuaHangXeMay\QLCuaHangXeMay.csproj
   ```
2. Đăng nhập bằng tài khoản `admin` / `123456`.

### Cách 2: Kết hợp đồng bộ SQL Server ↔ XML
1. Mở **SQL Server Management Studio (SSMS)** và chạy file `Database/QLCuaHangXeMay.sql`.
2. Vào ứng dụng → mục **XML / XSLT / Đồng bộ DB** → tab **Đồng bộ SQL Server ↔ XML**.
3. Nhập tên Server (ví dụ `.` hoặc `.\SQLEXPRESS` hoặc `(localdb)\MSSQLLocalDB`), nhấn **Lưu cấu hình & Kiểm tra kết nối**, sau đó thử **SQL → XML** hoặc **XML → SQL**.

---

## 4. Quy ước nhánh Git & Tiến độ cho nhóm 2 thành viên

Các nhánh được giữ lại sau khi merge để khi cần bổ sung/chỉnh sửa tính năng nào có thể checkout đúng nhánh đó làm tiếp rồi merge lại `main`:

- `main`: Nhánh chính luôn chạy ổn định để demo và nộp bài.
- `feat/base-setup`: Khung dự án, CSDL SQL, XML/XSD mẫu, Models, Services lõi, Đăng nhập, FrmMain, Dashboard.
- `feat/ql-xemay`: Module Quản lý Xe máy.
- `feat/ql-nhanvien-taikhoan`: Module Quản lý Nhân viên, Tài khoản (phân quyền) & Khách hàng.
- `feat/ql-hoadon`: Module Quản lý Hóa đơn & Chi tiết hóa đơn (bán xe, trừ tồn kho).
- `feat/timkiem-xslt`: Tìm kiếm XPath/XSLT mở trình duyệt, Kiểm tra hợp lệ XSD, RSS 2.0, Đồng bộ SQL Server ↔ XML.

### Quy trình khi thành viên thứ 2 vào làm tiếp:
```powershell
# 1. Lấy toàn bộ nhánh và code mới nhất
git fetch --all
git checkout main
git pull origin main

# 2. Nếu sửa/bổ sung một module có sẵn, ví dụ hóa đơn:
git checkout feat/ql-hoadon
git merge main
# ... code & commit ...
git checkout main
git merge --no-ff feat/ql-hoadon
git push origin main feat/ql-hoadon
```

---

## 5. Cấu trúc thư mục

```text
XML_QuanLyCuaHangXeMay/
├── Database/
│   └── QLCuaHangXeMay.sql          # Script tạo DB SQL Server + dữ liệu mẫu
├── QLCuaHangXeMay.sln              # Visual Studio Solution
├── QLCuaHangXeMay/
│   ├── QLCuaHangXeMay.csproj       # Project WinForms .NET 10
│   ├── Program.cs
│   ├── Data/
│   │   ├── Config/DbConfig.xml     # Cấu hình chuỗi kết nối SQL Server bằng XML
│   │   ├── Xml/*.xml               # 6 file dữ liệu XML + RSS
│   │   ├── Xsd/*.xsd               # 6 lược đồ XSD kiểm tra hợp lệ
│   │   └── Xslt/*.xslt             # 6 stylesheet XSLT hiển thị web/in ấn
│   ├── Models/                     # Các lớp thực thể & phiên đăng nhập
│   ├── Services/                   # XmlData, XmlValidator, XsltReport, DbSync, RssFeed
│   ├── Forms/                      # FrmDangNhap, FrmMain
│   └── Controls/                   # Các UserControl chức năng tách biệt
└── README.md
```
