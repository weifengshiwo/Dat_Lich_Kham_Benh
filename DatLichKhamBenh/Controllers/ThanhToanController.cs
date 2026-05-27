using DatLichKhamBenh.Data;
using DatLichKhamBenh.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DatLichKhamBenh.Controllers;

public class ThanhToanController : Controller
{
    private readonly ApplicationDbContext _context;

    public ThanhToanController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Checkout(int lichHenId)
    {
        var lichHen = await _context.LichHens
            .Include(l => l.BacSi)
            .Include(l => l.CoSoYTe)
            .Include(l => l.ThanhToans)
            .FirstOrDefaultAsync(l => l.Id == lichHenId);

        if (lichHen == null)
            return NotFound();

        return View(lichHen);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(int lichHenId, string phuongThuc)
    {
        var thanhToan = await _context.ThanhToans.FirstOrDefaultAsync(t => t.LichHenId == lichHenId);
        var lichHen = await _context.LichHens.FirstOrDefaultAsync(l => l.Id == lichHenId);

        if (thanhToan == null || lichHen == null)
            return NotFound();

        thanhToan.PhuongThuc = phuongThuc;
        thanhToan.TrangThai = "Ðã thanh toán";
        thanhToan.NgayThanhToan = DateTime.Now;

        lichHen.TrangThai = "Ðã xác nh?n";

        await _context.SaveChangesAsync();

        TempData["Success"] = $"Thanh toán thành công qua {phuongThuc}.";
        return RedirectToAction("Index", "LichHen");
    }
}
