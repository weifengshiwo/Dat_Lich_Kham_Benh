using DatLichKhamBenh.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DatLichKhamBenh.ViewModels;

public class DatLichViewModel
{
    public LichHen LichHen { get; set; } = new();
    public List<SelectListItem> CoSoOptions { get; set; } = new();
    public List<SelectListItem> BacSiOptions { get; set; } = new();
    public List<SelectListItem> GioOptions { get; set; } = new();
}
