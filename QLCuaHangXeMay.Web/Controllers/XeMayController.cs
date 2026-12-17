using System.Data;
using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QLCuaHangXeMay.Models;
using QLCuaHangXeMay.Services;
using QLCuaHangXeMay.Web.Helpers;
using QLCuaHangXeMay.Web.ViewModels;

namespace QLCuaHangXeMay.Web.Controllers;

[Authorize]
public class XeMayController : Controller
{
    private readonly XmlDataService _xml;

    public XeMayController(XmlDataService xml)
    {
        _xml = xml;
    }

    public IActionResult Index(string? q, string? hang, string? loai)
    {
        var all = _xml.GetAllXeMay();
        ViewBag.HangList = all.Select(x => x.HangSX).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().OrderBy(x => x).ToList();
        ViewBag.LoaiList = all.Select(x => x.LoaiXe).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().OrderBy(x => x).ToList();
        ViewBag.Q = q;
        ViewBag.Hang = hang;
        ViewBag.Loai = loai;

        var parts = new List<string>();
        if (!string.IsNullOrWhiteSpace(q))
        {
            parts.Add($"({XmlCrudHelper.BuildContains("MaXe", q)} or {XmlCrudHelper.BuildContains("TenXe", q)} or {XmlCrudHelper.BuildContains("HangSX", q)} or {XmlCrudHelper.BuildContains("MauSac", q)})");
        }
        if (!string.IsNullOrWhiteSpace(hang))
        {
            parts.Add(XmlCrudHelper.BuildEquals("HangSX", hang));
        }
        if (!string.IsNullOrWhiteSpace(loai))
        {
            parts.Add(XmlCrudHelper.BuildEquals("LoaiXe", loai));
        }

        string predicate = string.Join(" and ", parts);
        ViewBag.XPathUsed = string.IsNullOrWhiteSpace(predicate) ? "/NewDataSet/XeMay" : $"/NewDataSet/XeMay[{predicate}]";

        DataTable dt = _xml.SearchByXPath("XeMay", predicate);
        var items = new List<XeMay>();
        foreach (DataRow row in dt.Rows)
        {
            items.Add(new XeMay
            {
                MaXe = XmlCrudHelper.CellText(row, "MaXe"),
                TenXe = XmlCrudHelper.CellText(row, "TenXe"),
                HangSX = XmlCrudHelper.CellText(row, "HangSX"),
                LoaiXe = XmlCrudHelper.CellText(row, "LoaiXe"),
                MauSac = XmlCrudHelper.CellText(row, "MauSac"),
                DungTichCC = XmlCrudHelper.CellInt(row, "DungTichCC"),
                NamSX = XmlCrudHelper.CellInt(row, "NamSX"),
                SoLuongTon = XmlCrudHelper.CellInt(row, "SoLuongTon"),
                GiaBan = XmlCrudHelper.CellDecimal(row, "GiaBan"),
                MoTa = XmlCrudHelper.CellText(row, "MoTa")
            });
        }

        return View(items);
    }

