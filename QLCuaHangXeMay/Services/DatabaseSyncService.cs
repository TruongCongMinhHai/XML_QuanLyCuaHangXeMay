using System.Data;
using System.Globalization;
using System.Text;
using System.Xml;
using Microsoft.Data.SqlClient;
using QLCuaHangXeMay.Models;

namespace QLCuaHangXeMay.Services;

/// <summary>
/// Dịch vụ đồng bộ dữ liệu hai chiều giữa Microsoft SQL Server và các tệp XML.
/// Lưu cấu hình kết nối tại Data/Config/DbConfig.xml.
/// </summary>
public class DatabaseSyncService
{
    private readonly XmlDataService _xmlService = new();

    public DbConfig LoadConfig()
    {
        var cfg = new DbConfig();
        if (!File.Exists(XmlPaths.DbConfigPath))
            return cfg;

        try
        {
            var doc = new XmlDocument();
            doc.Load(XmlPaths.DbConfigPath);
            XmlNode? root = doc.DocumentElement;
            if (root == null) return cfg;

            cfg.Server = root["Server"]?.InnerText.Trim() ?? ".";
            cfg.Database = root["Database"]?.InnerText.Trim() ?? "QLCuaHangXeMay";
            cfg.IntegratedSecurity = !bool.TryParse(root["IntegratedSecurity"]?.InnerText, out bool integrated) || integrated;
            cfg.UserId = root["UserId"]?.InnerText.Trim() ?? string.Empty;
            cfg.Password = root["Password"]?.InnerText.Trim() ?? string.Empty;
            cfg.TrustServerCertificate = !bool.TryParse(root["TrustServerCertificate"]?.InnerText, out bool trust) || trust;
        }
        catch
        {
            // Giữ cấu hình mặc định nếu file bị lỗi
        }
        return cfg;
    }

    public void SaveConfig(DbConfig cfg)
    {
        var doc = new XmlDocument();
        doc.AppendChild(doc.CreateXmlDeclaration("1.0", "utf-8", null));
        XmlElement root = doc.CreateElement("DatabaseConfig");
        doc.AppendChild(root);

        void Append(string name, string value)
        {
            var el = doc.CreateElement(name);
            el.InnerText = value;
            root.AppendChild(el);
        }

        Append("Server", cfg.Server.Trim());
        Append("Database", cfg.Database.Trim());
        Append("IntegratedSecurity", cfg.IntegratedSecurity.ToString().ToLowerInvariant());
        Append("UserId", cfg.UserId.Trim());
        Append("Password", cfg.Password);
        Append("TrustServerCertificate", cfg.TrustServerCertificate.ToString().ToLowerInvariant());

        _xmlService.SaveDocument(doc, XmlPaths.DbConfigPath);
    }

    public (bool Success, string Message) TestConnection(DbConfig cfg)
    {
        try
        {
            using var conn = new SqlConnection(cfg.BuildConnectionString());
            conn.Open();
            return (true, $"Kết nối thành công tới SQL Server ({cfg.Server} / {cfg.Database}).");
        }
        catch (Exception ex)
        {
            return (false, $"Kết nối thất bại: {ex.Message}");
        }
    }

    /// <summary>
    /// Xuất dữ liệu từ bảng SQL Server ra file XML chuẩn tương thích XSD (Database -> XML).
    /// </summary>
    public int ExportTableFromSqlToXml(DbConfig cfg, string tableName)
    {
        ValidateTableName(tableName);
        using var conn = new SqlConnection(cfg.BuildConnectionString());
        conn.Open();

        using var cmd = new SqlCommand($"SELECT * FROM dbo.{tableName}", conn);
        using var adapter = new SqlDataAdapter(cmd);
        var dt = new DataTable(tableName);
        adapter.Fill(dt);

        var doc = new XmlDocument();
        doc.AppendChild(doc.CreateXmlDeclaration("1.0", "utf-8", null));
        var root = doc.CreateElement("NewDataSet");
        doc.AppendChild(root);

        foreach (DataRow row in dt.Rows)
        {
            var item = doc.CreateElement(tableName);
            foreach (DataColumn col in dt.Columns)
            {
                var cell = doc.CreateElement(col.ColumnName);
                object val = row[col];
                if (val == DBNull.Value)
                {
                    cell.InnerText = string.Empty;
                }
                else if (val is DateTime dtVal)
                {
                    cell.InnerText = dtVal.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                }
                else if (val is decimal decVal)
                {
                    cell.InnerText = decVal.ToString("0", CultureInfo.InvariantCulture);
                }
                else
                {
                    cell.InnerText = Convert.ToString(val, CultureInfo.InvariantCulture)?.Trim() ?? string.Empty;
                }
                item.AppendChild(cell);
            }
            root.AppendChild(item);
        }

        _xmlService.SaveDocument(doc, XmlPaths.GetXmlPath(tableName));
        return dt.Rows.Count;
    }

