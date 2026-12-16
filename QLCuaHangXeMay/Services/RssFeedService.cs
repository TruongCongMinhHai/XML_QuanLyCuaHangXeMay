using System.Globalization;
using System.Text;
using System.Xml;
using QLCuaHangXeMay.Models;

namespace QLCuaHangXeMay.Services;

public class RssItemModel
{
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string PriceText { get; set; } = string.Empty;
    public string PubDate { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Link { get; set; } = string.Empty;
}

/// <summary>
/// Dịch vụ tạo và đọc bảng tin RSS 2.0 XML từ danh mục XeMay.xml.
/// Đáp ứng nội dung ứng dụng RSS trong đề bài môn Công nghệ XML.
/// </summary>
public class RssFeedService
{
    private readonly XmlDataService _xmlService = new();

    public string GenerateXeMayRssFeed()
    {
        var bikes = _xmlService.GetAllXeMay();
        var doc = new XmlDocument();
        doc.AppendChild(doc.CreateXmlDeclaration("1.0", "utf-8", null));

        var rss = doc.CreateElement("rss");
        rss.SetAttribute("version", "2.0");
        doc.AppendChild(rss);

        var channel = doc.CreateElement("channel");
        rss.AppendChild(channel);

        AppendNode(doc, channel, "title", "Cửa Hàng Xe Máy Đà Nẵng - Bảng Tin Xe Mới & Nổi Bật");
        AppendNode(doc, channel, "link", "https://xemaydanang.vn/rss");
        AppendNode(doc, channel, "description", "Cập nhật danh sách xe máy đang kinh doanh, giá bán và tồn kho theo thời gian thực từ XML.");
        AppendNode(doc, channel, "language", "vi-vn");
        AppendNode(doc, channel, "lastBuildDate", DateTime.Now.ToString("r", CultureInfo.InvariantCulture));

        foreach (XeMay xe in bikes)
        {
            var item = doc.CreateElement("item");
            AppendNode(doc, item, "title", $"[{xe.MaXe}] {xe.TenXe} ({xe.NamSX}) - {UiHelper.FormatVnd(xe.GiaBan)}");
            AppendNode(doc, item, "link", $"https://xemaydanang.vn/xe/{xe.MaXe}");
            AppendNode(doc, item, "guid", xe.MaXe);
            AppendNode(doc, item, "category", $"{xe.HangSX} / {xe.LoaiXe}");
            AppendNode(doc, item, "pubDate", DateTime.Now.ToString("r", CultureInfo.InvariantCulture));
            AppendNode(doc, item, "description",
                $"Màu: {xe.MauSac} | Động cơ: {(xe.DungTichCC == 0 ? "Xe điện" : xe.DungTichCC + "cc")} | Tồn kho: {xe.SoLuongTon} chiếc. {xe.MoTa}");
            channel.AppendChild(item);
        }

        var settings = new XmlWriterSettings
        {
            Indent = true,
            IndentChars = "  ",
            Encoding = new UTF8Encoding(false)
        };
        using var writer = XmlWriter.Create(XmlPaths.RssPath, settings);
        doc.Save(writer);
        return XmlPaths.RssPath;
    }

    public List<RssItemModel> ReadRssFeed(string? rssFilePath = null)
    {
        string path = string.IsNullOrWhiteSpace(rssFilePath) ? XmlPaths.RssPath : rssFilePath;
        if (!File.Exists(path))
            GenerateXeMayRssFeed();

        var doc = new XmlDocument();
        doc.Load(path);

        var items = new List<RssItemModel>();
        var nodes = doc.SelectNodes("/rss/channel/item");
        if (nodes == null) return items;

        foreach (XmlNode n in nodes)
        {
            items.Add(new RssItemModel
            {
                Title = n["title"]?.InnerText.Trim() ?? string.Empty,
                Category = n["category"]?.InnerText.Trim() ?? string.Empty,
                PubDate = n["pubDate"]?.InnerText.Trim() ?? string.Empty,
                Description = n["description"]?.InnerText.Trim() ?? string.Empty,
                Link = n["link"]?.InnerText.Trim() ?? string.Empty
            });
        }
        return items;
    }

    private static void AppendNode(XmlDocument doc, XmlElement parent, string name, string value)
    {
        var el = doc.CreateElement(name);
        el.InnerText = value;
        parent.AppendChild(el);
    }
}
