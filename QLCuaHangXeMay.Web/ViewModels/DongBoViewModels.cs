using System.ComponentModel.DataAnnotations;
using QLCuaHangXeMay.Services;

namespace QLCuaHangXeMay.Web.ViewModels;

public class DongBoViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập tên Server.")]
    [Display(Name = "SQL Server")]
    public string Server { get; set; } = ".";

    [Required(ErrorMessage = "Vui lòng nhập tên Database.")]
    [Display(Name = "Database")]
    public string Database { get; set; } = "QLCuaHangXeMay";

    [Display(Name = "Xác thực Windows (Integrated Security)")]
    public bool IntegratedSecurity { get; set; } = true;

    [Display(Name = "Tài khoản SQL (User Id)")]
    public string? UserId { get; set; }

    [Display(Name = "Mật khẩu SQL (Password)")]
    public string? Password { get; set; }

    [Display(Name = "Tin cậy chứng chỉ máy chủ (TrustServerCertificate)")]
    public bool TrustServerCertificate { get; set; } = true;

    public string ConnectionStringPreview { get; set; } = string.Empty;
    public string? ActionMessage { get; set; }
    public bool ActionSuccess { get; set; }
    public string? SyncDirection { get; set; }
    public SyncOperationResult? Result { get; set; }
    public List<string> Logs { get; set; } = new();
}
