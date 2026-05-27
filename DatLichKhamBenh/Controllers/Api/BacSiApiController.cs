using DatLichKhamBenh.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DatLichKhamBenh.Controllers.Api;

[Route("api/[controller]")]
[ApiController]
public class BacSiApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public BacSiApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("tim-kiem")]
    public async Task<IActionResult> TimKiem(string? q, int? coSoYTeId)
    {
        var query = _context.BacSis
            .Include(b => b.CoSoYTe)
            .AsQueryable();

        if (coSoYTeId.HasValue && coSoYTeId.Value > 0)
            query = query.Where(b => b.CoSoYTeId == coSoYTeId.Value);

        if (!string.IsNullOrWhiteSpace(q))
        {
            var keyword = q.Trim().ToLower();
            query = query.Where(b =>
                b.HoTen.ToLower().Contains(keyword) ||
                (b.MoTa != null && b.MoTa.ToLower().Contains(keyword)));
        }

        var results = await query
            .OrderBy(b => b.HoTen)
            .Select(b => new
            {
                b.Id,
                b.HoTen,
                b.HocVi,
                MoTa = b.MoTa != null && b.MoTa.Length > 120 ? b.MoTa.Substring(0, 120) + "..." : b.MoTa,
                b.DoTuoiKham,
                CoSoYTe = b.CoSoYTe != null ? b.CoSoYTe.Ten : null,
                UrlChiTiet = Url.Action("ChiTiet", "BacSi", new { id = b.Id }, Request.Scheme),
                UrlDatLich = Url.Action("DatLich", "LichHen", new { bacSiId = b.Id }, Request.Scheme)
            })
            .Take(20)
            .ToListAsync();

        return Ok(results);
    }

    [HttpGet("theo-co-so")]
    public async Task<IActionResult> TheoCoSo(int coSoYTeId)
    {
        var doctors = await _context.BacSis
            .Where(b => b.CoSoYTeId == coSoYTeId)
            .OrderBy(b => b.HoTen)
            .Select(b => new { b.Id, b.HoTen })
            .ToListAsync();

        return Ok(doctors);
    }
}
