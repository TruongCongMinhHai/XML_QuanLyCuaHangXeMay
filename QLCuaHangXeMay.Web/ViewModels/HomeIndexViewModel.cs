using QLCuaHangXeMay.Services;

namespace QLCuaHangXeMay.Web.ViewModels;

public class HomeIndexViewModel
{
    public int SoXeMay { get; set; }
    public int SoKhachHang { get; set; }
    public int SoNhanVien { get; set; }
    public int SoHoaDon { get; set; }
    public decimal TongDoanhThu { get; set; }
    public int TongTonKho { get; set; }
    public int SoXeSapHet { get; set; }
    public List<HoaDonListItemViewModel> HoaDonGanDay { get; set; } = new();
    public List<DoanhThuXe> TopBanChay { get; set; } = new();

    public bool CoDuLieu => SoXeMay + SoKhachHang + SoNhanVien + SoHoaDon > 0;
}
