-- ============================================================================
-- DO AN MON HOC: CONG NGHE XML
-- DE TAI: XAY DUNG UNG DUNG QUAN LY CUA HANG XE MAY
-- HE QUAN TRI CSDL: Microsoft SQL Server
-- ============================================================================

IF DB_ID(N'QLCuaHangXeMay') IS NULL
BEGIN
    CREATE DATABASE QLCuaHangXeMay;
END
GO

USE QLCuaHangXeMay;
GO

-- Xoa bang cu neu da ton tai (theo thu tu rang buoc khoa ngoai)
IF OBJECT_ID(N'dbo.CTHoaDon', N'U') IS NOT NULL DROP TABLE dbo.CTHoaDon;
IF OBJECT_ID(N'dbo.HoaDon', N'U') IS NOT NULL DROP TABLE dbo.HoaDon;
IF OBJECT_ID(N'dbo.TaiKhoan', N'U') IS NOT NULL DROP TABLE dbo.TaiKhoan;
IF OBJECT_ID(N'dbo.XeMay', N'U') IS NOT NULL DROP TABLE dbo.XeMay;
IF OBJECT_ID(N'dbo.KhachHang', N'U') IS NOT NULL DROP TABLE dbo.KhachHang;
IF OBJECT_ID(N'dbo.NhanVien', N'U') IS NOT NULL DROP TABLE dbo.NhanVien;
GO

-- 1. Bang NhanVien
CREATE TABLE dbo.NhanVien (
    MaNV    VARCHAR(10)   NOT NULL PRIMARY KEY,
    HoTen   NVARCHAR(100) NOT NULL,
    ChucVu  NVARCHAR(60)  NOT NULL,
    DiaChi  NVARCHAR(200) NOT NULL,
    SDT     VARCHAR(15)   NOT NULL UNIQUE,
    Email   VARCHAR(100)  NOT NULL UNIQUE
);
GO

-- 2. Bang TaiKhoan
CREATE TABLE dbo.TaiKhoan (
    TenDangNhap VARCHAR(50)  NOT NULL PRIMARY KEY,
    MatKhau     VARCHAR(100) NOT NULL,
    Quyen       VARCHAR(20)  NOT NULL CHECK (Quyen IN ('Admin', 'NhanVien')),
    MaNV        VARCHAR(10)  NOT NULL UNIQUE REFERENCES dbo.NhanVien(MaNV),
    TrangThai   NVARCHAR(30) NOT NULL DEFAULT N'Hoạt động'
);
GO

-- 3. Bang KhachHang
CREATE TABLE dbo.KhachHang (
    MaKH    VARCHAR(10)   NOT NULL PRIMARY KEY,
    HoTen   NVARCHAR(100) NOT NULL,
    CCCD    VARCHAR(20)   NOT NULL UNIQUE,
    DiaChi  NVARCHAR(200) NOT NULL,
    SDT     VARCHAR(15)   NOT NULL UNIQUE
);
GO

-- 4. Bang XeMay
CREATE TABLE dbo.XeMay (
    MaXe        VARCHAR(10)    NOT NULL PRIMARY KEY,
    TenXe       NVARCHAR(150)  NOT NULL,
    HangSX      NVARCHAR(60)   NOT NULL,
    LoaiXe      NVARCHAR(50)   NOT NULL,
    MauSac      NVARCHAR(50)   NOT NULL,
    DungTichCC  INT            NOT NULL CHECK (DungTichCC >= 0),
    NamSX       INT            NOT NULL CHECK (NamSX BETWEEN 2000 AND YEAR(GETDATE())),
    SoLuongTon  INT            NOT NULL CHECK (SoLuongTon >= 0),
    GiaBan      DECIMAL(18, 0) NOT NULL CHECK (GiaBan > 0),
    MoTa        NVARCHAR(300)  NULL
);
GO

