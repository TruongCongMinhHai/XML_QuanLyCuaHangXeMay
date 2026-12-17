using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QLCuaHangXeMay.Services;
using QLCuaHangXeMay.Web.ViewModels;

namespace QLCuaHangXeMay.Web.Controllers;

[Authorize]
public class TraCuuController : Controller
{
    private readonly XsltReportService _xslt;
    private readonly XmlValidatorService _validator;
    private readonly RssFeedService _rss;

    public TraCuuController(XsltReportService xslt, XmlValidatorService validator, RssFeedService rss)
    {
        _xslt = xslt;
        _validator = validator;
        _rss = rss;
    }

    [HttpGet]
    public IActionResult Index(string? table, string? keyword)
    {
        string selected = string.IsNullOrWhiteSpace(table) || !XmlPaths.AllTables.Contains(table, StringComparer.OrdinalIgnoreCase)
            ? "XeMay"
            : XmlPaths.AllTables.First(t => string.Equals(t, table, StringComparison.OrdinalIgnoreCase));

        var vm = new XsltViewModel
        {
            SelectedTable = selected,
            Keyword = keyword?.Trim() ?? string.Empty
        };

        return View(vm);
    }

    [HttpGet]
    public IActionResult XsltPreview(string table, string? keyword)
    {
        if (string.IsNullOrWhiteSpace(table) || !XmlPaths.AllTables.Contains(table, StringComparer.OrdinalIgnoreCase))
        {
            return BadRequest("Bảng dữ liệu không hợp lệ.");
        }

        string safeTable = XmlPaths.AllTables.First(t => string.Equals(t, table, StringComparison.OrdinalIgnoreCase));
        try
        {
            string outPath = _xslt.TransformToHtml(safeTable, keyword?.Trim() ?? string.Empty);
            string html = System.IO.File.ReadAllText(outPath);
            return Content(html, "text/html; charset=utf-8");
        }
        catch (Exception ex)
        {
            return Content($"<html><body style='font-family:Segoe UI,sans-serif;padding:24px;color:#b91c1c'><h3>Không thể biến đổi XSLT</h3><p>{System.Net.WebUtility.HtmlEncode(ex.Message)}</p></body></html>", "text/html; charset=utf-8");
        }
    }

    [HttpGet]
    public IActionResult Xsd(string? schema)
    {
        var vm = new XsdViewModel
        {
            SelectedSchema = !string.IsNullOrWhiteSpace(schema) && XmlPaths.AllTables.Contains(schema, StringComparer.OrdinalIgnoreCase)
                ? XmlPaths.AllTables.First(t => string.Equals(t, schema, StringComparison.OrdinalIgnoreCase))
                : "XeMay",
            TableResults = _validator.ValidateAllTables()
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ValidateUpload(string schemaTable, IFormFile? xmlFile)
    {
        string safeSchema = !string.IsNullOrWhiteSpace(schemaTable) && XmlPaths.AllTables.Contains(schemaTable, StringComparer.OrdinalIgnoreCase)
            ? XmlPaths.AllTables.First(t => string.Equals(t, schemaTable, StringComparison.OrdinalIgnoreCase))
            : "XeMay";

        var vm = new XsdViewModel
        {
            SelectedSchema = safeSchema,
            TableResults = _validator.ValidateAllTables()
        };

        if (xmlFile == null || xmlFile.Length == 0)
        {
            vm.UploadError = "Vui lòng chọn tệp XML cần kiểm tra.";
            return View("Xsd", vm);
        }

        string tempPath = Path.Combine(Path.GetTempPath(), $"xsdcheck_{Guid.NewGuid():N}_{Path.GetFileName(xmlFile.FileName)}");
        try
        {
            await using (var stream = new FileStream(tempPath, FileMode.Create))
            {
                await xmlFile.CopyToAsync(stream);
            }

            vm.UploadResult = _validator.ValidateFileAgainstSchema(safeSchema, tempPath, XmlPaths.GetXsdPath(safeSchema));
            vm.UploadResult.XmlFileName = Path.GetFileName(xmlFile.FileName);
        }
        catch (Exception ex)
        {
            vm.UploadError = $"Không thể kiểm tra tệp tải lên: {ex.Message}";
        }
        finally
        {
            if (System.IO.File.Exists(tempPath))
            {
                try { System.IO.File.Delete(tempPath); } catch { }
            }
        }

        return View("Xsd", vm);
    }

    [HttpGet]
    public IActionResult Rss(string? brand)
    {
        var feed = _rss.ReadRssDocument();
        var report = _rss.ValidateRss2Structure();
        var brands = feed.Items.Select(i => i.Brand).Where(b => !string.IsNullOrWhiteSpace(b)).Distinct().OrderBy(b => b).ToList();

        if (!string.IsNullOrWhiteSpace(brand))
        {
            feed.Items = feed.Items.Where(i => string.Equals(i.Brand, brand, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        var vm = new RssViewModel
        {
            Feed = feed,
            Validation = report,
            BrandFilter = brand,
            Brands = brands
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult GenerateRss()
    {
        try
        {
            _rss.GenerateXeMayRssFeed();
            TempData["SuccessMessage"] = "Đã xuất lại tệp XeMayRss.xml chuẩn RSS 2.0.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Không thể xuất RSS: {ex.Message}";
        }

        return RedirectToAction(nameof(Rss));
    }

    [HttpGet]
    public IActionResult RssRaw()
    {
        if (!System.IO.File.Exists(XmlPaths.RssPath))
        {
            _rss.GenerateXeMayRssFeed();
        }

        string xml = System.IO.File.ReadAllText(XmlPaths.RssPath);
        return Content(xml, "application/rss+xml; charset=utf-8");
    }
}
