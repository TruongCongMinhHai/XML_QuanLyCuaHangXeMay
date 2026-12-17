using System.Globalization;

namespace QLCuaHangXeMay.Services;

/// <summary>
/// Hàm định dạng dùng chung cho cả WinForms và Web (không phụ thuộc giao diện).
/// </summary>
public static class FormatHelper
{
    public static string FormatVnd(decimal amount) =>
        string.Format(new CultureInfo("vi-VN"), "{0:#,##0} ₫", amount);
}
