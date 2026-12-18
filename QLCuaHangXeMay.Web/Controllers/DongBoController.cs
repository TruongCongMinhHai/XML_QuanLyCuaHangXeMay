using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QLCuaHangXeMay.Models;
using QLCuaHangXeMay.Services;
using QLCuaHangXeMay.Web.ViewModels;

namespace QLCuaHangXeMay.Web.Controllers;

[Authorize(Policy = "Admin")]
public class DongBoController : Controller
{
    private readonly DatabaseSyncService _sync;

    public DongBoController(DatabaseSyncService sync)
    {
        _sync = sync;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var cfg = _sync.LoadConfig();
        var vm = ToViewModel(cfg);
        LoadCachedLogs(vm);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SaveConfig(DongBoViewModel vm)
    {
        var cfg = ToConfig(vm);
        vm.ConnectionStringPreview = cfg.BuildConnectionString();
        if (!ModelState.IsValid)
        {
            vm.ActionSuccess = false;
            vm.ActionMessage = "Vui lòng kiểm tra lại thông tin cấu hình kết nối.";
            AppendLogs(vm);
        return View("Index", vm);
        }

        try
        {
            _sync.SaveConfig(cfg);
            vm.ActionSuccess = true;
            vm.ActionMessage = $"Đã lưu cấu hình vào {Path.GetFileName(XmlPaths.DbConfigPath)}.";
            vm.Logs.Add($"[{Now()}] Lưu cấu hình thành công: {cfg.Server} / {cfg.Database}.");
        }
        catch (Exception ex)
        {
            vm.ActionSuccess = false;
            vm.ActionMessage = $"Không lưu được cấu hình: {ex.Message}";
            vm.Logs.Add($"[{Now()}] Lỗi lưu cấu hình: {ex.Message}");
        }

        AppendLogs(vm);
        return View("Index", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult TestConnection(DongBoViewModel vm)
    {
        var cfg = ToConfig(vm);
        vm.ConnectionStringPreview = cfg.BuildConnectionString();
        if (!ModelState.IsValid)
        {
            vm.ActionSuccess = false;
            vm.ActionMessage = "Vui lòng kiểm tra lại thông tin cấu hình kết nối.";
            AppendLogs(vm);
        return View("Index", vm);
        }

        try
        {
            _sync.SaveConfig(cfg);
            var (ok, message) = _sync.TestConnection(cfg);
            vm.ActionSuccess = ok;
            vm.ActionMessage = message;
            vm.Logs.Add($"[{Now()}] Kiểm tra kết nối: {(ok ? "Thành công" : "Thất bại")} — {message}");
        }
        catch (Exception ex)
        {
            vm.ActionSuccess = false;
            vm.ActionMessage = $"Lỗi kiểm tra kết nối: {ex.Message}";
            vm.Logs.Add($"[{Now()}] Lỗi kiểm tra kết nối: {ex.Message}");
        }

        AppendLogs(vm);
        return View("Index", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SqlToXml()
    {
        var cfg = _sync.LoadConfig();
        var vm = ToViewModel(cfg);
        vm.SyncDirection = "SQL Server → XML";
        vm.Logs.Add($"[{Now()}] Bắt đầu xuất 6 bảng từ SQL Server ({cfg.Server} / {cfg.Database}) sang XML...");

        try
        {
            var result = _sync.ExportAllFromSqlToXmlWithVerify(cfg);
            vm.Result = result;
            int totalRows = result.TableCounts.Values.Sum();
            vm.ActionSuccess = result.AllXsdValid;
            vm.ActionMessage = result.AllXsdValid
                ? $"Xuất SQL Server → XML hoàn tất ({totalRows} bản ghi). Cả 6 tệp XML đều hợp lệ XSD."
                : $"Xuất SQL Server → XML hoàn tất ({totalRows} bản ghi), nhưng có tệp chưa đạt chuẩn XSD.";

            foreach (var kv in result.TableCounts)
            {
                vm.Logs.Add($"[{Now()}] Đã xuất bảng {kv.Key}: {kv.Value} dòng.");
            }
            vm.Logs.Add($"[{Now()}] Kết quả kiểm tra XSD sau khi xuất: {(result.AllXsdValid ? "Hợp lệ" : "Có lỗi")}.");
        }
        catch (Exception ex)
        {
            vm.ActionSuccess = false;
            vm.ActionMessage = $"Đồng bộ SQL Server → XML thất bại: {ex.Message}";
            vm.Logs.Add($"[{Now()}] Lỗi SQL Server → XML: {ex.Message}");
        }

        AppendLogs(vm);
        return View("Index", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult XmlToSql()
    {
        var cfg = _sync.LoadConfig();
        var vm = ToViewModel(cfg);
        vm.SyncDirection = "XML → SQL Server";
        vm.Logs.Add($"[{Now()}] Bắt đầu kiểm tra XSD và đồng bộ XML → SQL Server ({cfg.Server} / {cfg.Database})...");

        try
        {
            var result = _sync.SyncAllXmlToSqlStrict(cfg);
            vm.Result = result;
            int totalRows = result.TableCounts.Values.Sum();
            vm.ActionSuccess = true;
            vm.ActionMessage = $"Đồng bộ XML → SQL Server thành công ({totalRows} bản ghi) trong 1 giao dịch SQL.";

            foreach (var kv in result.TableCounts)
            {
                vm.Logs.Add($"[{Now()}] Đã nạp bảng dbo.{kv.Key}: {kv.Value} dòng.");
            }
            vm.Logs.Add($"[{Now()}] Commit SqlTransaction thành công.");
        }
        catch (Exception ex)
        {
            vm.ActionSuccess = false;
            vm.ActionMessage = ex.Message;
            vm.Logs.Add($"[{Now()}] Lỗi XML → SQL Server: {ex.Message}");
        }

        AppendLogs(vm);
        return View("Index", vm);
    }

    private static DongBoViewModel ToViewModel(DbConfig cfg) => new()
    {
        Server = cfg.Server,
        Database = cfg.Database,
        IntegratedSecurity = cfg.IntegratedSecurity,
        UserId = cfg.UserId,
        Password = cfg.Password,
        TrustServerCertificate = cfg.TrustServerCertificate,
        ConnectionStringPreview = cfg.BuildConnectionString()
    };

    private static DbConfig ToConfig(DongBoViewModel vm) => new()
    {
        Server = vm.Server.Trim(),
        Database = vm.Database.Trim(),
        IntegratedSecurity = vm.IntegratedSecurity,
        UserId = (vm.UserId ?? string.Empty).Trim(),
        Password = vm.Password ?? string.Empty,
        TrustServerCertificate = vm.TrustServerCertificate
    };

        private static readonly object _logLock = new();
    private static readonly List<string> _cachedLogs = new();

    private static void AppendLogs(DongBoViewModel vm)
    {
        lock (_logLock)
        {
            foreach (var line in vm.Logs)
            {
                _cachedLogs.Add(line);
            }
            if (_cachedLogs.Count > 100)
            {
                _cachedLogs.RemoveRange(0, _cachedLogs.Count - 100);
            }
            vm.Logs = new List<string>(_cachedLogs);
        }
    }

    private static void LoadCachedLogs(DongBoViewModel vm)
    {
        lock (_logLock)
        {
            vm.Logs = new List<string>(_cachedLogs);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ClearLogs()
    {
        lock (_logLock)
        {
            _cachedLogs.Clear();
        }
        return RedirectToAction(nameof(Index));
    }
    private static string Now() => DateTime.Now.ToString("HH:mm:ss");
}

