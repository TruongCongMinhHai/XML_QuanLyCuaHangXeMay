using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QLCuaHangXeMay.Models;
using QLCuaHangXeMay.Services;
using QLCuaHangXeMay.Web.Helpers;
using QLCuaHangXeMay.Web.ViewModels;

namespace QLCuaHangXeMay.Web.Controllers;

[Authorize(Policy = "Admin")]
public class TaiKhoanController : Controller
{
    private readonly XmlDataService _xml;

    public TaiKhoanController(XmlDataService xml)
    {
        _xml = xml;
    }

    public IActionResult Index(string? q, string? quyen, string? trangThai)
    {
        var nvDict = _xml.GetAllNhanVien().ToDictionary(x => x.MaNV, x => x.HoTen, StringComparer.OrdinalIgnoreCase);
        ViewBag.NhanVienMap = nvDict;
        ViewBag.Q = q;
        ViewBag.Quyen = quyen;
        ViewBag.TrangThai = trangThai;

        var parts = new List<string>();
        if (!string.IsNullOrWhiteSpace(q))
        {
            parts.Add($"({XmlCrudHelper.BuildContains("TenDangNhap", q)} or {XmlCrudHelper.BuildContains("MaNV", q)})");
        }
        if (!string.IsNullOrWhiteSpace(quyen))
        {
            parts.Add(XmlCrudHelper.BuildEquals("Quyen", quyen));
        }
        if (!string.IsNullOrWhiteSpace(trangThai))
        {
            parts.Add(XmlCrudHelper.BuildEquals("TrangThai", trangThai));
        }

        string predicate = string.Join(" and ", parts);
        ViewBag.XPathUsed = string.IsNullOrWhiteSpace(predicate) ? "/NewDataSet/TaiKhoan" : $"/NewDataSet/TaiKhoan[{predicate}]";

        DataTable dt = _xml.SearchByXPath("TaiKhoan", predicate);
        var items = new List<TaiKhoan>();
        foreach (DataRow row in dt.Rows)
        {
            items.Add(new TaiKhoan
            {
                TenDangNhap = XmlCrudHelper.CellText(row, "TenDangNhap"),
                MatKhau = XmlCrudHelper.CellText(row, "MatKhau"),
                Quyen = XmlCrudHelper.CellText(row, "Quyen"),
                MaNV = XmlCrudHelper.CellText(row, "MaNV"),
                TrangThai = XmlCrudHelper.CellText(row, "TrangThai")
            });
        }

        return View(items);
    }

    [HttpGet]
    public IActionResult Create()
    {
        var vm = new TaiKhoanFormViewModel
        {
            IsEdit = false,
            Quyen = "NhanVien",
            TrangThai = "Hoạt động",
            NhanVienList = _xml.GetAllNhanVien()
        };
        return View("Form", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(TaiKhoanFormViewModel vm)
    {
        vm.IsEdit = false;
        vm.NhanVienList = _xml.GetAllNhanVien();
        if (!ModelState.IsValid)
        {
            return View("Form", vm);
        }

        string user = vm.TenDangNhap.Trim();
        if (_xml.ExistsByKey("TaiKhoan", "TenDangNhap", user))
        {
            vm.XsdErrors.Add($"Tên đăng nhập '{user}' đã tồn tại trong TaiKhoan.xml.");
            return View("Form", vm);
        }

        var fields = BuildFields(vm);
        vm.XsdErrors = XmlCrudHelper.ValidateRecordAgainstXsd(_xml, "TaiKhoan", "TenDangNhap", user, fields, isUpdate: false);
        if (vm.XsdErrors.Count > 0)
        {
            return View("Form", vm);
        }

        _xml.SaveTaiKhoan(ToEntity(vm), isUpdate: false);
        TempData["SuccessMessage"] = $"Đã thêm tài khoản {user}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(string id)
    {
        var tk = _xml.GetAllTaiKhoan().FirstOrDefault(x => string.Equals(x.TenDangNhap, id, StringComparison.OrdinalIgnoreCase));
        if (tk == null)
        {
            TempData["ErrorMessage"] = $"Không tìm thấy tài khoản {id}.";
            return RedirectToAction(nameof(Index));
        }

        var vm = new TaiKhoanFormViewModel
        {
            IsEdit = true,
            TenDangNhap = tk.TenDangNhap,
            MatKhau = tk.MatKhau,
            Quyen = tk.Quyen,
            MaNV = tk.MaNV,
            TrangThai = tk.TrangThai,
            NhanVienList = _xml.GetAllNhanVien()
        };
        return View("Form", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(TaiKhoanFormViewModel vm)
    {
        vm.IsEdit = true;
        vm.NhanVienList = _xml.GetAllNhanVien();
        if (!ModelState.IsValid)
        {
            return View("Form", vm);
        }

        string user = vm.TenDangNhap.Trim();
        if (!_xml.ExistsByKey("TaiKhoan", "TenDangNhap", user))
        {
            vm.XsdErrors.Add($"Không tìm thấy tài khoản '{user}' trong TaiKhoan.xml.");
            return View("Form", vm);
        }

        var fields = BuildFields(vm);
        vm.XsdErrors = XmlCrudHelper.ValidateRecordAgainstXsd(_xml, "TaiKhoan", "TenDangNhap", user, fields, isUpdate: true);
        if (vm.XsdErrors.Count > 0)
        {
            return View("Form", vm);
        }

        _xml.SaveTaiKhoan(ToEntity(vm), isUpdate: true);
        TempData["SuccessMessage"] = $"Đã cập nhật tài khoản {user}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(string id)
    {
        if (string.Equals(id, User.Identity?.Name, StringComparison.OrdinalIgnoreCase))
        {
            TempData["ErrorMessage"] = "Không thể xóa tài khoản đang đăng nhập.";
            return RedirectToAction(nameof(Index));
        }

        if (_xml.DeleteRecord("TaiKhoan", "TenDangNhap", id))
        {
            TempData["SuccessMessage"] = $"Đã xóa tài khoản {id}.";
        }
        else
        {
            TempData["ErrorMessage"] = $"Không tìm thấy tài khoản {id}.";
        }

        return RedirectToAction(nameof(Index));
    }

    private static Dictionary<string, string> BuildFields(TaiKhoanFormViewModel vm) => new()
    {
        ["TenDangNhap"] = vm.TenDangNhap.Trim(),
        ["MatKhau"] = vm.MatKhau.Trim(),
        ["Quyen"] = vm.Quyen.Trim(),
        ["MaNV"] = vm.MaNV.Trim(),
        ["TrangThai"] = vm.TrangThai.Trim()
    };

    private static TaiKhoan ToEntity(TaiKhoanFormViewModel vm) => new()
    {
        TenDangNhap = vm.TenDangNhap.Trim(),
        MatKhau = vm.MatKhau.Trim(),
        Quyen = vm.Quyen.Trim(),
        MaNV = vm.MaNV.Trim(),
        TrangThai = vm.TrangThai.Trim()
    };
}
