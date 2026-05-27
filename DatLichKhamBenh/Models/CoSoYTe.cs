namespace DatLichKhamBenh.Models;

public class CoSoYTe
{
    public int Id { get; set; }
    public string Ten { get; set; } = string.Empty;
    public string? MoTa { get; set; }
    public string? DiaChi { get; set; }
    public string? HinhAnh { get; set; }
    public bool LaPhongKham { get; set; } = true;

    public int ChuyenKhoaId { get; set; }
    public ChuyenKhoa? ChuyenKhoa { get; set; }

    public ICollection<BacSi> BacSis { get; set; } = new List<BacSi>();
}