-- 5. Bang HoaDon
CREATE TABLE dbo.HoaDon (
    MaHD     VARCHAR(10)    NOT NULL PRIMARY KEY,
    MaNV     VARCHAR(10)    NOT NULL REFERENCES dbo.NhanVien(MaNV),
    MaKH     VARCHAR(10)    NOT NULL REFERENCES dbo.KhachHang(MaKH),
    NgayLap  DATE           NOT NULL,
    TongTien DECIMAL(18, 0) NOT NULL CHECK (TongTien >= 0),
    GhiChu   NVARCHAR(250)  NULL
);
GO

-- 6. Bang CTHoaDon
CREATE TABLE dbo.CTHoaDon (
    MaHD      VARCHAR(10)    NOT NULL REFERENCES dbo.HoaDon(MaHD) ON DELETE CASCADE,
    MaXe      VARCHAR(10)    NOT NULL REFERENCES dbo.XeMay(MaXe),
    SoLuong   INT            NOT NULL CHECK (SoLuong > 0),
    DonGia    DECIMAL(18, 0) NOT NULL CHECK (DonGia > 0),
    ThanhTien DECIMAL(18, 0) NOT NULL CHECK (ThanhTien > 0),
    CONSTRAINT PK_CTHoaDon PRIMARY KEY (MaHD, MaXe)
);
GO

-- ============================================================================
-- DU LIEU MAU (KHOP 100% VOI BO FILE XML MAC DINH)
-- ============================================================================

INSERT INTO dbo.NhanVien (MaNV, HoTen, ChucVu, DiaChi, SDT, Email) VALUES
('NV001', N'Trương Công Minh Hải', N'Quản lý cửa hàng',   N'48 Cao Thắng, Hải Châu, Đà Nẵng',       '0905111222', 'hai.tcm@xemaydanang.vn'),
('NV002', N'Lê Trọng Tín',         N'Nhân viên bán hàng', N'120 Nguyễn Văn Linh, Đà Nẵng',          '0905222333', 'tin.lt@xemaydanang.vn'),
('NV003', N'Lê Hoàng Phúc',    N'Nhân viên bán hàng', N'75 Điện Biên Phủ, Thanh Khê, Đà Nẵng','0905333444', 'phuc.lh@xemaydanang.vn'),
('NV004', N'Phạm Quốc Bảo',    N'Kỹ thuật viên',      N'210 Tôn Đức Thắng, Liên Chiểu, Đà Nẵng','0905444555','bao.pq@xemaydanang.vn');
GO

INSERT INTO dbo.TaiKhoan (TenDangNhap, MatKhau, Quyen, MaNV, TrangThai) VALUES
('admin', '123456', 'Admin',    'NV001', N'Hoạt động'),
('nv001', '123456', 'NhanVien', 'NV002', N'Hoạt động'),
('nv002', '123456', 'NhanVien', 'NV003', N'Hoạt động');
GO

INSERT INTO dbo.KhachHang (MaKH, HoTen, CCCD, DiaChi, SDT) VALUES
('KH001', N'Đặng Quang Huy',     '048098001234', N'15 Lê Duẩn, Hải Châu, Đà Nẵng',          '0914100200'),
('KH002', N'Võ Thị Mỹ Linh',     '048199005678', N'88 Ngô Quyền, Sơn Trà, Đà Nẵng',         '0914200300'),
('KH003', N'Huỳnh Tấn Phát',     '048095009012', N'32 Phan Châu Trinh, Hải Châu, Đà Nẵng',  '0914300400'),
('KH004', N'Ngô Thị Thanh Thảo', '048201003456', N'64 Nguyễn Hữu Thọ, Cẩm Lệ, Đà Nẵng',     '0914400500'),
('KH005', N'Bùi Đức Anh',        '048097007890', N'19 Võ Nguyên Giáp, Ngũ Hành Sơn, Đà Nẵng','0914500600');
GO

