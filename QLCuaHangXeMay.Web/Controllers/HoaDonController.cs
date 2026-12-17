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
public class HoaDonController : Controller
{
    private readonly XmlDataService _xml;

    public HoaDonController(XmlDataService xml)
    {
        _xml = xml;
    }

    public IActionResult Index(string? q, DateTime? tuNgay, DateTime? denNgay)
    {
        var khMap = _xml.GetAllKhachHang().ToDictionary(x => x.MaKH, x => x.HoTen, StringComparer.OrdinalIgnoreCase);
        var nvMap = _xml.GetAllNhanVien().ToDictionary(x => x.MaNV, x => x.HoTen, StringComparer.OrdinalIgnoreCase);

        ViewBag.Q = q;
        ViewBag.TuNgay = tuNgay?.ToString("yyyy-MM-dd");
        ViewBag.DenNgay = denNgay?.ToString("yyyy-MM-dd");

        var parts = new List<string>();
        if (!string.IsNullOrWhiteSpace(q))
        {
            parts.Add($"({XmlCrudHelper.BuildContains("MaHD", q)} or {XmlCrudHelper.BuildContains("MaKH", q)} or {XmlCrudHelper.BuildContains("MaNV", q)} or {XmlCrudHelper.BuildContains("GhiChu", q)})");
        }
        if (tuNgay != null)
        {
            parts.Add($"number(translate(NgayLap, '-', '')) >= {tuNgay.Value.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}");
        }
        if (denNgay != null)
        {
            parts.Add($"number(translate(NgayLap, '-', '')) <= {denNgay.Value.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}");
        }

        string predicate = string.Join(" and ", parts);
        ViewBag.XPathUsed = string.IsNullOrWhiteSpace(predicate) ? "/NewDataSet/HoaDon" : $"/NewDataSet/HoaDon[{predicate}]";

        DataTable dt = _xml.SearchByXPath("HoaDon", predicate);
        var list = new List<HoaDonListItemViewModel>();
        foreach (DataRow row in dt.Rows)
        {
            string maKH = XmlCrudHelper.CellText(row, "MaKH");
            string maNV = XmlCrudHelper.CellText(row, "MaNV");
            list.Add(new HoaDonListItemViewModel
            {
                MaHD = XmlCrudHelper.CellText(row, "MaHD"),
                NgayLap = XmlCrudHelper.CellText(row, "NgayLap"),
                MaKH = maKH,
                TenKH = khMap.TryGetValue(maKH, out var tk) ? tk : maKH,
                MaNV = maNV,
                TenNV = nvMap.TryGetValue(maNV, out var tn) ? tn : maNV,
                TongTien = XmlCrudHelper.CellDecimal(row, "TongTien"),
                GhiChu = XmlCrudHelper.CellText(row, "GhiChu")
            });
        }

        list = list.OrderByDescending(x => x.NgayLap).ThenByDescending(x => x.MaHD).ToList();
        return View(list);
    }

    public IActionResult Details(string id)
    {
        var hd = _xml.GetAllHoaDon().FirstOrDefault(h => string.Equals(h.MaHD, id, StringComparison.OrdinalIgnoreCase));
        if (hd == null)
        {
            TempData["ErrorMessage"] = $"Không tìm thấy hóa đơn {id}.";
            return RedirectToAction(nameof(Index));
        }

        var kh = _xml.GetAllKhachHang().FirstOrDefault(k => string.Equals(k.MaKH, hd.MaKH, StringComparison.OrdinalIgnoreCase));
        var nv = _xml.GetNhanVienByMa(hd.MaNV);
        var xeMap = _xml.GetAllXeMay().ToDictionary(x => x.MaXe, x => x, StringComparer.OrdinalIgnoreCase);

        var details = _xml.GetAllCTHoaDon(hd.MaHD).Select(ct =>
        {
            xeMap.TryGetValue(ct.MaXe, out var xe);
            return new HoaDonDetailRowViewModel
            {
                MaXe = ct.MaXe,
                TenXe = xe?.TenXe ?? "(xe đã xóa)",
                HangSX = xe?.HangSX ?? string.Empty,
                SoLuong = ct.SoLuong,
                DonGia = ct.DonGia,
                ThanhTien = ct.ThanhTien
            };
        }).ToList();

        var vm = new HoaDonDetailViewModel
        {
            MaHD = hd.MaHD,
            NgayLap = hd.NgayLap,
            MaKH = hd.MaKH,
            TenKH = kh?.HoTen ?? hd.MaKH,
            SdtKH = kh?.SDT ?? string.Empty,
            MaNV = hd.MaNV,
            TenNV = nv?.HoTen ?? hd.MaNV,
            TongTien = hd.TongTien,
            GhiChu = hd.GhiChu,
            Details = details
        };

        return View(vm);
    }

