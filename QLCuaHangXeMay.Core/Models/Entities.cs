namespace QLCuaHangXeMay.Models;

public class NhanVien
{
    public string MaNV { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public string ChucVu { get; set; } = string.Empty;
    public string DiaChi { get; set; } = string.Empty;
    public string SDT { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public class TaiKhoan
{
    public string TenDangNhap { get; set; } = string.Empty;
    public string MatKhau { get; set; } = string.Empty;
    public string Quyen { get; set; } = "NhanVien";
    public string MaNV { get; set; } = string.Empty;
    public string TrangThai { get; set; } = "Hoạt động";
}

public class KhachHang
{
    public string MaKH { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public string CCCD { get; set; } = string.Empty;
    public string DiaChi { get; set; } = string.Empty;
    public string SDT { get; set; } = string.Empty;
}

public class XeMay
{
    public string MaXe { get; set; } = string.Empty;
    public string TenXe { get; set; } = string.Empty;
    public string HangSX { get; set; } = string.Empty;
    public string LoaiXe { get; set; } = string.Empty;
    public string MauSac { get; set; } = string.Empty;
    public int DungTichCC { get; set; }
    public int NamSX { get; set; }
    public int SoLuongTon { get; set; }
    public decimal GiaBan { get; set; }
    public string MoTa { get; set; } = string.Empty;
}

public class HoaDon
{
    public string MaHD { get; set; } = string.Empty;
    public string MaNV { get; set; } = string.Empty;
    public string MaKH { get; set; } = string.Empty;
    public string NgayLap { get; set; } = DateTime.Today.ToString("yyyy-MM-dd");
    public decimal TongTien { get; set; }
    public string GhiChu { get; set; } = string.Empty;
}

public class CTHoaDon
{
    public string MaHD { get; set; } = string.Empty;
    public string MaXe { get; set; } = string.Empty;
    public int SoLuong { get; set; }
    public decimal DonGia { get; set; }
    public decimal ThanhTien { get; set; }
}

public class DbConfig
{
    public string Server { get; set; } = ".";
    public string Database { get; set; } = "QLCuaHangXeMay";
    public bool IntegratedSecurity { get; set; } = true;
    public string UserId { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool TrustServerCertificate { get; set; } = true;

    public string BuildConnectionString()
    {
        if (IntegratedSecurity)
        {
            return $"Server={Server};Database={Database};Integrated Security=True;TrustServerCertificate={TrustServerCertificate};";
        }
        return $"Server={Server};Database={Database};User Id={UserId};Password={Password};TrustServerCertificate={TrustServerCertificate};";
    }
}

public class ValidationResultItem
{
    public string TableName { get; set; } = string.Empty;
    public string XmlFileName { get; set; } = string.Empty;
    public string XsdFileName { get; set; } = string.Empty;
    public bool IsValid { get; set; }
    public List<string> Errors { get; set; } = new();
    public string Summary => IsValid ? "Hợp lệ (0 lỗi)" : $"Không hợp lệ ({Errors.Count} lỗi)";
}
