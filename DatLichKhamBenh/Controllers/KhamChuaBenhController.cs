using DatLichKhamBenh.Data;
using DatLichKhamBenh.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DatLichKhamBenh.Controllers;

public class KhamChuaBenhController : Controller
{
    private readonly ApplicationDbContext _context;

    public KhamChuaBenhController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> BacSiKhamRang(string? q)
    {
        // Use the DbSet property name defined in ApplicationDbContext (ChuyenKhoa)
        var chuyenKhoa = await _context.ChuyenKhoa
            .FirstOrDefaultAsync(c => c.Slug == "bac-si-kham-rang");

        if (chuyenKhoa == null)
            return NotFound();

        // Build IQueryable filters first (do not await until materializing with ToListAsync)
        var coSoQuery = _context.CoSoYTe
            .Where(c => c.ChuyenKhoaId == chuyenKhoa.Id);

        var bacSiQuery = _context.BacSi
            .Include(b => b.CoSoYTe)
            .Where(b => b.ChuyenKhoaId == chuyenKhoa.Id);

        if (!string.IsNullOrWhiteSpace(q))
        {
            var keyword = q.Trim().ToLower();
            bacSiQuery = bacSiQuery.Where(b =>
                b.HoTen.ToLower().Contains(keyword) ||
                (b.MoTa != null && b.MoTa.ToLower().Contains(keyword)));
            coSoQuery = coSoQuery.Where(c =>
                c.Ten.ToLower().Contains(keyword) ||
                (c.MoTa != null && c.MoTa.ToLower().Contains(keyword)));
        }

        var viewModel = new BacSiKhamRangViewModel
        {
            ChuyenKhoa = chuyenKhoa,
            CoSoYTes = await coSoQuery.ToListAsync(),
            BacSis = await bacSiQuery.ToListAsync(),
            TuKhoaTimKiem = q
        };

        return View(viewModel);
    }
}
