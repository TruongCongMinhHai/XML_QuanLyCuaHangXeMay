using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QLCuaHangXeMay.Services;
using QLCuaHangXeMay.Web.ViewModels;

namespace QLCuaHangXeMay.Web.Controllers;

public class AccountController : Controller
{
    private readonly XmlDataService _xml;
    private readonly DatabaseSyncService _sync;

    public AccountController(XmlDataService xml, DatabaseSyncService sync)
    {
        _xml = xml;
        _sync = sync;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToLocal(returnUrl);
        }

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        string user = model.TenDangNhap.Trim();
        string pass = model.MatKhau.Trim();

        if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
        {
            ModelState.AddModelError(string.Empty, "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.");
            return View(model);
        }

        var account = _xml.Authenticate(user, pass);
        if (account == null)
        {
            ModelState.AddModelError(string.Empty, "Sai tên đăng nhập hoặc mật khẩu.");
            return View(model);
        }

        if (!string.Equals(account.TrangThai, "Hoạt động", StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(string.Empty, "Tài khoản này đang bị khóa. Vui lòng liên hệ quản trị viên.");
            return View(model);
        }

        var nv = _xml.GetNhanVienByMa(account.MaNV);
        bool isAdmin = string.Equals(account.Quyen, "Admin", StringComparison.OrdinalIgnoreCase);
        string displayName = nv?.HoTen ?? account.TenDangNhap;
        string roleLabel = isAdmin ? "Chủ cửa hàng (Admin)" : "Nhân viên bán hàng";

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, account.TenDangNhap),
            new(ClaimTypes.Name, account.TenDangNhap),
            new(ClaimTypes.Role, account.Quyen),
            new("DisplayName", displayName),
            new("MaNV", account.MaNV),
            new("RoleLabel", roleLabel)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = model.RememberMe });

        return RedirectToLocal(model.ReturnUrl);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    [Authorize]
    [HttpGet]
    public IActionResult ChangePassword()
    {
        return View(new ChangePasswordViewModel());
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ChangePassword(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        string username = User.Identity?.Name ?? string.Empty;
        var account = _xml.GetAllTaiKhoan().FirstOrDefault(a => a.TenDangNhap == username);
        if (account == null)
        {
            ModelState.AddModelError(string.Empty, "Không tìm thấy tài khoản đang đăng nhập trong TaiKhoan.xml.");
            return View(model);
        }

        if (model.MatKhauCu != account.MatKhau)
        {
            ModelState.AddModelError(nameof(model.MatKhauCu), "Mật khẩu cũ không đúng.");
            return View(model);
        }

        if (model.MatKhauMoi.Length < 4 || model.MatKhauMoi != model.MatKhauMoi.Trim())
        {
            ModelState.AddModelError(nameof(model.MatKhauMoi), "Mật khẩu mới phải từ 4 ký tự và không có khoảng trắng ở đầu hoặc cuối.");
            return View(model);
        }

        if (model.MatKhauMoi == model.MatKhauCu)
        {
            ModelState.AddModelError(nameof(model.MatKhauMoi), "Mật khẩu mới phải khác mật khẩu cũ.");
            return View(model);
        }

        account.MatKhau = model.MatKhauMoi;
        _xml.SaveTaiKhoan(account, isUpdate: true);

        var (synced, detail) = _sync.UpdatePassword(_sync.LoadConfig(), username, model.MatKhauMoi);
        if (synced)
        {
            TempData["SuccessMessage"] = "Đã đổi mật khẩu trong TaiKhoan.xml và cập nhật SQL Server.";
        }
        else
        {
            TempData["WarningMessage"] = $"Đã đổi mật khẩu trong TaiKhoan.xml. Chưa cập nhật được SQL Server: {detail}";
        }

        return RedirectToAction(nameof(ChangePassword));
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction("Index", "Home");
    }
}
