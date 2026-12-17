using System.Data;
using System.Globalization;
using System.Xml;
using Microsoft.Data.SqlClient;
using QLCuaHangXeMay.Models;

namespace QLCuaHangXeMay.Services;

public class SyncOperationResult
{
    public Dictionary<string, int> TableCounts { get; set; } = new();
    public List<ValidationResultItem> ValidationResults { get; set; } = new();
    public bool AllXsdValid => ValidationResults.All(v => v.IsValid);
}

/// <summary>
/// Dịch vụ đồng bộ dữ liệu hai chiều giữa Microsoft SQL Server và 6 tệp XML.
/// - Chiều XML -> SQL Server: Bắt buộc kiểm tra XSD 6 bảng trước, sau đó đồng bộ theo thứ tự khóa ngoại 3 tầng
///   trong 1 SqlTransaction có cơ chế Rollback tự động nếu gặp lỗi.
/// - Chiều SQL Server -> XML: Xuất UTF-8 chuẩn và tự động kiểm chứng lại bằng XSD sau khi xuất.
/// </summary>
public class DatabaseSyncService
{
    private readonly XmlDataService _xmlService = new();
    private readonly XmlValidatorService _validator = new();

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
            // Giữ cấu hình mặc định nếu file cấu hình bị lỗi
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

            // Kiểm tra sự tồn tại của đủ 6 bảng nghiệp vụ
            var missing = new List<string>();
            foreach (string table in XmlPaths.SyncInsertOrder)
            {
                using var cmd = new SqlCommand(
                    "SELECT CASE WHEN OBJECT_ID(@TableName, N'U') IS NOT NULL THEN 1 ELSE 0 END", conn);
                cmd.Parameters.AddWithValue("@TableName", $"dbo.{table}");
                int exists = Convert.ToInt32(cmd.ExecuteScalar());
                if (exists == 0) missing.Add(table);
            }

            if (missing.Count > 0)
            {
                return (false,
                    $"Kết nối SQL Server thành công nhưng thiếu {missing.Count} bảng: {string.Join(", ", missing)}.\n" +
                    "Vui lòng chạy script Database/QLCuaHangXeMay.sql trong SSMS trước khi đồng bộ.");
            }

