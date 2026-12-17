namespace QLCuaHangXeMay.Web.ViewModels;

public class HomeIndexViewModel
{
    public int SoXeMay { get; set; }
    public int SoKhachHang { get; set; }
    public int SoNhanVien { get; set; }
    public int SoHoaDon { get; set; }

    public bool CoDuLieu => SoXeMay + SoKhachHang + SoNhanVien + SoHoaDon > 0;
}
