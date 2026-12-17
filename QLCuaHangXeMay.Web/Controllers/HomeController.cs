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

    public HomeController(XmlDataService xml)
    {
        _xml = xml;
    }

    public IActionResult Index()
    {
        var vm = new HomeIndexViewModel
        {
            SoXeMay = _xml.GetAllXeMay().Count,
            SoKhachHang = _xml.GetAllKhachHang().Count,
            SoNhanVien = _xml.GetAllNhanVien().Count,
            SoHoaDon = _xml.GetAllHoaDon().Count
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
