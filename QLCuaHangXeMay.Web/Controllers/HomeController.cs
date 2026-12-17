using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QLCuaHangXeMay.Services;
using QLCuaHangXeMay.Web.ViewModels;

namespace QLCuaHangXeMay.Web.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly XmlDataService _xml;
    private readonly ThongKeService _thongKe;

    public HomeController(XmlDataService xml, ThongKeService thongKe)
    {
        _xml = xml;
        _thongKe = thongKe;
    }

    public IActionResult Index()
    {
        var xeList = _xml.GetAllXeMay();
        var khMap = _xml.GetAllKhachHang().ToDictionary(x => x.MaKH, x => x.HoTen, StringComparer.OrdinalIgnoreCase);
        var nvMap = _xml.GetAllNhanVien().ToDictionary(x => x.MaNV, x => x.HoTen, StringComparer.OrdinalIgnoreCase);
        var hdList = _xml.GetAllHoaDon();
        var baoCao = _thongKe.LapBaoCao();

        var recent = hdList
            .OrderByDescending(h => h.NgayLap)
            .ThenByDescending(h => h.MaHD)
            .Take(5)
            .Select(h => new HoaDonListItemViewModel
            {
                MaHD = h.MaHD,
                NgayLap = h.NgayLap,
                MaKH = h.MaKH,
                TenKH = khMap.TryGetValue(h.MaKH, out var tk) ? tk : h.MaKH,
                MaNV = h.MaNV,
                TenNV = nvMap.TryGetValue(h.MaNV, out var tn) ? tn : h.MaNV,
                TongTien = h.TongTien,
                GhiChu = h.GhiChu
            })
            .ToList();

        var vm = new HomeIndexViewModel
        {
            SoXeMay = xeList.Count,
            SoKhachHang = khMap.Count,
            SoNhanVien = nvMap.Count,
            SoHoaDon = hdList.Count,
            TongDoanhThu = baoCao.TongDoanhThu,
            TongTonKho = baoCao.TongTon,
            SoXeSapHet = xeList.Count(x => x.SoLuongTon <= ThongKeService.NguongSapHet),
            HoaDonGanDay = recent,
            TopBanChay = baoCao.TheoXe.Take(5).ToList()
        };
        return View(vm);
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