    public Dictionary<string, int> ExportAllFromSqlToXml(DbConfig cfg)
    {
        var counts = new Dictionary<string, int>();
        foreach (string table in XmlPaths.AllTables)
        {
            counts[table] = ExportTableFromSqlToXml(cfg, table);
        }
        return counts;
    }

    /// <summary>
    /// Đồng bộ toàn bộ 6 file XML ngược về SQL Server theo đúng thứ tự khóa ngoại trong 1 Transaction an toàn.
    /// </summary>
    public Dictionary<string, int> SyncAllXmlToSql(DbConfig cfg)
    {
        var counts = new Dictionary<string, int>();
        using var conn = new SqlConnection(cfg.BuildConnectionString());
        conn.Open();
        using SqlTransaction tx = conn.BeginTransaction();

        try
        {
            // Xóa dữ liệu cũ theo thứ tự ngược khóa ngoại
            string[] deleteOrder = { "CTHoaDon", "HoaDon", "TaiKhoan", "XeMay", "KhachHang", "NhanVien" };
            foreach (string tbl in deleteOrder)
            {
                using var delCmd = new SqlCommand($"DELETE FROM dbo.{tbl}", conn, tx);
                delCmd.ExecuteNonQuery();
            }

            // Nạp lại theo thứ tự xuôi khóa ngoại
            counts["NhanVien"] = InsertNhanVien(conn, tx);
            counts["TaiKhoan"] = InsertTaiKhoan(conn, tx);
            counts["KhachHang"] = InsertKhachHang(conn, tx);
            counts["XeMay"] = InsertXeMay(conn, tx);
            counts["HoaDon"] = InsertHoaDon(conn, tx);
            counts["CTHoaDon"] = InsertCTHoaDon(conn, tx);

            tx.Commit();
            return counts;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    private int InsertNhanVien(SqlConnection conn, SqlTransaction tx)
    {
        var items = _xmlService.GetAllNhanVien();
        foreach (var nv in items)
        {
            using var cmd = new SqlCommand(
                "INSERT INTO dbo.NhanVien (MaNV, HoTen, ChucVu, DiaChi, SDT, Email) VALUES (@MaNV, @HoTen, @ChucVu, @DiaChi, @SDT, @Email)",
                conn, tx);
            cmd.Parameters.AddWithValue("@MaNV", nv.MaNV);
            cmd.Parameters.AddWithValue("@HoTen", nv.HoTen);
            cmd.Parameters.AddWithValue("@ChucVu", nv.ChucVu);
            cmd.Parameters.AddWithValue("@DiaChi", nv.DiaChi);
            cmd.Parameters.AddWithValue("@SDT", nv.SDT);
            cmd.Parameters.AddWithValue("@Email", nv.Email);
            cmd.ExecuteNonQuery();
        }
        return items.Count;
    }

    private int InsertTaiKhoan(SqlConnection conn, SqlTransaction tx)
    {
        var items = _xmlService.GetAllTaiKhoan();
        foreach (var tk in items)
        {
            using var cmd = new SqlCommand(
                "INSERT INTO dbo.TaiKhoan (TenDangNhap, MatKhau, Quyen, MaNV, TrangThai) VALUES (@TenDangNhap, @MatKhau, @Quyen, @MaNV, @TrangThai)",
                conn, tx);
            cmd.Parameters.AddWithValue("@TenDangNhap", tk.TenDangNhap);
            cmd.Parameters.AddWithValue("@MatKhau", tk.MatKhau);
            cmd.Parameters.AddWithValue("@Quyen", tk.Quyen);
            cmd.Parameters.AddWithValue("@MaNV", tk.MaNV);
            cmd.Parameters.AddWithValue("@TrangThai", tk.TrangThai);
            cmd.ExecuteNonQuery();
        }
        return items.Count;
    }

    private int InsertKhachHang(SqlConnection conn, SqlTransaction tx)
    {
        var items = _xmlService.GetAllKhachHang();
        foreach (var kh in items)
        {
            using var cmd = new SqlCommand(
                "INSERT INTO dbo.KhachHang (MaKH, HoTen, CCCD, DiaChi, SDT) VALUES (@MaKH, @HoTen, @CCCD, @DiaChi, @SDT)",
                conn, tx);
            cmd.Parameters.AddWithValue("@MaKH", kh.MaKH);
            cmd.Parameters.AddWithValue("@HoTen", kh.HoTen);
            cmd.Parameters.AddWithValue("@CCCD", kh.CCCD);
            cmd.Parameters.AddWithValue("@DiaChi", kh.DiaChi);
            cmd.Parameters.AddWithValue("@SDT", kh.SDT);
            cmd.ExecuteNonQuery();
        }
        return items.Count;
    }

    private int InsertXeMay(SqlConnection conn, SqlTransaction tx)
    {
        var items = _xmlService.GetAllXeMay();
        foreach (var xe in items)
        {
            using var cmd = new SqlCommand(
                "INSERT INTO dbo.XeMay (MaXe, TenXe, HangSX, LoaiXe, MauSac, DungTichCC, NamSX, SoLuongTon, GiaBan, MoTa) VALUES (@MaXe, @TenXe, @HangSX, @LoaiXe, @MauSac, @DungTichCC, @NamSX, @SoLuongTon, @GiaBan, @MoTa)",
                conn, tx);
            cmd.Parameters.AddWithValue("@MaXe", xe.MaXe);
            cmd.Parameters.AddWithValue("@TenXe", xe.TenXe);
            cmd.Parameters.AddWithValue("@HangSX", xe.HangSX);
            cmd.Parameters.AddWithValue("@LoaiXe", xe.LoaiXe);
            cmd.Parameters.AddWithValue("@MauSac", xe.MauSac);
            cmd.Parameters.AddWithValue("@DungTichCC", xe.DungTichCC);
            cmd.Parameters.AddWithValue("@NamSX", xe.NamSX);
            cmd.Parameters.AddWithValue("@SoLuongTon", xe.SoLuongTon);
            cmd.Parameters.AddWithValue("@GiaBan", xe.GiaBan);
            cmd.Parameters.AddWithValue("@MoTa", xe.MoTa);
            cmd.ExecuteNonQuery();
        }
        return items.Count;
    }

    private int InsertHoaDon(SqlConnection conn, SqlTransaction tx)
    {
        var items = _xmlService.GetAllHoaDon();
        foreach (var hd in items)
        {
            using var cmd = new SqlCommand(
                "INSERT INTO dbo.HoaDon (MaHD, MaNV, MaKH, NgayLap, TongTien, GhiChu) VALUES (@MaHD, @MaNV, @MaKH, @NgayLap, @TongTien, @GhiChu)",
                conn, tx);
            cmd.Parameters.AddWithValue("@MaHD", hd.MaHD);
            cmd.Parameters.AddWithValue("@MaNV", hd.MaNV);
            cmd.Parameters.AddWithValue("@MaKH", hd.MaKH);
            cmd.Parameters.AddWithValue("@NgayLap", DateTime.ParseExact(hd.NgayLap, "yyyy-MM-dd", CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("@TongTien", hd.TongTien);
            cmd.Parameters.AddWithValue("@GhiChu", hd.GhiChu);
            cmd.ExecuteNonQuery();
        }
        return items.Count;
    }

    private int InsertCTHoaDon(SqlConnection conn, SqlTransaction tx)
    {
        var items = _xmlService.GetAllCTHoaDon();
        foreach (var ct in items)
        {
            using var cmd = new SqlCommand(
                "INSERT INTO dbo.CTHoaDon (MaHD, MaXe, SoLuong, DonGia, ThanhTien) VALUES (@MaHD, @MaXe, @SoLuong, @DonGia, @ThanhTien)",
                conn, tx);
            cmd.Parameters.AddWithValue("@MaHD", ct.MaHD);
            cmd.Parameters.AddWithValue("@MaXe", ct.MaXe);
            cmd.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
            cmd.Parameters.AddWithValue("@DonGia", ct.DonGia);
            cmd.Parameters.AddWithValue("@ThanhTien", ct.ThanhTien);
            cmd.ExecuteNonQuery();
        }
        return items.Count;
    }

    private static void ValidateTableName(string tableName)
    {
        if (!XmlPaths.AllTables.Contains(tableName))
            throw new ArgumentException($"Tên bảng không hợp lệ: {tableName}");
    }
}
