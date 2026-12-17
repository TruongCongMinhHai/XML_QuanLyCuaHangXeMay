using System.Data;
using System.Globalization;
using System.Text;
using System.Xml;
using QLCuaHangXeMay.Models;

namespace QLCuaHangXeMay.Services;

/// <summary>
/// Dịch vụ xử lý dữ liệu XML bằng DOM (XmlDocument) và truy vấn XPath.
/// Đáp ứng đầy đủ các thao tác CRUD, tìm kiếm XPath, sinh mã tự động và kiểm tra trùng khóa.
/// </summary>
public class XmlDataService
{
    public XmlDocument LoadDocument(string tableName)
    {
        string path = XmlPaths.GetXmlPath(tableName);
        var doc = new XmlDocument();
        if (!File.Exists(path))
        {
            var decl = doc.CreateXmlDeclaration("1.0", "utf-8", null);
            doc.AppendChild(decl);
            doc.AppendChild(doc.CreateElement("NewDataSet"));
            SaveDocument(doc, path);
            return doc;
        }

        doc.Load(path);
        return doc;
    }

    public void SaveDocument(XmlDocument doc, string path)
    {
        var settings = new XmlWriterSettings
        {
            Indent = true,
            IndentChars = "  ",
            Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false)
        };
        using var writer = XmlWriter.Create(path, settings);
        doc.Save(writer);
    }

    public DataTable LoadAsDataTable(string tableName)
    {
        string path = XmlPaths.GetXmlPath(tableName);
        var dt = new DataTable(tableName);
        if (!File.Exists(path))
            return dt;

        var ds = new DataSet();
        ds.ReadXml(path);
        if (ds.Tables.Contains(tableName))
            return ds.Tables[tableName]!;
        if (ds.Tables.Count > 0)
            return ds.Tables[0];
        return dt;
    }

    public bool ExistsByKey(string tableName, string keyField, string keyValue)
    {
        var doc = LoadDocument(tableName);
        string xpath = $"/NewDataSet/{tableName}[{keyField}={EscapeXPathLiteral(keyValue)}]";
        return doc.SelectSingleNode(xpath) != null;
    }

    public bool ExistsByCompositeKey(string tableName, string keyField1, string val1, string keyField2, string val2)
    {
        var doc = LoadDocument(tableName);
        string xpath = $"/NewDataSet/{tableName}[{keyField1}={EscapeXPathLiteral(val1)} and {keyField2}={EscapeXPathLiteral(val2)}]";
        return doc.SelectSingleNode(xpath) != null;
    }

    /// <summary>
    /// Sinh mã tự động theo quy tắc lấp khoảng trống nhỏ nhất >= 1 (gap-filling):
    /// Ví dụ đang có XE001..XE010 mà xóa XE008 -> lần thêm kế tiếp tự động sinh XE008;
    /// nếu không có khoảng trống -> tăng +1 (XE011).
    /// </summary>
    public string GenerateNextId(string tableName, string keyField, string prefix)
    {
        var doc = LoadDocument(tableName);
        var nodes = doc.SelectNodes($"/NewDataSet/{tableName}/{keyField}");
        var usedNumbers = new HashSet<int>();
        if (nodes != null)
        {
            foreach (XmlNode node in nodes)
            {
                string text = node.InnerText.Trim();
                if (text.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    string numPart = text[prefix.Length..];
                    if (int.TryParse(numPart, out int num) && num > 0)
                        usedNumbers.Add(num);
                }
            }
        }

        int next = 1;
        while (usedNumbers.Contains(next))
            next++;

        return $"{prefix}{next:D3}";
    }

    /// <summary>
    /// Sinh mã tăng dần liên tục (max + 1), KHÔNG tái sử dụng mã đã xóa.
    /// Dùng cho chứng từ như Hóa đơn để đảm bảo tính truy vết (số hóa đơn không bao giờ lặp lại).
    /// </summary>
    public string GenerateSequentialId(string tableName, string keyField, string prefix)
    {
        var doc = LoadDocument(tableName);
        var nodes = doc.SelectNodes($"/NewDataSet/{tableName}/{keyField}");
        int max = 0;
        if (nodes != null)
        {
            foreach (XmlNode node in nodes)
            {
                string text = node.InnerText.Trim();
                if (text.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) &&
                    int.TryParse(text[prefix.Length..], out int num) && num > max)
                    max = num;
            }
        }
        return $"{prefix}{max + 1:D3}";
    }

    public void InsertRecord(string tableName, Dictionary<string, string> fields, string? orderByKeyField = null)
    {
        var doc = LoadDocument(tableName);
        XmlElement root = doc.DocumentElement ?? (XmlElement)doc.AppendChild(doc.CreateElement("NewDataSet"))!;
        XmlElement row = doc.CreateElement(tableName);
        foreach (var kv in fields)
        {
            XmlElement cell = doc.CreateElement(kv.Key);
            cell.InnerText = kv.Value ?? string.Empty;
            row.AppendChild(cell);
        }

        XmlNode? insertBeforeNode = null;
        if (!string.IsNullOrEmpty(orderByKeyField) && fields.TryGetValue(orderByKeyField, out string? newKey))
        {
            foreach (XmlNode child in root.ChildNodes)
            {
                if (child.NodeType != XmlNodeType.Element || child.Name != tableName)
                    continue;
                string existingKey = child[orderByKeyField]?.InnerText.Trim() ?? string.Empty;
                if (string.Compare(newKey, existingKey, StringComparison.OrdinalIgnoreCase) < 0)
                {
                    insertBeforeNode = child;
                    break;
                }
            }
        }

        if (insertBeforeNode != null)
            root.InsertBefore(row, insertBeforeNode);
        else
            root.AppendChild(row);

        SaveDocument(doc, XmlPaths.GetXmlPath(tableName));
    }

    public bool UpdateRecord(string tableName, string keyField, string keyValue, Dictionary<string, string> fields)
    {
        var doc = LoadDocument(tableName);
        XmlNode? oldNode = doc.SelectSingleNode($"/NewDataSet/{tableName}[{keyField}={EscapeXPathLiteral(keyValue)}]");
        if (oldNode == null)
            return false;

        XmlElement newRow = doc.CreateElement(tableName);
        foreach (var kv in fields)
        {
            XmlElement cell = doc.CreateElement(kv.Key);
            cell.InnerText = kv.Value ?? string.Empty;
            newRow.AppendChild(cell);
        }

        doc.DocumentElement!.ReplaceChild(newRow, oldNode);
        SaveDocument(doc, XmlPaths.GetXmlPath(tableName));
        return true;
    }

    public bool DeleteRecord(string tableName, string keyField, string keyValue)
    {
        var doc = LoadDocument(tableName);
        XmlNode? target = doc.SelectSingleNode($"/NewDataSet/{tableName}[{keyField}={EscapeXPathLiteral(keyValue)}]");
        if (target == null)
            return false;

        doc.DocumentElement!.RemoveChild(target);
        SaveDocument(doc, XmlPaths.GetXmlPath(tableName));
        return true;
    }

    public int DeleteRecordsWhere(string tableName, string field, string value)
    {
        var doc = LoadDocument(tableName);
        var nodes = doc.SelectNodes($"/NewDataSet/{tableName}[{field}={EscapeXPathLiteral(value)}]");
        if (nodes == null || nodes.Count == 0)
            return 0;

        int removed = 0;
        foreach (XmlNode node in nodes)
        {
            doc.DocumentElement!.RemoveChild(node);
            removed++;
        }
        SaveDocument(doc, XmlPaths.GetXmlPath(tableName));
        return removed;
    }

    public DataTable SearchByXPath(string tableName, string xpathPredicate)
    {
        var doc = LoadDocument(tableName);
        string xpath = string.IsNullOrWhiteSpace(xpathPredicate)
            ? $"/NewDataSet/{tableName}"
            : $"/NewDataSet/{tableName}[{xpathPredicate}]";

        var nodes = doc.SelectNodes(xpath);
        var resultDoc = new XmlDocument();
        var root = resultDoc.CreateElement("NewDataSet");
        resultDoc.AppendChild(root);

        if (nodes != null)
        {
            foreach (XmlNode node in nodes)
            {
                root.AppendChild(resultDoc.ImportNode(node, true));
            }
        }

        var ds = new DataSet();
        using var reader = new XmlNodeReader(resultDoc);
        ds.ReadXml(reader);
        return ds.Tables.Count > 0 ? ds.Tables[0] : new DataTable(tableName);
    }

    // ==================== Strongly-Typed Queries ====================

    public TaiKhoan? Authenticate(string username, string password)
    {
        var doc = LoadDocument("TaiKhoan");
        string xpath = $"/NewDataSet/TaiKhoan[TenDangNhap={EscapeXPathLiteral(username)} and MatKhau={EscapeXPathLiteral(password)}]";
        XmlNode? node = doc.SelectSingleNode(xpath);
        return node == null ? null : MapTaiKhoan(node);
    }

    public List<NhanVien> GetAllNhanVien()
    {
        var doc = LoadDocument("NhanVien");
        var list = new List<NhanVien>();
        var nodes = doc.SelectNodes("/NewDataSet/NhanVien");
        if (nodes == null) return list;
        foreach (XmlNode n in nodes) list.Add(MapNhanVien(n));
        return list;
    }

    public NhanVien? GetNhanVienByMa(string maNV)
    {
        var doc = LoadDocument("NhanVien");
        XmlNode? n = doc.SelectSingleNode($"/NewDataSet/NhanVien[MaNV={EscapeXPathLiteral(maNV)}]");
        return n == null ? null : MapNhanVien(n);
    }

    public List<TaiKhoan> GetAllTaiKhoan()
    {
        var doc = LoadDocument("TaiKhoan");
        var list = new List<TaiKhoan>();
        var nodes = doc.SelectNodes("/NewDataSet/TaiKhoan");
        if (nodes == null) return list;
        foreach (XmlNode n in nodes) list.Add(MapTaiKhoan(n));
        return list;
    }

    public List<KhachHang> GetAllKhachHang()
    {
        var doc = LoadDocument("KhachHang");
        var list = new List<KhachHang>();
        var nodes = doc.SelectNodes("/NewDataSet/KhachHang");
        if (nodes == null) return list;
        foreach (XmlNode n in nodes) list.Add(MapKhachHang(n));
        return list;
    }

    public List<XeMay> GetAllXeMay()
    {
        var doc = LoadDocument("XeMay");
        var list = new List<XeMay>();
        var nodes = doc.SelectNodes("/NewDataSet/XeMay");
        if (nodes == null) return list;
        foreach (XmlNode n in nodes) list.Add(MapXeMay(n));
        return list;
    }

    public XeMay? GetXeMayByMa(string maXe)
    {
        var doc = LoadDocument("XeMay");
        XmlNode? n = doc.SelectSingleNode($"/NewDataSet/XeMay[MaXe={EscapeXPathLiteral(maXe)}]");
        return n == null ? null : MapXeMay(n);
    }

    public List<HoaDon> GetAllHoaDon()
    {
        var doc = LoadDocument("HoaDon");
        var list = new List<HoaDon>();
        var nodes = doc.SelectNodes("/NewDataSet/HoaDon");
        if (nodes == null) return list;
        foreach (XmlNode n in nodes) list.Add(MapHoaDon(n));
        return list;
    }

    public List<CTHoaDon> GetAllCTHoaDon(string? maHD = null)
    {
        var doc = LoadDocument("CTHoaDon");
        var list = new List<CTHoaDon>();
        string xpath = string.IsNullOrWhiteSpace(maHD)
            ? "/NewDataSet/CTHoaDon"
            : $"/NewDataSet/CTHoaDon[MaHD={EscapeXPathLiteral(maHD)}]";
        var nodes = doc.SelectNodes(xpath);
        if (nodes == null) return list;
        foreach (XmlNode n in nodes) list.Add(MapCTHoaDon(n));
        return list;
    }

    // ==================== Entity Save Helpers ====================

    public void SaveXeMay(XeMay xe, bool isUpdate)
    {
        var fields = new Dictionary<string, string>
        {
            ["MaXe"] = xe.MaXe.Trim(),
            ["TenXe"] = xe.TenXe.Trim(),
            ["HangSX"] = xe.HangSX.Trim(),
            ["LoaiXe"] = xe.LoaiXe.Trim(),
            ["MauSac"] = xe.MauSac.Trim(),
            ["DungTichCC"] = xe.DungTichCC.ToString(CultureInfo.InvariantCulture),
            ["NamSX"] = xe.NamSX.ToString(CultureInfo.InvariantCulture),
            ["SoLuongTon"] = xe.SoLuongTon.ToString(CultureInfo.InvariantCulture),
            ["GiaBan"] = xe.GiaBan.ToString("0", CultureInfo.InvariantCulture),
            ["MoTa"] = xe.MoTa.Trim()
        };

        if (isUpdate) UpdateRecord("XeMay", "MaXe", xe.MaXe.Trim(), fields);
        else InsertRecord("XeMay", fields, "MaXe");
    }

    public void SaveNhanVien(NhanVien nv, bool isUpdate)
    {
        var fields = new Dictionary<string, string>
        {
            ["MaNV"] = nv.MaNV.Trim(),
            ["HoTen"] = nv.HoTen.Trim(),
            ["ChucVu"] = nv.ChucVu.Trim(),
            ["DiaChi"] = nv.DiaChi.Trim(),
            ["SDT"] = nv.SDT.Trim(),
            ["Email"] = nv.Email.Trim()
        };

        if (isUpdate) UpdateRecord("NhanVien", "MaNV", nv.MaNV.Trim(), fields);
        else InsertRecord("NhanVien", fields, "MaNV");
    }

    public void SaveTaiKhoan(TaiKhoan tk, bool isUpdate)
    {
        var fields = new Dictionary<string, string>
        {
            ["TenDangNhap"] = tk.TenDangNhap.Trim(),
            ["MatKhau"] = tk.MatKhau.Trim(),
            ["Quyen"] = tk.Quyen.Trim(),
            ["MaNV"] = tk.MaNV.Trim(),
            ["TrangThai"] = tk.TrangThai.Trim()
        };

        if (isUpdate) UpdateRecord("TaiKhoan", "TenDangNhap", tk.TenDangNhap.Trim(), fields);
        else InsertRecord("TaiKhoan", fields);
    }

    public void SaveKhachHang(KhachHang kh, bool isUpdate)
    {
        var fields = new Dictionary<string, string>
        {
            ["MaKH"] = kh.MaKH.Trim(),
            ["HoTen"] = kh.HoTen.Trim(),
            ["CCCD"] = kh.CCCD.Trim(),
            ["DiaChi"] = kh.DiaChi.Trim(),
            ["SDT"] = kh.SDT.Trim()
        };

        if (isUpdate) UpdateRecord("KhachHang", "MaKH", kh.MaKH.Trim(), fields);
        else InsertRecord("KhachHang", fields, "MaKH");
    }

    public void CreateHoaDonWithDetails(HoaDon hd, List<CTHoaDon> details)
    {
        var hdFields = new Dictionary<string, string>
        {
            ["MaHD"] = hd.MaHD.Trim(),
            ["MaNV"] = hd.MaNV.Trim(),
            ["MaKH"] = hd.MaKH.Trim(),
            ["NgayLap"] = hd.NgayLap.Trim(),
            ["TongTien"] = hd.TongTien.ToString("0", CultureInfo.InvariantCulture),
            ["GhiChu"] = hd.GhiChu.Trim()
        };
        InsertRecord("HoaDon", hdFields, "MaHD");

        foreach (var ct in details)
        {
            var ctFields = new Dictionary<string, string>
            {
                ["MaHD"] = hd.MaHD.Trim(),
                ["MaXe"] = ct.MaXe.Trim(),
                ["SoLuong"] = ct.SoLuong.ToString(CultureInfo.InvariantCulture),
                ["DonGia"] = ct.DonGia.ToString("0", CultureInfo.InvariantCulture),
                ["ThanhTien"] = ct.ThanhTien.ToString("0", CultureInfo.InvariantCulture)
            };
            InsertRecord("CTHoaDon", ctFields);

            // Tự động trừ tồn kho trong XeMay.xml
            var xe = GetXeMayByMa(ct.MaXe);
            if (xe != null)
            {
                xe.SoLuongTon = Math.Max(0, xe.SoLuongTon - ct.SoLuong);
                SaveXeMay(xe, isUpdate: true);
            }
        }
    }

    public bool DeleteHoaDonWithDetails(string maHD, bool restoreStock = true)
    {
        if (restoreStock)
        {
            var details = GetAllCTHoaDon(maHD);
            foreach (var ct in details)
            {
                var xe = GetXeMayByMa(ct.MaXe);
                if (xe != null)
                {
                    xe.SoLuongTon += ct.SoLuong;
                    SaveXeMay(xe, isUpdate: true);
                }
            }
        }
        DeleteRecordsWhere("CTHoaDon", "MaHD", maHD);
        return DeleteRecord("HoaDon", "MaHD", maHD);
    }

    // ==================== Helpers ====================

    public static string EscapeXPathLiteral(string value)
    {
        if (!value.Contains('\''))
            return $"'{value}'";
        if (!value.Contains('"'))
            return $"\"{value}\"";
        var parts = value.Split('\'');
        return "concat('" + string.Join("', \"'\", '", parts) + "')";
    }

    private static string GetText(XmlNode node, string childName) =>
        node[childName]?.InnerText.Trim() ?? string.Empty;

    private static int GetInt(XmlNode node, string childName) =>
        int.TryParse(GetText(node, childName), NumberStyles.Any, CultureInfo.InvariantCulture, out int v) ? v : 0;

    private static decimal GetDecimal(XmlNode node, string childName) =>
        decimal.TryParse(GetText(node, childName), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal v) ? v : 0m;

    private static NhanVien MapNhanVien(XmlNode n) => new()
    {
        MaNV = GetText(n, "MaNV"),
        HoTen = GetText(n, "HoTen"),
        ChucVu = GetText(n, "ChucVu"),
        DiaChi = GetText(n, "DiaChi"),
        SDT = GetText(n, "SDT"),
        Email = GetText(n, "Email")
    };

    private static TaiKhoan MapTaiKhoan(XmlNode n) => new()
    {
        TenDangNhap = GetText(n, "TenDangNhap"),
        MatKhau = GetText(n, "MatKhau"),
        Quyen = GetText(n, "Quyen"),
        MaNV = GetText(n, "MaNV"),
        TrangThai = GetText(n, "TrangThai")
    };

    private static KhachHang MapKhachHang(XmlNode n) => new()
    {
        MaKH = GetText(n, "MaKH"),
        HoTen = GetText(n, "HoTen"),
        CCCD = GetText(n, "CCCD"),
        DiaChi = GetText(n, "DiaChi"),
        SDT = GetText(n, "SDT")
    };

    private static XeMay MapXeMay(XmlNode n) => new()
    {
        MaXe = GetText(n, "MaXe"),
        TenXe = GetText(n, "TenXe"),
        HangSX = GetText(n, "HangSX"),
        LoaiXe = GetText(n, "LoaiXe"),
        MauSac = GetText(n, "MauSac"),
        DungTichCC = GetInt(n, "DungTichCC"),
        NamSX = GetInt(n, "NamSX"),
        SoLuongTon = GetInt(n, "SoLuongTon"),
        GiaBan = GetDecimal(n, "GiaBan"),
        MoTa = GetText(n, "MoTa")
    };

    private static HoaDon MapHoaDon(XmlNode n) => new()
    {
        MaHD = GetText(n, "MaHD"),
        MaNV = GetText(n, "MaNV"),
        MaKH = GetText(n, "MaKH"),
        NgayLap = GetText(n, "NgayLap"),
        TongTien = GetDecimal(n, "TongTien"),
        GhiChu = GetText(n, "GhiChu")
    };

    private static CTHoaDon MapCTHoaDon(XmlNode n) => new()
    {
        MaHD = GetText(n, "MaHD"),
        MaXe = GetText(n, "MaXe"),
        SoLuong = GetInt(n, "SoLuong"),
        DonGia = GetDecimal(n, "DonGia"),
        ThanhTien = GetDecimal(n, "ThanhTien")
    };
}
