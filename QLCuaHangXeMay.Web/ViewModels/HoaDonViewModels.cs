using System.ComponentModel.DataAnnotations;
using QLCuaHangXeMay.Models;

namespace QLCuaHangXeMay.Web.ViewModels;

public class HoaDonListItemViewModel
{
    public string MaHD { get; set; } = string.Empty;
    public string NgayLap { get; set; } = string.Empty;
    public string MaKH { get; set; } = string.Empty;
    public string TenKH { get; set; } = string.Empty;
    public string MaNV { get; set; } = string.Empty;
    public string TenNV { get; set; } = string.Empty;
    public decimal TongTien { get; set; }
    public string GhiChu { get; set; } = string.Empty;
}

public class HoaDonDetailRowViewModel
{
    public string MaXe { get; set; } = string.Empty;
    public string TenXe { get; set; } = string.Empty;
    public string HangSX { get; set; } = string.Empty;
    public int SoLuong { get; set; }
    public decimal DonGia { get; set; }
    public decimal ThanhTien { get; set; }
}

public class HoaDonDetailViewModel
{
    public string MaHD { get; set; } = string.Empty;
    public string NgayLap { get; set; } = string.Empty;
    public string MaKH { get; set; } = string.Empty;
    public string TenKH { get; set; } = string.Empty;
    public string SdtKH { get; set; } = string.Empty;
    public string MaNV { get; set; } = string.Empty;
    public string TenNV { get; set; } = string.Empty;
    public decimal TongTien { get; set; }
    public string GhiChu { get; set; } = string.Empty;
    public List<HoaDonDetailRowViewModel> Details { get; set; } = new();
}

public class HoaDonLineInput
{
    public string MaXe { get; set; } = string.Empty;
    public int SoLuong { get; set; } = 1;
}

public class HoaDonCreateViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập mã hóa đơn.")]
    [Display(Name = "Mã hóa đơn")]
    public string MaHD { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn khách hàng.")]
    [Display(Name = "Khách hàng")]
    public string MaKH { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn ngày lập.")]
    [Display(Name = "Ngày lập")]
    public string NgayLap { get; set; } = DateTime.Today.ToString("yyyy-MM-dd");

    [Display(Name = "Ghi chú")]
    public string? GhiChu { get; set; }

    public List<HoaDonLineInput> Items { get; set; } = new() { new HoaDonLineInput() };
    public List<KhachHang> KhachHangList { get; set; } = new();
    public List<XeMay> XeMayList { get; set; } = new();
    public List<string> Errors { get; set; } = new();
}
