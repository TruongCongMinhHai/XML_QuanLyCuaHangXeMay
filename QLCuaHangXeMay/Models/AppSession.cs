namespace QLCuaHangXeMay.Models;

public static class AppSession
{
    public static TaiKhoan? CurrentAccount { get; private set; }
    public static NhanVien? CurrentEmployee { get; private set; }

    public static bool IsLoggedIn => CurrentAccount != null;
    public static bool IsAdmin => string.Equals(CurrentAccount?.Quyen, "Admin", StringComparison.OrdinalIgnoreCase);

    public static string DisplayName => CurrentEmployee?.HoTen ?? CurrentAccount?.TenDangNhap ?? "Khách";
    public static string RoleLabel => IsAdmin ? "Chủ cửa hàng (Admin)" : "Nhân viên bán hàng";

    public static void SignIn(TaiKhoan account, NhanVien? employee)
    {
        CurrentAccount = account;
        CurrentEmployee = employee;
    }

    public static void SignOut()
    {
        CurrentAccount = null;
        CurrentEmployee = null;
    }
}
