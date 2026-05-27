using System.ComponentModel.DataAnnotations.Schema;

namespace DatLichKhamBenh.Models;


public class ChuyenKhoa
{
    public int Id { get; set; }
    public string Ten { get; set; } = string.Empty;
    public string? MoTa { get; set; }
    public string? Slug { get; set; }

    public ICollection<BacSi> BacSis { get; set; } = new List<BacSi>();
    public ICollection<CoSoYTe> CoSoYTes { get; set; } = new List<CoSoYTe>();
}