    [HttpGet]
    public IActionResult Create()
    {
        var vm = new XeMayFormViewModel
        {
            IsEdit = false,
            MaXe = _xml.GenerateNextId("XeMay", "MaXe", "XE"),
            NamSX = DateTime.Now.Year
        };
        return View("Form", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(XeMayFormViewModel vm)
    {
        vm.IsEdit = false;
        if (!ModelState.IsValid)
        {
            return View("Form", vm);
        }

        string maXe = vm.MaXe.Trim();
        if (_xml.ExistsByKey("XeMay", "MaXe", maXe))
        {
            vm.XsdErrors.Add($"Mã xe '{maXe}' đã tồn tại trong XeMay.xml.");
            return View("Form", vm);
        }

        var fields = BuildFields(vm);
        vm.XsdErrors = XmlCrudHelper.ValidateRecordAgainstXsd(_xml, "XeMay", "MaXe", maXe, fields, isUpdate: false);
        if (vm.XsdErrors.Count > 0)
        {
            return View("Form", vm);
        }

        _xml.SaveXeMay(ToEntity(vm), isUpdate: false);
        TempData["SuccessMessage"] = $"Đã thêm xe máy {maXe}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(string id)
    {
        var xe = _xml.GetXeMayByMa(id);
        if (xe == null)
        {
            TempData["ErrorMessage"] = $"Không tìm thấy xe máy {id}.";
            return RedirectToAction(nameof(Index));
        }

        var vm = new XeMayFormViewModel
        {
            IsEdit = true,
            MaXe = xe.MaXe,
            TenXe = xe.TenXe,
            HangSX = xe.HangSX,
            LoaiXe = xe.LoaiXe,
            MauSac = xe.MauSac,
            DungTichCC = xe.DungTichCC,
            NamSX = xe.NamSX,
            SoLuongTon = xe.SoLuongTon,
            GiaBan = xe.GiaBan,
            MoTa = xe.MoTa
        };
        return View("Form", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(XeMayFormViewModel vm)
    {
        vm.IsEdit = true;
        if (!ModelState.IsValid)
        {
            return View("Form", vm);
        }

        string maXe = vm.MaXe.Trim();
        if (!_xml.ExistsByKey("XeMay", "MaXe", maXe))
        {
            vm.XsdErrors.Add($"Không tìm thấy xe máy '{maXe}' trong XeMay.xml.");
            return View("Form", vm);
        }

        var fields = BuildFields(vm);
        vm.XsdErrors = XmlCrudHelper.ValidateRecordAgainstXsd(_xml, "XeMay", "MaXe", maXe, fields, isUpdate: true);
        if (vm.XsdErrors.Count > 0)
        {
            return View("Form", vm);
        }

        _xml.SaveXeMay(ToEntity(vm), isUpdate: true);
        TempData["SuccessMessage"] = $"Đã cập nhật xe máy {maXe}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(string id)
    {
        bool used = _xml.GetAllCTHoaDon().Any(c => string.Equals(c.MaXe, id, StringComparison.OrdinalIgnoreCase));
        if (used)
        {
            TempData["ErrorMessage"] = $"Không thể xóa xe {id} vì đã có trong chi tiết hóa đơn.";
            return RedirectToAction(nameof(Index));
        }

        if (_xml.DeleteRecord("XeMay", "MaXe", id))
        {
            TempData["SuccessMessage"] = $"Đã xóa xe máy {id}.";
        }
        else
        {
            TempData["ErrorMessage"] = $"Không tìm thấy xe máy {id}.";
        }

        return RedirectToAction(nameof(Index));
    }

    private static Dictionary<string, string> BuildFields(XeMayFormViewModel vm) => new()
    {
        ["MaXe"] = vm.MaXe.Trim(),
        ["TenXe"] = vm.TenXe.Trim(),
        ["HangSX"] = vm.HangSX.Trim(),
        ["LoaiXe"] = vm.LoaiXe.Trim(),
        ["MauSac"] = vm.MauSac.Trim(),
        ["DungTichCC"] = vm.DungTichCC.ToString(CultureInfo.InvariantCulture),
        ["NamSX"] = vm.NamSX.ToString(CultureInfo.InvariantCulture),
        ["SoLuongTon"] = vm.SoLuongTon.ToString(CultureInfo.InvariantCulture),
        ["GiaBan"] = vm.GiaBan.ToString("0", CultureInfo.InvariantCulture),
        ["MoTa"] = (vm.MoTa ?? string.Empty).Trim()
    };

    private static XeMay ToEntity(XeMayFormViewModel vm) => new()
    {
        MaXe = vm.MaXe.Trim(),
        TenXe = vm.TenXe.Trim(),
        HangSX = vm.HangSX.Trim(),
        LoaiXe = vm.LoaiXe.Trim(),
        MauSac = vm.MauSac.Trim(),
        DungTichCC = vm.DungTichCC,
        NamSX = vm.NamSX,
        SoLuongTon = vm.SoLuongTon,
        GiaBan = vm.GiaBan,
        MoTa = (vm.MoTa ?? string.Empty).Trim()
    };
}
