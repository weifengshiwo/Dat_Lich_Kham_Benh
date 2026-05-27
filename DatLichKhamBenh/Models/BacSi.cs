namespace DatLichKhamBenh.Models;

public class BacSi
{
    public int Id { get; set; }
    public string HoTen { get; set; } = string.Empty;
    public string? HocVi { get; set; }
    public string? MoTa { get; set; }
    public string? HinhAnh { get; set; }
    public string? DoTuoiKham { get; set; }

    public int ChuyenKhoaId { get; set; }
    public ChuyenKhoa? ChuyenKhoa { get; set; }

    public int? CoSoYTeId { get; set; }
    public CoSoYTe? CoSoYTe { get; set; }

    public ICollection<LichHen> LichHens { get; set; } = new List<LichHen>();
}
