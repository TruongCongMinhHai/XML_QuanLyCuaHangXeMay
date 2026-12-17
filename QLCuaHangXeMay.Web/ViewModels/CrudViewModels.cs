using System.ComponentModel.DataAnnotations;
using QLCuaHangXeMay.Models;

namespace QLCuaHangXeMay.Web.ViewModels;

public class XeMayFormViewModel
{
    public bool IsEdit { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mã xe.")]
    [Display(Name = "Mã xe")]
    public string MaXe { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tên xe.")]
    [Display(Name = "Tên xe")]
    public string TenXe { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập hãng sản xuất.")]
    [Display(Name = "Hãng sản xuất")]
    public string HangSX { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn loại xe.")]
    [Display(Name = "Loại xe")]
    public string LoaiXe { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập màu sắc.")]
    [Display(Name = "Màu sắc")]
    public string MauSac { get; set; } = string.Empty;

    [Range(50, 2500, ErrorMessage = "Dung tích phải từ 50 đến 2500 cc.")]
    [Display(Name = "Dung tích (cc)")]
    public int DungTichCC { get; set; } = 125;

    [Range(1990, 2100, ErrorMessage = "Năm sản xuất không hợp lệ.")]
    [Display(Name = "Năm sản xuất")]
    public int NamSX { get; set; } = DateTime.Now.Year;

    [Range(0, 100000, ErrorMessage = "Số lượng tồn phải từ 0 trở lên.")]
    [Display(Name = "Số lượng tồn")]
    public int SoLuongTon { get; set; }

    [Range(1000000, 10000000000, ErrorMessage = "Giá bán phải từ 1.000.000 ₫ trở lên.")]
    [Display(Name = "Giá bán (VNĐ)")]
    public decimal GiaBan { get; set; }

    [Display(Name = "Mô tả")]
    public string? MoTa { get; set; }

    public List<string> XsdErrors { get; set; } = new();
}

public class KhachHangFormViewModel
{
    public bool IsEdit { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mã khách hàng.")]
    [Display(Name = "Mã khách hàng")]
    public string MaKH { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
    [Display(Name = "Họ tên")]
    public string HoTen { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập CCCD.")]
    [Display(Name = "CCCD")]
    public string CCCD { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập địa chỉ.")]
    [Display(Name = "Địa chỉ")]
    public string DiaChi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    [Display(Name = "Số điện thoại")]
    public string SDT { get; set; } = string.Empty;

    public List<string> XsdErrors { get; set; } = new();
}

public class NhanVienFormViewModel
{
    public bool IsEdit { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mã nhân viên.")]
    [Display(Name = "Mã nhân viên")]
    public string MaNV { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
    [Display(Name = "Họ tên")]
    public string HoTen { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập chức vụ.")]
    [Display(Name = "Chức vụ")]
    public string ChucVu { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập địa chỉ.")]
    [Display(Name = "Địa chỉ")]
    public string DiaChi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    [Display(Name = "Số điện thoại")]
    public string SDT { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    public List<string> XsdErrors { get; set; } = new();
}

public class TaiKhoanFormViewModel
{
    public bool IsEdit { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập.")]
    [Display(Name = "Tên đăng nhập")]
    public string TenDangNhap { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    [StringLength(100, MinimumLength = 4, ErrorMessage = "Mật khẩu phải từ 4 đến 100 ký tự.")]
    [Display(Name = "Mật khẩu")]
    public string MatKhau { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn quyền.")]
    [Display(Name = "Quyền")]
    public string Quyen { get; set; } = "NhanVien";

    [Required(ErrorMessage = "Vui lòng chọn nhân viên.")]
    [Display(Name = "Nhân viên")]
    public string MaNV { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn trạng thái.")]
    [Display(Name = "Trạng thái")]
    public string TrangThai { get; set; } = "Hoạt động";

    public List<NhanVien> NhanVienList { get; set; } = new();
    public List<string> XsdErrors { get; set; } = new();
}
