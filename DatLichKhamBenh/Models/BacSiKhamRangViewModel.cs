namespace DatLichKhamBenh.Models;

public class BacSiKhamRangViewModel
{
    public ChuyenKhoa ChuyenKhoa { get; set; } = null!;
    public List<CoSoYTe> CoSoYTes { get; set; } = new();
    public List<BacSi> BacSis { get; set; } = new();
    public string? TuKhoaTimKiem { get; set; }
}
