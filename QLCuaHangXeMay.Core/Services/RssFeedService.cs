using System.Globalization;
using System.Text;
using System.Xml;
using QLCuaHangXeMay.Models;

namespace QLCuaHangXeMay.Services;

public class RssItemModel
{
    public string Guid { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string PubDate { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Link { get; set; } = string.Empty;
}

public class RssFeedDocument
{
    public string FilePath { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string ChannelTitle { get; set; } = string.Empty;
    public string ChannelLink { get; set; } = string.Empty;
    public string ChannelDescription { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public string LastBuildDate { get; set; } = string.Empty;
    public List<RssItemModel> Items { get; set; } = new();
}

public class RssValidationReport
{
    public bool IsValid { get; set; }
    public int ItemCount { get; set; }
    public List<string> Issues { get; set; } = new();
    public string Summary => IsValid
        ? $"Đạt chuẩn RSS 2.0 ({ItemCount} bản tin hợp lệ, 0 lỗi)"
        : $"Chưa đạt chuẩn RSS 2.0 ({Issues.Count} vấn đề)";
}

/// <summary>
/// Dịch vụ tạo, kiểm chuẩn và đọc bảng tin RSS 2.0 XML (chuẩn RFC 822) từ danh mục XeMay.xml.
/// Đáp ứng trọn vẹn TC-17, TC-18 và ứng dụng RSS trong môn Công nghệ XML.
/// </summary>
public class RssFeedService
{
    private readonly XmlDataService _xmlService = new();

    public string GenerateXeMayRssFeed(string? outputPath = null)
    {
        string targetPath = string.IsNullOrWhiteSpace(outputPath) ? XmlPaths.RssPath : outputPath;
        var bikes = _xmlService.GetAllXeMay()
            .OrderBy(b => b.MaXe, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var doc = new XmlDocument();
        doc.AppendChild(doc.CreateXmlDeclaration("1.0", "utf-8", null));

        var rss = doc.CreateElement("rss");
        rss.SetAttribute("version", "2.0");
        doc.AppendChild(rss);

        var channel = doc.CreateElement("channel");
        rss.AppendChild(channel);

        string rfc822Now = DateTime.UtcNow.ToString("r", CultureInfo.InvariantCulture);

        AppendNode(doc, channel, "title", "Cửa Hàng Xe Máy Đà Nẵng - Bảng Tin Xe Mới & Nổi Bật");
        AppendNode(doc, channel, "link", "https://xemaydanang.vn/rss/xemay.xml");
        AppendNode(doc, channel, "description", "Bảng tin cập nhật tự động danh mục xe máy đang kinh doanh, giá bán niêm yết và tồn kho từ XeMay.xml.");
        AppendNode(doc, channel, "language", "vi-vn");
        AppendNode(doc, channel, "copyright", $"Copyright {DateTime.Now.Year} Cửa Hàng Xe Máy Đà Nẵng");
        AppendNode(doc, channel, "lastBuildDate", rfc822Now);
        AppendNode(doc, channel, "generator", "QLCuaHangXeMay XML Engine (.NET 10)");
        AppendNode(doc, channel, "ttl", "60");

        for (int i = 0; i < bikes.Count; i++)
        {
            XeMay xe = bikes[i];
            var item = doc.CreateElement("item");

            AppendNode(doc, item, "title", $"[{xe.MaXe}] {xe.TenXe} ({xe.NamSX}) - {FormatHelper.FormatVnd(xe.GiaBan)}");
            AppendNode(doc, item, "link", $"https://xemaydanang.vn/xe/{xe.MaXe.ToLowerInvariant()}");

            var guidEl = doc.CreateElement("guid");
            guidEl.SetAttribute("isPermaLink", "false");
            guidEl.InnerText = $"xemay-{xe.MaXe.ToUpperInvariant()}";
            item.AppendChild(guidEl);

            AppendNode(doc, item, "category", $"{xe.HangSX} / {xe.LoaiXe}");

            // Ngày đăng chuẩn RFC 822 (mỗi xe cách nhau vài phút cho tự nhiên, vẫn đúng chuẩn GMT)
            string itemPubDate = DateTime.UtcNow.AddMinutes(-i * 5).ToString("r", CultureInfo.InvariantCulture);
            AppendNode(doc, item, "pubDate", itemPubDate);

            string engineText = xe.DungTichCC == 0 ? "Động cơ điện" : $"{xe.DungTichCC} cc";
            string stockText = xe.SoLuongTon > 0 ? $"Còn {xe.SoLuongTon} chiếc" : "Tạm hết hàng";
            string desc = $"Hãng sản xuất: {xe.HangSX} | Phân loại: {xe.LoaiXe} | Màu sắc: {xe.MauSac} | " +
                          $"Động cơ: {engineText} | Năm SX: {xe.NamSX} | Giá bán: {FormatHelper.FormatVnd(xe.GiaBan)} | " +
                          $"Tồn kho: {stockText}. {xe.MoTa}";
            AppendNode(doc, item, "description", desc.Trim());

            channel.AppendChild(item);
        }

        var settings = new XmlWriterSettings
        {
            Indent = true,
            IndentChars = "  ",
            Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false)
        };
        using var writer = XmlWriter.Create(targetPath, settings);
        doc.Save(writer);
        return targetPath;
    }

    public RssFeedDocument ReadRssDocument(string? rssFilePath = null)
    {
        string path = string.IsNullOrWhiteSpace(rssFilePath) ? XmlPaths.RssPath : rssFilePath;
        if (!File.Exists(path) && string.IsNullOrWhiteSpace(rssFilePath))
            GenerateXeMayRssFeed();

        var doc = new XmlDocument();
        doc.Load(path);

        var feed = new RssFeedDocument
        {
            FilePath = path,
            Version = doc.DocumentElement?.GetAttribute("version") ?? string.Empty
        };

        XmlNode? channel = doc.SelectSingleNode("/rss/channel");
        if (channel != null)
        {
            feed.ChannelTitle = channel["title"]?.InnerText.Trim() ?? string.Empty;
            feed.ChannelLink = channel["link"]?.InnerText.Trim() ?? string.Empty;
            feed.ChannelDescription = channel["description"]?.InnerText.Trim() ?? string.Empty;
            feed.Language = channel["language"]?.InnerText.Trim() ?? string.Empty;
            feed.LastBuildDate = channel["lastBuildDate"]?.InnerText.Trim() ?? string.Empty;
        }

        var nodes = doc.SelectNodes("/rss/channel/item");
        if (nodes != null)
        {
            foreach (XmlNode n in nodes)
            {
                string cat = n["category"]?.InnerText.Trim() ?? string.Empty;
                string brand = cat.Contains('/') ? cat.Split('/')[0].Trim() : cat;
                feed.Items.Add(new RssItemModel
                {
                    Guid = n["guid"]?.InnerText.Trim() ?? string.Empty,
                    Title = n["title"]?.InnerText.Trim() ?? string.Empty,
                    Category = cat,
                    Brand = brand,
                    PubDate = n["pubDate"]?.InnerText.Trim() ?? string.Empty,
                    Description = n["description"]?.InnerText.Trim() ?? string.Empty,
                    Link = n["link"]?.InnerText.Trim() ?? string.Empty
                });
            }
        }

        return feed;
    }

    public List<RssItemModel> ReadRssFeed(string? rssFilePath = null) =>
        ReadRssDocument(rssFilePath).Items;

    /// <summary>
    /// Kiểm tra cấu trúc chuẩn RSS 2.0: root rss@version="2.0", channel bắt buộc (title/link/description),
    /// item bắt buộc (title/link/description/guid/pubDate chuẩn RFC 822).
    /// </summary>
    public RssValidationReport ValidateRss2Structure(string? rssFilePath = null)
    {
        string path = string.IsNullOrWhiteSpace(rssFilePath) ? XmlPaths.RssPath : rssFilePath;
        var report = new RssValidationReport { IsValid = true };

        if (!File.Exists(path))
        {
            report.IsValid = false;
            report.Issues.Add($"Không tìm thấy tệp RSS XML tại: {path}");
            return report;
        }

        try
        {
            var doc = new XmlDocument();
            doc.Load(path);

            XmlElement? root = doc.DocumentElement;
            if (root == null || root.Name != "rss")
                report.Issues.Add("Thẻ gốc phải là <rss>.");
            else if (root.GetAttribute("version") != "2.0")
                report.Issues.Add($"Thuộc tính version phải bằng '2.0' (hiện tại: '{root.GetAttribute("version")}').");

            XmlNode? channel = doc.SelectSingleNode("/rss/channel");
            if (channel == null)
            {
                report.Issues.Add("Thiếu thẻ bắt buộc <channel> bên trong <rss>.");
            }
            else
            {
                RequireChild(channel, "title", "channel", report.Issues);
                RequireChild(channel, "link", "channel", report.Issues);
                RequireChild(channel, "description", "channel", report.Issues);

                string buildDate = channel["lastBuildDate"]?.InnerText.Trim() ?? string.Empty;
                if (!string.IsNullOrEmpty(buildDate) && !IsValidRfc822Date(buildDate))
                    report.Issues.Add($"Thẻ <lastBuildDate> không đúng chuẩn RFC 822: '{buildDate}'.");

                var items = channel.SelectNodes("item");
                report.ItemCount = items?.Count ?? 0;
                if (report.ItemCount == 0)
                {
                    report.Issues.Add("Kênh RSS chưa có thẻ <item> nào.");
                }
                else if (items != null)
                {
                    int idx = 1;
                    foreach (XmlNode item in items)
                    {
                        string ctx = $"item #{idx}";
                        RequireChild(item, "title", ctx, report.Issues);
                        RequireChild(item, "link", ctx, report.Issues);
                        RequireChild(item, "description", ctx, report.Issues);
                        RequireChild(item, "guid", ctx, report.Issues);

                        string pubDate = item["pubDate"]?.InnerText.Trim() ?? string.Empty;
                        if (string.IsNullOrEmpty(pubDate))
                            report.Issues.Add($"{ctx}: thiếu thẻ <pubDate>.");
                        else if (!IsValidRfc822Date(pubDate))
                            report.Issues.Add($"{ctx}: <pubDate> không đúng chuẩn RFC 822 ('{pubDate}').");

                        idx++;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            report.Issues.Add($"Lỗi cú pháp XML: {ex.Message}");
        }

        report.IsValid = report.Issues.Count == 0;
        return report;
    }

    public static bool IsValidRfc822Date(string value)
    {
        string[] formats =
        {
            "r",
            "ddd, dd MMM yyyy HH:mm:ss 'GMT'",
            "ddd, dd MMM yyyy HH:mm:ss zzz",
            "ddd, d MMM yyyy HH:mm:ss 'GMT'",
            "ddd, d MMM yyyy HH:mm:ss zzz"
        };
        return DateTimeOffset.TryParseExact(
            value.Trim(),
            formats,
            CultureInfo.InvariantCulture,
            DateTimeStyles.AllowWhiteSpaces,
            out _);
    }

    private static void RequireChild(XmlNode parent, string childName, string context, List<string> issues)
    {
        if (string.IsNullOrWhiteSpace(parent[childName]?.InnerText))
            issues.Add($"{context}: thiếu hoặc rỗng thẻ bắt buộc <{childName}>.");
    }

    private static void AppendNode(XmlDocument doc, XmlElement parent, string name, string value)
    {
        var el = doc.CreateElement(name);
        el.InnerText = value;
        parent.AppendChild(el);
    }
}
