using System.ComponentModel.DataAnnotations;

namespace DatLichKhamBenh.Models;

public class ThanhToan
{
    public int Id { get; set; }

    public int LichHenId { get; set; }
    public LichHen? LichHen { get; set; }

    [Display(Name = "Phuong th?c thanh toán")]
    public string PhuongThuc { get; set; } = "Ti?n m?t";

    public decimal SoTien { get; set; }
    public string TrangThai { get; set; } = "Chua thanh toán";
    public string MaGiaoDich { get; set; } = string.Empty;
    public DateTime NgayTao { get; set; } = DateTime.Now;
    public DateTime? NgayThanhToan { get; set; }
}
