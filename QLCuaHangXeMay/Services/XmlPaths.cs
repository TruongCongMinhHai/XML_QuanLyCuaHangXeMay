namespace QLCuaHangXeMay.Services;

public static class XmlPaths
{
    public static readonly string[] AllTables =
    {
        "NhanVien",
        "TaiKhoan",
        "KhachHang",
        "XeMay",
        "HoaDon",
        "CTHoaDon"
    };

    public static string BaseDataDir
    {
        get
        {
            string localData = Path.Combine(AppContext.BaseDirectory, "Data");
            if (Directory.Exists(localData))
                return localData;

            DirectoryInfo? dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                string candidate = Path.Combine(dir.FullName, "Data");
                if (Directory.Exists(candidate))
                    return candidate;
                dir = dir.Parent;
            }

            Directory.CreateDirectory(localData);
            return localData;
        }
    }

    /// <summary>
    /// Thứ tự đồng bộ xuôi theo phân cấp khóa ngoại 3 tầng (XML -> SQL Server):
    /// Tầng 1 (Cha độc lập): NhanVien, KhachHang, XeMay
    /// Tầng 2 (Trung gian): TaiKhoan (FK NhanVien), HoaDon (FK NhanVien, KhachHang)
    /// Tầng 3 (Chi tiết): CTHoaDon (FK HoaDon, XeMay)
    /// </summary>
    public static readonly string[] SyncInsertOrder =
    {
        "NhanVien",
        "KhachHang",
        "XeMay",
        "TaiKhoan",
        "HoaDon",
        "CTHoaDon"
    };

    /// <summary>
    /// Thứ tự xóa ngược theo phân cấp khóa ngoại 3 tầng (Con -> Trung gian -> Cha).
    /// </summary>
    public static readonly string[] SyncDeleteOrder =
    {
        "CTHoaDon",
        "HoaDon",
        "TaiKhoan",
        "XeMay",
        "KhachHang",
        "NhanVien"
    };

    public static string XmlDir => EnsureDirectory(Path.Combine(BaseDataDir, "Xml"));
    public static string XsdDir => EnsureDirectory(Path.Combine(BaseDataDir, "Xsd"));
    public static string XsltDir => EnsureDirectory(Path.Combine(BaseDataDir, "Xslt"));
    public static string ConfigDir => EnsureDirectory(Path.Combine(BaseDataDir, "Config"));
    public static string TestSampleDir => EnsureDirectory(Path.Combine(BaseDataDir, "TestSample"));
    public static string OutputDir => EnsureDirectory(Path.Combine(AppContext.BaseDirectory, "Output"));

    public static string GetXmlPath(string tableName) => Path.Combine(XmlDir, $"{tableName}.xml");
    public static string GetXsdPath(string tableName) => Path.Combine(XsdDir, $"{tableName}.xsd");
    public static string GetXsltPath(string tableName) => Path.Combine(XsltDir, $"{tableName}.xslt");
    public static string DbConfigPath => Path.Combine(ConfigDir, "DbConfig.xml");
    public static string RssPath => Path.Combine(XmlDir, "XeMayRss.xml");

    private static string EnsureDirectory(string path)
    {
        if (!Directory.Exists(path))
            Directory.CreateDirectory(path);
        return path;
    }
}
