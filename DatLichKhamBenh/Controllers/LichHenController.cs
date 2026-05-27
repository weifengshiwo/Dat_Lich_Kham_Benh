using DatLichKhamBenh.Data;
using DatLichKhamBenh.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DatLichKhamBenh.Controllers;

public class LichHenController : Controller
{
    private readonly ApplicationDbContext _context;

    public LichHenController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var lichHens = await _context.LichHens
            .Include(l => l.BacSi)
            .OrderByDescending(l => l.NgayTao)
            .ToListAsync();

        return View(lichHens);
    }

    [HttpGet]
    public async Task<IActionResult> DatLich(int? bacSiId)
    {
        await LoadBacSiSelectList(bacSiId);
        var model = new LichHen
        {
            BacSiId = bacSiId ?? 0,
            NgayKham = DateTime.Today.AddDays(1)
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DatLich(LichHen model)
    {
        if (model.BacSiId <= 0)
            ModelState.AddModelError(nameof(model.BacSiId), "Vui lòng chọn bác sĩ");

        if (!ModelState.IsValid)
        {
            await LoadBacSiSelectList(model.BacSiId);
            return View(model);
        }

        model.NgayTao = DateTime.Now;
        model.TrangThai = "Chờ xác nhận";
        _context.LichHens.Add(model);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Đặt lịch khám thành công! Chúng tôi sẽ liên hệ xác nhận sớm nhất.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadBacSiSelectList(int? selectedId)
    {
        var bacSis = await _context.BacSis
            .OrderBy(b => b.HoTen)
            .Select(b => new { b.Id, b.HoTen })
            .ToListAsync();

        ViewBag.BacSiId = new SelectList(bacSis, "Id", "HoTen", selectedId);
    }
}
