using DatLichKhamBenh.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DatLichKhamBenh.Controllers;

public class BacSiController : Controller
{
    private readonly ApplicationDbContext _context;

    public BacSiController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> ChiTiet(int id)
    {
        var bacSi = await _context.BacSis
            .Include(b => b.ChuyenKhoa)
            .Include(b => b.CoSoYTe)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (bacSi == null)
            return NotFound();

        return View(bacSi);
    }
}
