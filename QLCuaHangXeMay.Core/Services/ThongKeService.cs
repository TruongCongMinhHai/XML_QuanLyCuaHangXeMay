using System.Globalization;
using System.Xml;
using System.Xml.Xsl;

namespace QLCuaHangXeMay.Services;

public record DoanhThuThang(string Thang, int SoHoaDon, int SoXe, decimal DoanhThu);
public record DoanhThuXe(string MaXe, string TenXe, string HangSX, int SoLuongBan, decimal DoanhThu);
public record TonKhoXe(string MaXe, string TenXe, string HangSX, int SoLuongTon, decimal GiaBan, decimal GiaTriTon, string TinhTrang);

public class BaoCaoThongKe
{
    public DateTime? TuNgay { get; init; }
    public DateTime? DenNgay { get; init; }
    public List<DoanhThuThang> TheoThang { get; init; } = new();
    public List<DoanhThuXe> TheoXe { get; init; } = new();
    public List<TonKhoXe> TonKho { get; init; } = new();

    public int TongHoaDon => TheoThang.Sum(x => x.SoHoaDon);
    public int TongXeBan => TheoThang.Sum(x => x.SoXe);
    public decimal TongDoanhThu => TheoThang.Sum(x => x.DoanhThu);
    public int TongTon => TonKho.Sum(x => x.SoLuongTon);
    public decimal TongGiaTriTon => TonKho.Sum(x => x.GiaTriTon);

    public string KyBaoCao => TuNgay == null || DenNgay == null
        ? "Toàn bộ thời gian"
        : $"Từ {TuNgay:dd/MM/yyyy} đến {DenNgay:dd/MM/yyyy}";
}

public class ThongKeService
{
    public const int NguongSapHet = 5;

    private readonly XmlDataService _xml = new();

    public BaoCaoThongKe LapBaoCao(DateTime? tuNgay = null, DateTime? denNgay = null)
    {
        XmlDocument hoaDon = _xml.LoadDocument("HoaDon");
        XmlDocument chiTiet = _xml.LoadDocument("CTHoaDon");
        XmlDocument xeMay = _xml.LoadDocument("XeMay");

        string xpath = "/NewDataSet/HoaDon";
        if (tuNgay != null)
            xpath += $"[number(translate(NgayLap, '-', '')) >= {tuNgay.Value.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}]";
        if (denNgay != null)
            xpath += $"[number(translate(NgayLap, '-', '')) <= {denNgay.Value.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}]";

        var thang = new SortedDictionary<string, (int SoHoaDon, int SoXe, decimal DoanhThu)>(StringComparer.Ordinal);
        var daBan = new Dictionary<string, (int SoLuong, decimal DoanhThu)>();

        foreach (XmlNode hd in hoaDon.SelectNodes(xpath)!)
        {
            string ngay = Text(hd, "NgayLap");
            string key = ngay.Length >= 7 ? ngay[..7] : "Không rõ";
            int soXe = 0;

            string maHD = XmlDataService.EscapeXPathLiteral(Text(hd, "MaHD"));
            foreach (XmlNode ct in chiTiet.SelectNodes($"/NewDataSet/CTHoaDon[MaHD={maHD}]")!)
            {
                string maXe = Text(ct, "MaXe");
                int soLuong = (int)Number(ct, "SoLuong");
                soXe += soLuong;
                var cu = daBan.GetValueOrDefault(maXe);
                daBan[maXe] = (cu.SoLuong + soLuong, cu.DoanhThu + Number(ct, "ThanhTien"));
            }

            var t = thang.GetValueOrDefault(key);
            thang[key] = (t.SoHoaDon + 1, t.SoXe + soXe, t.DoanhThu + Number(hd, "TongTien"));
        }

        var theoXe = daBan.Select(kv =>
        {
            XmlNode? xe = xeMay.SelectSingleNode($"/NewDataSet/XeMay[MaXe={XmlDataService.EscapeXPathLiteral(kv.Key)}]");
            return new DoanhThuXe(kv.Key,
                xe == null ? "(xe đã xóa)" : Text(xe, "TenXe"),
                xe == null ? "" : Text(xe, "HangSX"),
                kv.Value.SoLuong, kv.Value.DoanhThu);
        }).OrderByDescending(x => x.DoanhThu).ThenBy(x => x.MaXe).ToList();

        var tonKho = xeMay.SelectNodes("/NewDataSet/XeMay")!.Cast<XmlNode>().Select(xe =>
        {
            int ton = (int)Number(xe, "SoLuongTon");
            decimal gia = Number(xe, "GiaBan");
            string tinhTrang = ton <= 0 ? "Hết hàng" : ton <= NguongSapHet ? "Sắp hết" : "Còn hàng";
            return new TonKhoXe(Text(xe, "MaXe"), Text(xe, "TenXe"), Text(xe, "HangSX"), ton, gia, ton * gia, tinhTrang);
        }).OrderBy(x => x.SoLuongTon).ThenBy(x => x.MaXe).ToList();

        return new BaoCaoThongKe
        {
            TuNgay = tuNgay,
            DenNgay = denNgay,
            TheoThang = thang.Select(kv => new DoanhThuThang(
                kv.Key.Length == 7 && kv.Key[4] == '-' ? $"{kv.Key[5..]}/{kv.Key[..4]}" : kv.Key,
                kv.Value.SoHoaDon, kv.Value.SoXe, kv.Value.DoanhThu)).ToList(),
            TheoXe = theoXe,
            TonKho = tonKho
        };
    }

