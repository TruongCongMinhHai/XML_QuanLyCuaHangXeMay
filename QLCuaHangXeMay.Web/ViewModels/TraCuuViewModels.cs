using QLCuaHangXeMay.Models;
using QLCuaHangXeMay.Services;

namespace QLCuaHangXeMay.Web.ViewModels;

public class XsltViewModel
{
    public string SelectedTable { get; set; } = "XeMay";
    public string Keyword { get; set; } = string.Empty;
    public string[] Tables { get; set; } = XmlPaths.AllTables;
    public string? Error { get; set; }
}

public class XsdViewModel
{
    public string[] Tables { get; set; } = XmlPaths.AllTables;
    public List<ValidationResultItem> TableResults { get; set; } = new();
    public ValidationResultItem? UploadResult { get; set; }
    public string SelectedSchema { get; set; } = "XeMay";
    public string? UploadError { get; set; }
}

public class RssViewModel
{
    public RssFeedDocument Feed { get; set; } = new();
    public RssValidationReport Validation { get; set; } = new();
    public string? BrandFilter { get; set; }
    public List<string> Brands { get; set; } = new();
}
