using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QLCuaHangXeMay.Models;
using QLCuaHangXeMay.Services;
using QLCuaHangXeMay.Web.Helpers;
using QLCuaHangXeMay.Web.ViewModels;

namespace QLCuaHangXeMay.Web.Controllers;

[Authorize(Policy = "Admin")]
public class NhanVienController : Controller
{
    private readonly XmlDataService _xml;

    public NhanVienController(XmlDataService xml)
    {
        _xml = xml;
    }

    public IActionResult Index(string? q, string? chucVu)
    {
        var all = _xml.GetAllNhanVien();
        ViewBag.ChucVuList = all.Select(x => x.ChucVu).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().OrderBy(x => x).ToList();
        ViewBag.Q = q;
        ViewBag.ChucVu = chucVu;

        var parts = new List<string>();
        if (!string.IsNullOrWhiteSpace(q))
        {
            parts.Add($"({XmlCrudHelper.BuildContains("MaNV", q)} or {XmlCrudHelper.BuildContains("HoTen", q)} or {XmlCrudHelper.BuildContains("SDT", q)} or {XmlCrudHelper.BuildContains("Email", q)} or {XmlCrudHelper.BuildContains("DiaChi", q)})");
        }
        if (!string.IsNullOrWhiteSpace(chucVu))
        {
            parts.Add(XmlCrudHelper.BuildEquals("ChucVu", chucVu));
        }

        string predicate = string.Join(" and ", parts);
        ViewBag.XPathUsed = string.IsNullOrWhiteSpace(predicate) ? "/NewDataSet/NhanVien" : $"/NewDataSet/NhanVien[{predicate}]";

        DataTable dt = _xml.SearchByXPath("NhanVien", predicate);
        var items = new List<NhanVien>();
        foreach (DataRow row in dt.Rows)
        {
            items.Add(new NhanVien
            {
                MaNV = XmlCrudHelper.CellText(row, "MaNV"),
                HoTen = XmlCrudHelper.CellText(row, "HoTen"),
                ChucVu = XmlCrudHelper.CellText(row, "ChucVu"),
                DiaChi = XmlCrudHelper.CellText(row, "DiaChi"),
                SDT = XmlCrudHelper.CellText(row, "SDT"),
                Email = XmlCrudHelper.CellText(row, "Email")
            });
        }

        return View(items);
    }

    [HttpGet]
    public IActionResult Create()
    {
        var vm = new NhanVienFormViewModel
        {
            IsEdit = false,
            MaNV = _xml.GenerateNextId("NhanVien", "MaNV", "NV")
        };
        return View("Form", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(NhanVienFormViewModel vm)
    {
        vm.IsEdit = false;
        if (!ModelState.IsValid)
        {
            return View("Form", vm);
        }

        string maNV = vm.MaNV.Trim();
        if (_xml.ExistsByKey("NhanVien", "MaNV", maNV))
        {
            vm.XsdErrors.Add($"Mã nhân viên '{maNV}' đã tồn tại trong NhanVien.xml.");
            return View("Form", vm);
        }

        var fields = BuildFields(vm);
        vm.XsdErrors = XmlCrudHelper.ValidateRecordAgainstXsd(_xml, "NhanVien", "MaNV", maNV, fields, isUpdate: false);
        if (vm.XsdErrors.Count > 0)
        {
            return View("Form", vm);
        }

        _xml.SaveNhanVien(ToEntity(vm), isUpdate: false);
        TempData["SuccessMessage"] = $"Đã thêm nhân viên {maNV}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(string id)
    {
        var nv = _xml.GetNhanVienByMa(id);
        if (nv == null)
        {
            TempData["ErrorMessage"] = $"Không tìm thấy nhân viên {id}.";
            return RedirectToAction(nameof(Index));
        }

        var vm = new NhanVienFormViewModel
        {
            IsEdit = true,
            MaNV = nv.MaNV,
            HoTen = nv.HoTen,
            ChucVu = nv.ChucVu,
            DiaChi = nv.DiaChi,
            SDT = nv.SDT,
            Email = nv.Email
        };
        return View("Form", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(NhanVienFormViewModel vm)
    {
        vm.IsEdit = true;
        if (!ModelState.IsValid)
        {
            return View("Form", vm);
        }

        string maNV = vm.MaNV.Trim();
        if (!_xml.ExistsByKey("NhanVien", "MaNV", maNV))
        {
            vm.XsdErrors.Add($"Không tìm thấy nhân viên '{maNV}' trong NhanVien.xml.");
            return View("Form", vm);
        }

        var fields = BuildFields(vm);
        vm.XsdErrors = XmlCrudHelper.ValidateRecordAgainstXsd(_xml, "NhanVien", "MaNV", maNV, fields, isUpdate: true);
        if (vm.XsdErrors.Count > 0)
        {
            return View("Form", vm);
        }

        _xml.SaveNhanVien(ToEntity(vm), isUpdate: true);
        TempData["SuccessMessage"] = $"Đã cập nhật nhân viên {maNV}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(string id)
    {
        bool hasAccount = _xml.GetAllTaiKhoan().Any(t => string.Equals(t.MaNV, id, StringComparison.OrdinalIgnoreCase));
        if (hasAccount)
        {
            TempData["ErrorMessage"] = $"Không thể xóa nhân viên {id} vì đang có tài khoản đăng nhập.";
            return RedirectToAction(nameof(Index));
        }

        bool hasInvoice = _xml.GetAllHoaDon().Any(h => string.Equals(h.MaNV, id, StringComparison.OrdinalIgnoreCase));
        if (hasInvoice)
        {
            TempData["ErrorMessage"] = $"Không thể xóa nhân viên {id} vì đã lập hóa đơn.";
            return RedirectToAction(nameof(Index));
        }

        if (_xml.DeleteRecord("NhanVien", "MaNV", id))
        {
            TempData["SuccessMessage"] = $"Đã xóa nhân viên {id}.";
        }
        else
        {
            TempData["ErrorMessage"] = $"Không tìm thấy nhân viên {id}.";
        }

        return RedirectToAction(nameof(Index));
    }

    private static Dictionary<string, string> BuildFields(NhanVienFormViewModel vm) => new()
    {
        ["MaNV"] = vm.MaNV.Trim(),
        ["HoTen"] = vm.HoTen.Trim(),
        ["ChucVu"] = vm.ChucVu.Trim(),
        ["DiaChi"] = vm.DiaChi.Trim(),
        ["SDT"] = vm.SDT.Trim(),
        ["Email"] = (vm.Email ?? string.Empty).Trim()
    };

    private static NhanVien ToEntity(NhanVienFormViewModel vm) => new()
    {
        MaNV = vm.MaNV.Trim(),
        HoTen = vm.HoTen.Trim(),
        ChucVu = vm.ChucVu.Trim(),
        DiaChi = vm.DiaChi.Trim(),
        SDT = vm.SDT.Trim(),
        Email = (vm.Email ?? string.Empty).Trim()
    };
}