    public string XuatHtml(BaoCaoThongKe baoCao)
    {
        var doc = new XmlDocument();
        XmlElement root = doc.CreateElement("BaoCaoThongKe");
        doc.AppendChild(root);
        root.SetAttribute("KyBaoCao", baoCao.KyBaoCao);
        root.SetAttribute("NgayXuat", DateTime.Now.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture));
        root.SetAttribute("TongHoaDon", Str(baoCao.TongHoaDon));
        root.SetAttribute("TongXeBan", Str(baoCao.TongXeBan));
        root.SetAttribute("TongDoanhThu", Str(baoCao.TongDoanhThu));
        root.SetAttribute("TongTon", Str(baoCao.TongTon));
        root.SetAttribute("TongGiaTriTon", Str(baoCao.TongGiaTriTon));

        foreach (var t in baoCao.TheoThang)
            AddRow(root, "Thang", ("Ten", t.Thang), ("SoHoaDon", Str(t.SoHoaDon)), ("SoXe", Str(t.SoXe)), ("DoanhThu", Str(t.DoanhThu)));
        foreach (var x in baoCao.TheoXe)
            AddRow(root, "BanChay", ("MaXe", x.MaXe), ("TenXe", x.TenXe), ("HangSX", x.HangSX),
                ("SoLuongBan", Str(x.SoLuongBan)), ("DoanhThu", Str(x.DoanhThu)));
        foreach (var x in baoCao.TonKho)
            AddRow(root, "TonKho", ("MaXe", x.MaXe), ("TenXe", x.TenXe), ("HangSX", x.HangSX),
                ("SoLuongTon", Str(x.SoLuongTon)), ("GiaBan", Str(x.GiaBan)), ("GiaTriTon", Str(x.GiaTriTon)), ("TinhTrang", x.TinhTrang));

        var xslt = new XslCompiledTransform();
        xslt.Load(XmlPaths.GetXsltPath("ThongKe"));

        string outPath = Path.Combine(XmlPaths.OutputDir, "ThongKe_Report.html");
        using var writer = XmlWriter.Create(outPath, xslt.OutputSettings);
        xslt.Transform(doc, null, writer);
        return outPath;
    }

    private static void AddRow(XmlElement root, string name, params (string Name, string Value)[] cells)
    {
        XmlElement row = root.OwnerDocument.CreateElement(name);
        foreach (var (cellName, value) in cells)
        {
            XmlElement cell = root.OwnerDocument.CreateElement(cellName);
            cell.InnerText = value;
            row.AppendChild(cell);
        }
        root.AppendChild(row);
    }

    private static string Str(decimal value) => value.ToString("0", CultureInfo.InvariantCulture);

    private static string Text(XmlNode node, string name) => node[name]?.InnerText.Trim() ?? string.Empty;

    private static decimal Number(XmlNode node, string name) =>
        decimal.TryParse(Text(node, name), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal v) ? v : 0m;
}