INSERT INTO dbo.XeMay (MaXe, TenXe, HangSX, LoaiXe, MauSac, DungTichCC, NamSX, SoLuongTon, GiaBan, MoTa) VALUES
('XE001', N'Honda Vision 2025 Tiêu Chuẩn',   N'Honda',   N'Xe tay ga', N'Trắng đen',    110, 2025, 12, 32500000,  N'Tiết kiệm nhiên liệu, khóa thông minh SmartKey, cốp rộng.'),
('XE002', N'Honda SH 160i ABS Thể Thao',     N'Honda',   N'Xe tay ga', N'Xám đen',      160, 2025,  6, 102500000, N'Phanh ABS 2 kênh, động cơ eSP+ 4 van, kết nối Bluetooth.'),
('XE003', N'Honda Air Blade 160 Đặc Biệt',   N'Honda',   N'Xe tay ga', N'Xanh đen',     160, 2025,  9, 57900000,  N'Thiết kế thể thao, phanh ABS bánh trước, cổng sạc USB.'),
('XE004', N'Honda Wave Alpha 110 Cổ Điển',   N'Honda',   N'Xe số',     N'Xám trắng',    110, 2024, 18, 18900000,  N'Bền bỉ, nhỏ gọn, tiết kiệm xăng cho sinh viên và đi làm.'),
('XE005', N'Yamaha Exciter 155 VVA GP',      N'Yamaha',  N'Xe côn tay',N'Xanh GP',      155, 2025,  8, 54000000,  N'Động cơ 155cc van biến thiên VVA, hộp số 6 cấp, phanh ABS.'),
('XE006', N'Yamaha Grande Hybrid Giới Hạn',  N'Yamaha',  N'Xe tay ga', N'Trắng ngọc',   125, 2025, 10, 51200000,  N'Động cơ Blue Core Hybrid siêu tiết kiệm, cốp 27 lít.'),
('XE007', N'Yamaha NVX 155 VVA Thế Hệ II',   N'Yamaha',  N'Xe tay ga', N'Đen mờ',       155, 2024,  7, 55300000,  N'Kiểu dáng thể thao, kết nối Y-Connect, phanh ABS.'),
('XE008', N'Suzuki Raider R150 Fi',          N'Suzuki',  N'Xe côn tay',N'Đỏ đen',       150, 2024,  5, 51190000,  N'Động cơ DOHC 4 van làm mát bằng dung dịch, tăng tốc mạnh.'),
('XE009', N'Vespa Sprint S 125 i-Get ABS',   N'Piaggio', N'Xe tay ga', N'Vàng đồng',    125, 2025,  4, 83300000,  N'Phong cách Ý sang trọng, thân thép nguyên khối, đèn LED.'),
('XE010', N'VinFast Feliz S Pin LFP',        N'VinFast', N'Xe điện',   N'Xanh rêu',       0, 2025, 11, 29700000,  N'Quãng đường 198km/lần sạc, chuẩn chống nước IP67.');
GO

INSERT INTO dbo.HoaDon (MaHD, MaNV, MaKH, NgayLap, TongTien, GhiChu) VALUES
('HD001', 'NV002', 'KH001', '2026-12-01', 32500000,  N'Khách thanh toán chuyển khoản, tặng 2 mũ bảo hiểm'),
('HD002', 'NV002', 'KH002', '2026-12-05', 102500000, N'Khách mua trọn gói bao biển số Đà Nẵng'),
('HD003', 'NV003', 'KH003', '2026-12-10', 72900000,  N'Mua 2 xe cho gia đình (1 Exciter + 1 Wave Alpha)');
GO

INSERT INTO dbo.CTHoaDon (MaHD, MaXe, SoLuong, DonGia, ThanhTien) VALUES
('HD001', 'XE001', 1, 32500000,  32500000),
('HD002', 'XE002', 1, 102500000, 102500000),
('HD003', 'XE005', 1, 54000000,  54000000),
('HD003', 'XE004', 1, 18900000,  18900000);
GO
