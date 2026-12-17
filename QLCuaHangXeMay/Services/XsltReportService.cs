using System.Diagnostics;
using System.Xml;
using System.Xml.Xsl;

namespace QLCuaHangXeMay.Services;

/// <summary>
/// Dịch vụ biến đổi XML kết hợp XSLT sang HTML5 và hiển thị trên trình duyệt web.
/// </summary>
public class XsltReportService
{
    public string TransformToHtml(string tableName, string keyword = "")
    {
        string xmlPath = XmlPaths.GetXmlPath(tableName);
        string xsltPath = XmlPaths.GetXsltPath(tableName);

        if (!File.Exists(xmlPath))
            throw new FileNotFoundException($"Không tìm thấy file XML: {xmlPath}");
        if (!File.Exists(xsltPath))
            throw new FileNotFoundException($"Không tìm thấy file XSLT: {xsltPath}");

        string outPath = Path.Combine(XmlPaths.OutputDir, $"{tableName}_Report.html");

        var xslt = new XslCompiledTransform();
        // Bật document() để mẫu hóa đơn đọc thêm HoaDon, KhachHang, NhanVien, XeMay
        var resolver = new XmlUrlResolver();
        xslt.Load(xsltPath, new XsltSettings(enableDocumentFunction: true, enableScript: false), resolver);

        var args = new XsltArgumentList();
        args.AddParam("Keyword", "", keyword ?? string.Empty);

        using var reader = XmlReader.Create(xmlPath);
        using var writer = XmlWriter.Create(outPath, xslt.OutputSettings);
        xslt.Transform(reader, args, writer, resolver);

        return outPath;
    }

    public string TransformAndOpenBrowser(string tableName, string keyword = "")
    {
        string htmlPath = TransformToHtml(tableName, keyword);
        OpenInBrowser(htmlPath);
        return htmlPath;
    }

    public static void OpenInBrowser(string filePath)
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = filePath,
            UseShellExecute = true
        });
    }
}
