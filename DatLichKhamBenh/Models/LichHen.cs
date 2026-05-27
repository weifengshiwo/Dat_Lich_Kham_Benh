using System.ComponentModel.DataAnnotations;

namespace DatLichKhamBenh.Models;

public class LichHen
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn bác sĩ")]
    [Display(Name = "Bác sĩ")]
    public int BacSiId { get; set; }
    public BacSi? BacSi { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập họ tên")]
    [Display(Name = "Họ và tên")]
    public string HoTenBenhNhan { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
    [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
    [Display(Name = "Số điện thoại")]
    public string SoDienThoai { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn ngày khám")]
    [DataType(DataType.Date)]
    [Display(Name = "Ngày khám")]
    public DateTime NgayKham { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn giờ khám")]
    [Display(Name = "Giờ khám")]
    public string GioKham { get; set; } = string.Empty;

    [Display(Name = "Ghi chú")]
    public string? GhiChu { get; set; }

    public DateTime NgayTao { get; set; } = DateTime.Now;
    public string TrangThai { get; set; } = "Chờ xác nhận";
}