    [HttpGet]
    public IActionResult Create()
    {
        var vm = new HoaDonCreateViewModel
        {
            MaHD = _xml.GenerateSequentialId("HoaDon", "MaHD", "HD"),
            NgayLap = DateTime.Today.ToString("yyyy-MM-dd"),
            Items = new List<HoaDonLineInput> { new() },
            KhachHangList = _xml.GetAllKhachHang(),
            XeMayList = _xml.GetAllXeMay().Where(x => x.SoLuongTon > 0).ToList()
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(HoaDonCreateViewModel vm)
    {
        vm.KhachHangList = _xml.GetAllKhachHang();
        vm.XeMayList = _xml.GetAllXeMay().Where(x => x.SoLuongTon > 0).ToList();

        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        string maHD = vm.MaHD.Trim();
        if (_xml.ExistsByKey("HoaDon", "MaHD", maHD))
        {
            vm.Errors.Add($"Mã hóa đơn '{maHD}' đã tồn tại.");
            return View(vm);
        }

        if (!_xml.ExistsByKey("KhachHang", "MaKH", vm.MaKH.Trim()))
        {
            vm.Errors.Add("Khách hàng đã chọn không tồn tại trong KhachHang.xml.");
            return View(vm);
        }

        var validLines = (vm.Items ?? new List<HoaDonLineInput>())
            .Where(i => !string.IsNullOrWhiteSpace(i.MaXe))
            .ToList();

        if (validLines.Count == 0)
        {
            vm.Errors.Add("Vui lòng chọn ít nhất một dòng xe máy.");
            return View(vm);
        }

        var grouped = validLines
            .GroupBy(i => i.MaXe.Trim(), StringComparer.OrdinalIgnoreCase)
            .Select(g => new { MaXe = g.Key, SoLuong = g.Sum(x => x.SoLuong) })
            .ToList();

        var details = new List<CTHoaDon>();
        decimal tongTien = 0m;

        foreach (var line in grouped)
        {
            if (line.SoLuong <= 0)
            {
                vm.Errors.Add($"Số lượng xe {line.MaXe} phải lớn hơn 0.");
                continue;
            }

            var xe = _xml.GetXeMayByMa(line.MaXe);
            if (xe == null)
            {
                vm.Errors.Add($"Không tìm thấy xe máy {line.MaXe}.");
                continue;
            }

            if (line.SoLuong > xe.SoLuongTon)
            {
                vm.Errors.Add($"Xe {xe.MaXe} ({xe.TenXe}) chỉ còn tồn {xe.SoLuongTon} chiếc, không đủ bán {line.SoLuong}.");
                continue;
            }

            decimal thanhTien = xe.GiaBan * line.SoLuong;
            tongTien += thanhTien;
            details.Add(new CTHoaDon
            {
                MaHD = maHD,
                MaXe = xe.MaXe,
                SoLuong = line.SoLuong,
                DonGia = xe.GiaBan,
                ThanhTien = thanhTien
            });
        }

        if (vm.Errors.Count > 0)
        {
            return View(vm);
        }

        string maNV = User.FindFirst("MaNV")?.Value ?? string.Empty;
        if (string.IsNullOrWhiteSpace(maNV) || !_xml.ExistsByKey("NhanVien", "MaNV", maNV))
        {
            var firstNv = _xml.GetAllNhanVien().FirstOrDefault();
            maNV = firstNv?.MaNV ?? "NV001";
        }

        var hd = new HoaDon
        {
            MaHD = maHD,
            MaNV = maNV,
            MaKH = vm.MaKH.Trim(),
            NgayLap = vm.NgayLap.Trim(),
            TongTien = tongTien,
            GhiChu = (vm.GhiChu ?? string.Empty).Trim()
        };

        _xml.CreateHoaDonWithDetails(hd, details);
        TempData["SuccessMessage"] = $"Đã lập hóa đơn {maHD} ({FormatHelper.FormatVnd(tongTien)}) và trừ tồn kho.";
        return RedirectToAction(nameof(Details), new { id = maHD });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(string id)
    {
        if (_xml.DeleteHoaDonWithDetails(id, restoreStock: true))
        {
            TempData["SuccessMessage"] = $"Đã xóa hóa đơn {id} và hoàn lại tồn kho.";
        }
        else
        {
            TempData["ErrorMessage"] = $"Không tìm thấy hóa đơn {id}.";
        }

        return RedirectToAction(nameof(Index));
    }
}
