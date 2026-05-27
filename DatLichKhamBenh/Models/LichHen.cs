using System.ComponentModel.DataAnnotations;

namespace DatLichKhamBenh.Models;

public class LichHen
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng ch?n co s? khám")]
    [Display(Name = "Co s? khám")]
    public int CoSoYTeId { get; set; }
    public CoSoYTe? CoSoYTe { get; set; }

    [Required(ErrorMessage = "Vui lòng ch?n bác si")]
    [Display(Name = "Bác si")]
    public int BacSiId { get; set; }
    public BacSi? BacSi { get; set; }

    [Required(ErrorMessage = "Vui lòng nh?p h? tên")]
    [Display(Name = "H? và tên")]
    public string HoTenBenhNhan { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nh?p s? di?n tho?i")]
    [Phone(ErrorMessage = "S? di?n tho?i không h?p l?")]
    [Display(Name = "S? di?n tho?i")]
    public string SoDienThoai { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Email không h?p l?")]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Vui lòng nh?p d?a ch? liên h?")]
    [Display(Name = "Ð?a ch? liên h?")]
    public string DiaChiLienHe { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng ch?n ngày khám")]
    [DataType(DataType.Date)]
    [Display(Name = "Ngày khám")]
    public DateTime NgayKham { get; set; }

    [Required(ErrorMessage = "Vui lòng ch?n gi? khám")]
    [Display(Name = "Gi? khám")]
    public string GioKham { get; set; } = string.Empty;

    [Display(Name = "Ghi chú")]
    public string? GhiChu { get; set; }

    public string MaDatLich { get; set; } = string.Empty;
    public decimal TongTien { get; set; }
    public DateTime NgayTao { get; set; } = DateTime.Now;
    public string TrangThai { get; set; } = "Ch? xác nh?n";

    public ICollection<ThanhToan> ThanhToans { get; set; } = new List<ThanhToan>();
}
