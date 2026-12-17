# Hệ thống Quản lý Hiệu Thuốc

Đồ án cuối kỳ — Ứng dụng web ASP.NET Core MVC quản lý hiệu thuốc, bao gồm các chức năng dành cho Quản lý, Dược sĩ bán hàng và Nhân viên kho.

---

## Thông tin thành viên nhóm 3

- Họ và tên: Đoàn Ngọc Tường (Trưởng nhóm) — Mã sinh viên: 2415053122348
- Họ và tên: Lê Trọng Tín — Mã sinh viên: 2415053122342
- Họ và tên: Trương Công Minh Hải — Mã sinh viên: 2415053122315

---

## Yêu cầu môi trường

- .NET 10 SDK
- SQL Server chạy trên localhost
- Visual Studio 2022 trở lên

---

## Hướng dẫn cài đặt & chạy

**Bước 1 — Tạo database**

Mở SQL Server Management Studio, kết nối vào localhost, sau đó mở và thực thi file `hieu_thuoc_v8.sql`. File này sẽ tạo database `HieuThuocDB` cùng toàn bộ bảng và dữ liệu mẫu.

**Bước 2 — Chạy project**

Mở solution `DuAnCuoiKy_QuanLyHieuThuoc.sln` bằng Visual Studio, nhấn F5 để chạy. Project sử dụng Windows Authentication nên không cần cấu hình tài khoản SQL thêm.

---

## Thay đổi tên server (nếu cần)

Mặc định project kết nối vào `localhost`. Nếu SQL Server của bạn chạy trên tên server khác, mở file `appsettings.json` tại thư mục gốc project và sửa phần `Server=localhost` thành tên server của bạn.

Ví dụ:

```
"DefaultConnection": "Server=TEN_SERVER_CUA_BAN;Database=HieuThuocDB;Trusted_Connection=True;TrustServerCertificate=True"
```

---

## Tài khoản đăng nhập mẫu

- Quản lý:
    Tài khoản:  `maiAdmin`
    Mật khẩu:   `Mai@123`

- Dược sĩ:
    Tài khoản:  `hungCashier`
    Mật khẩu:   `Hung@123`

- Nhân viên kho:
    Tài khoản   `binhKho`
    Mật khẩu    `Binh@123`
