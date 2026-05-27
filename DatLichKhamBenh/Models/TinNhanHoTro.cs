using System.ComponentModel.DataAnnotations;

namespace DatLichKhamBenh.Models;

public class TinNhanHoTro
{
    public int Id { get; set; }

    [Required]
    public string SessionId { get; set; } = string.Empty;

    [Required]
    [StringLength(300)]
    public string NoiDung { get; set; } = string.Empty;

    public bool TuNguoiDung { get; set; }
    public DateTime NgayGui { get; set; } = DateTime.Now;
}
