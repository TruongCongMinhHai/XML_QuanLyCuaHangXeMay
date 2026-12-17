using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QLCuaHangXeMay.Models;
using QLCuaHangXeMay.Services;
using QLCuaHangXeMay.Web.Helpers;
using QLCuaHangXeMay.Web.ViewModels;

namespace QLCuaHangXeMay.Web.Controllers;

[Authorize]
public class KhachHangController : Controller
{
    private readonly XmlDataService _xml;

    public KhachHangController(XmlDataService xml)
    {
        _xml = xml;
    }

    public IActionResult Index(string? q)
    {
        ViewBag.Q = q;
        string predicate = string.IsNullOrWhiteSpace(q)
            ? string.Empty
            : $"{XmlCrudHelper.BuildContains("MaKH", q)} or {XmlCrudHelper.BuildContains("HoTen", q)} or {XmlCrudHelper.BuildContains("CCCD", q)} or {XmlCrudHelper.BuildContains("SDT", q)} or {XmlCrudHelper.BuildContains("DiaChi", q)}";

        ViewBag.XPathUsed = string.IsNullOrWhiteSpace(predicate) ? "/NewDataSet/KhachHang" : $"/NewDataSet/KhachHang[{predicate}]";

        DataTable dt = _xml.SearchByXPath("KhachHang", predicate);
        var items = new List<KhachHang>();
        foreach (DataRow row in dt.Rows)
        {
            items.Add(new KhachHang
            {
                MaKH = XmlCrudHelper.CellText(row, "MaKH"),
                HoTen = XmlCrudHelper.CellText(row, "HoTen"),
                CCCD = XmlCrudHelper.CellText(row, "CCCD"),
                DiaChi = XmlCrudHelper.CellText(row, "DiaChi"),
                SDT = XmlCrudHelper.CellText(row, "SDT")
            });
        }

        return View(items);
    }

    [HttpGet]
    public IActionResult Create()
    {
        var vm = new KhachHangFormViewModel
        {
            IsEdit = false,
            MaKH = _xml.GenerateNextId("KhachHang", "MaKH", "KH")
        };
        return View("Form", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(KhachHangFormViewModel vm)
    {
        vm.IsEdit = false;
        if (!ModelState.IsValid)
        {
            return View("Form", vm);
        }

        string maKH = vm.MaKH.Trim();
        if (_xml.ExistsByKey("KhachHang", "MaKH", maKH))
        {
            vm.XsdErrors.Add($"Mã khách hàng '{maKH}' đã tồn tại trong KhachHang.xml.");
            return View("Form", vm);
        }

        var fields = BuildFields(vm);
        vm.XsdErrors = XmlCrudHelper.ValidateRecordAgainstXsd(_xml, "KhachHang", "MaKH", maKH, fields, isUpdate: false);
        if (vm.XsdErrors.Count > 0)
        {
            return View("Form", vm);
        }

        _xml.SaveKhachHang(ToEntity(vm), isUpdate: false);
        TempData["SuccessMessage"] = $"Đã thêm khách hàng {maKH}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(string id)
    {
        var kh = _xml.GetAllKhachHang().FirstOrDefault(x => string.Equals(x.MaKH, id, StringComparison.OrdinalIgnoreCase));
        if (kh == null)
        {
            TempData["ErrorMessage"] = $"Không tìm thấy khách hàng {id}.";
            return RedirectToAction(nameof(Index));
        }

        var vm = new KhachHangFormViewModel
        {
            IsEdit = true,
            MaKH = kh.MaKH,
            HoTen = kh.HoTen,
            CCCD = kh.CCCD,
            DiaChi = kh.DiaChi,
            SDT = kh.SDT
        };
        return View("Form", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(KhachHangFormViewModel vm)
    {
        vm.IsEdit = true;
        if (!ModelState.IsValid)
        {
            return View("Form", vm);
        }

        string maKH = vm.MaKH.Trim();
        if (!_xml.ExistsByKey("KhachHang", "MaKH", maKH))
        {
            vm.XsdErrors.Add($"Không tìm thấy khách hàng '{maKH}' trong KhachHang.xml.");
            return View("Form", vm);
        }

        var fields = BuildFields(vm);
        vm.XsdErrors = XmlCrudHelper.ValidateRecordAgainstXsd(_xml, "KhachHang", "MaKH", maKH, fields, isUpdate: true);
        if (vm.XsdErrors.Count > 0)
        {
            return View("Form", vm);
        }

        _xml.SaveKhachHang(ToEntity(vm), isUpdate: true);
        TempData["SuccessMessage"] = $"Đã cập nhật khách hàng {maKH}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(string id)
    {
        bool used = _xml.GetAllHoaDon().Any(h => string.Equals(h.MaKH, id, StringComparison.OrdinalIgnoreCase));
        if (used)
        {
            TempData["ErrorMessage"] = $"Không thể xóa khách hàng {id} vì đã có hóa đơn.";
            return RedirectToAction(nameof(Index));
        }

        if (_xml.DeleteRecord("KhachHang", "MaKH", id))
        {
            TempData["SuccessMessage"] = $"Đã xóa khách hàng {id}.";
        }
        else
        {
            TempData["ErrorMessage"] = $"Không tìm thấy khách hàng {id}.";
        }

        return RedirectToAction(nameof(Index));
    }

    private static Dictionary<string, string> BuildFields(KhachHangFormViewModel vm) => new()
    {
        ["MaKH"] = vm.MaKH.Trim(),
        ["HoTen"] = vm.HoTen.Trim(),
        ["CCCD"] = vm.CCCD.Trim(),
        ["DiaChi"] = vm.DiaChi.Trim(),
        ["SDT"] = vm.SDT.Trim()
    };

    private static KhachHang ToEntity(KhachHangFormViewModel vm) => new()
    {
        MaKH = vm.MaKH.Trim(),
        HoTen = vm.HoTen.Trim(),
        CCCD = vm.CCCD.Trim(),
        DiaChi = vm.DiaChi.Trim(),
        SDT = vm.SDT.Trim()
    };
}