            return (true, $"Kết nối thành công tới SQL Server ({cfg.Server} / {cfg.Database}) — đã sẵn sàng đủ 6 bảng.");
        }
        catch (Exception ex)
        {
            return (false, $"Kết nối thất bại: {ex.Message}");
        }
    }

    /// <summary>
    /// Cập nhật riêng mật khẩu của 1 tài khoản trên SQL Server (không đồng bộ lại cả 6 bảng).
    /// </summary>
    public (bool Success, string Message) UpdatePassword(DbConfig cfg, string username, string newPassword)
    {
        try
        {
            // Giới hạn 3 giây để giao diện không treo lâu khi máy không chạy SQL Server
            var builder = new SqlConnectionStringBuilder(cfg.BuildConnectionString()) { ConnectTimeout = 3 };
            using var conn = new SqlConnection(builder.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(
                "UPDATE dbo.TaiKhoan SET MatKhau = @MatKhau WHERE TenDangNhap = @TenDangNhap", conn);
            cmd.Parameters.AddWithValue("@MatKhau", newPassword);
            cmd.Parameters.AddWithValue("@TenDangNhap", username);
            return cmd.ExecuteNonQuery() > 0
                ? (true, string.Empty)
                : (false, "tài khoản này chưa có trên SQL Server, hãy đồng bộ XML → SQL.");
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }

    /// <summary>
    /// Xuất dữ liệu từ 1 bảng SQL Server ra file XML UTF-8 chuẩn tương thích XSD (Database -> XML).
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

    /// <summary>
    /// Xuất toàn bộ 6 bảng SQL Server -> XML và tự động kiểm tra hợp lệ XSD sau khi xuất.
    /// </summary>
    public SyncOperationResult ExportAllFromSqlToXmlWithVerify(DbConfig cfg)
    {
        var result = new SyncOperationResult();
        foreach (string table in XmlPaths.SyncInsertOrder)
        {
            result.TableCounts[table] = ExportTableFromSqlToXml(cfg, table);
        }
        result.ValidationResults = _validator.ValidateAllTables();
        return result;
    }

    public Dictionary<string, int> ExportAllFromSqlToXml(DbConfig cfg) =>
        ExportAllFromSqlToXmlWithVerify(cfg).TableCounts;

    /// <summary>
    /// Đồng bộ toàn bộ 6 file XML -> SQL Server an toàn:
    /// 1) Bắt buộc validate XSD 6 bảng trước (chặn dữ liệu bẩn).
    /// 2) Xóa ngược khóa ngoại 3 tầng -> Nạp xuôi khóa ngoại 3 tầng trong 1 SqlTransaction.
    /// 3) Tự động Rollback toàn bộ nếu gặp bất kỳ lỗi khóa ngoại/SQL nào.
    /// </summary>
    public SyncOperationResult SyncAllXmlToSqlStrict(DbConfig cfg)
    {
        // Bước 1: Bắt buộc kiểm tra hợp lệ XSD toàn bộ 6 bảng trước khi mở giao dịch SQL
        var (allValid, validationResults, errorReport) = _validator.ValidateAllWithReport();
        if (!allValid)
        {
            throw new InvalidOperationException(
                "ĐÃ CHẶN ĐỒNG BỘ XML → SQL SERVER DO VI PHẠM LƯỢC ĐỒ XSD!\n" +
                "Dữ liệu hiện có trên SQL Server hoàn toàn không bị thay đổi.\n\n" +
                errorReport);
        }

        var result = new SyncOperationResult { ValidationResults = validationResults };

        using var conn = new SqlConnection(cfg.BuildConnectionString());
        conn.Open();
        using SqlTransaction tx = conn.BeginTransaction();

        string currentStep = "Khởi tạo giao dịch";
        try
        {
            // Bước 2: Xóa dữ liệu cũ theo thứ tự ngược khóa ngoại 3 tầng (Con -> Trung gian -> Cha)
            foreach (string tbl in XmlPaths.SyncDeleteOrder)
            {
                currentStep = $"Xóa dữ liệu cũ bảng dbo.{tbl}";
                using var delCmd = new SqlCommand($"DELETE FROM dbo.{tbl}", conn, tx);
                delCmd.ExecuteNonQuery();
            }

            // Bước 3: Nạp dữ liệu theo đúng phân cấp khóa ngoại 3 tầng
            // Tầng 1 (Bảng cha độc lập)
            currentStep = "Tầng 1 - Nạp dbo.NhanVien";
            result.TableCounts["NhanVien"] = InsertNhanVien(conn, tx);

            currentStep = "Tầng 1 - Nạp dbo.KhachHang";
            result.TableCounts["KhachHang"] = InsertKhachHang(conn, tx);

            currentStep = "Tầng 1 - Nạp dbo.XeMay";
            result.TableCounts["XeMay"] = InsertXeMay(conn, tx);

            // Tầng 2 (Bảng trung gian phụ thuộc Tầng 1)
            currentStep = "Tầng 2 - Nạp dbo.TaiKhoan";
            result.TableCounts["TaiKhoan"] = InsertTaiKhoan(conn, tx);

            currentStep = "Tầng 2 - Nạp dbo.HoaDon";
            result.TableCounts["HoaDon"] = InsertHoaDon(conn, tx);

            // Tầng 3 (Bảng chi tiết phụ thuộc Tầng 1 & Tầng 2)
            currentStep = "Tầng 3 - Nạp dbo.CTHoaDon";
            result.TableCounts["CTHoaDon"] = InsertCTHoaDon(conn, tx);

            tx.Commit();
            return result;
        }
        catch (Exception ex)
        {
            try { tx.Rollback(); } catch { /* ignore secondary rollback error */ }
            throw new InvalidOperationException(
                $"ĐỒNG BỘ THẤT BẠI tại bước [{currentStep}].\n" +
                "Hệ thống đã tự động ROLLBACK toàn bộ SqlTransaction — dữ liệu cũ trên SQL Server được bảo toàn nguyên vẹn!\n\n" +
                $"Chi tiết lỗi: {ex.Message}", ex);
        }
    }

    public Dictionary<string, int> SyncAllXmlToSql(DbConfig cfg) =>
        SyncAllXmlToSqlStrict(cfg).TableCounts;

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
