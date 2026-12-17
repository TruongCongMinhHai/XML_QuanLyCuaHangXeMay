using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QLCuaHangXeMay.Services;

namespace QLCuaHangXeMay.Web.Controllers;

[Authorize]
public class ThongKeController : Controller
{
    private readonly ThongKeService _thongKe;

    public ThongKeController(ThongKeService thongKe)
    {
        _thongKe = thongKe;
    }

    public IActionResult Index(DateTime? tuNgay, DateTime? denNgay)
    {
        var baoCao = _thongKe.LapBaoCao(tuNgay, denNgay);
        ViewBag.TuNgay = tuNgay?.ToString("yyyy-MM-dd");
        ViewBag.DenNgay = denNgay?.ToString("yyyy-MM-dd");
        return View(baoCao);
    }
}
