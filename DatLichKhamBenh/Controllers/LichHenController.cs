using DatLichKhamBenh.Data;
using DatLichKhamBenh.Models;
using DatLichKhamBenh.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DatLichKhamBenh.Controllers;

public class LichHenController : Controller
{
    private static readonly string[] KhungGioMacDinh = ["07:30", "08:00", "09:00", "10:00", "14:00", "15:00", "16:00", "17:00"];
    private readonly ApplicationDbContext _context;

    public LichHenController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var lichHens = await _context.LichHens
            .Include(l => l.BacSi)
            .Include(l => l.CoSoYTe)
            .Include(l => l.ThanhToans)
            .OrderByDescending(l => l.NgayTao)
            .ToListAsync();

        return View(lichHens);
    }

    [HttpGet]
    public async Task<IActionResult> DatLich(int? bacSiId)
    {
        var model = new LichHen
        {
            BacSiId = bacSiId ?? 0,
            NgayKham = DateTime.Today.AddDays(1)
        };

        if (bacSiId.HasValue && bacSiId.Value > 0)
        {
            var bacSi = await _context.BacSis.AsNoTracking().FirstOrDefaultAsync(x => x.Id == bacSiId.Value);
            model.CoSoYTeId = bacSi?.CoSoYTeId ?? 0;
        }

        var vm = await BuildDatLichViewModel(model);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DatLich(DatLichViewModel vm)
    {
        var model = vm.LichHen;

        if (model.BacSiId <= 0)
            ModelState.AddModelError("LichHen.BacSiId", "Vui lòng chọn bác si");
        if (model.CoSoYTeId <= 0)
            ModelState.AddModelError("LichHen.CoSoYTeId", "Vui lòng chọn cơ sở khám");

        if (model.NgayKham.Date < DateTime.Today)
            ModelState.AddModelError("LichHen.NgayKham", "Ngày khám phải từ hôm nay trở đi");

        var trungLich = await _context.LichHens.AnyAsync(l =>
            l.BacSiId == model.BacSiId &&
            l.NgayKham.Date == model.NgayKham.Date &&
            l.GioKham == model.GioKham);

        if (trungLich)
            ModelState.AddModelError("LichHen.GioKham", "Khung giờ đã có người đặt, vui lòng chọn giờ khác");

        if (!ModelState.IsValid)
        {
            vm = await BuildDatLichViewModel(model);
            return View(vm);
        }

        model.NgayTao = DateTime.Now;
        model.TrangThai = "Chờ thanh toán";
        model.MaDatLich = $"DLK-{DateTime.Now:yyyyMMddHHmmss}";
        model.TongTien = 300000;

        _context.LichHens.Add(model);
        await _context.SaveChangesAsync();

        var thanhToan = new ThanhToan
        {
            LichHenId = model.Id,
            SoTien = model.TongTien,
            PhuongThuc = "Tiền mặt",
            TrangThai = "Chưa thanh toán",
            MaGiaoDich = $"PAY-{Guid.NewGuid().ToString("N")[..10].ToUpper()}"
        };

        _context.ThanhToans.Add(thanhToan);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Ðặt lịch thành công. Vui lòng hoàn tất thanh toán.";
        return RedirectToAction("Checkout", "ThanhToan", new { lichHenId = model.Id });
    }

    private async Task<DatLichViewModel> BuildDatLichViewModel(LichHen lichHen)
    {
        var coSoOptions = await _context.CoSoYTes
            .OrderBy(c => c.Ten)
            .Select(c => new SelectListItem(c.Ten, c.Id.ToString()))
            .ToListAsync();

        var bacSiQuery = _context.BacSis.AsNoTracking().AsQueryable();
        if (lichHen.CoSoYTeId > 0)
            bacSiQuery = bacSiQuery.Where(b => b.CoSoYTeId == lichHen.CoSoYTeId);

        var bacSiOptions = await bacSiQuery
            .OrderBy(b => b.HoTen)
            .Select(b => new SelectListItem(b.HoTen, b.Id.ToString()))
            .ToListAsync();

        var khungGioDaDat = new HashSet<string>(await _context.LichHens
            .Where(l => l.BacSiId == lichHen.BacSiId && l.NgayKham.Date == lichHen.NgayKham.Date)
            .Select(l => l.GioKham)
            .ToListAsync());

        var gioOptions = KhungGioMacDinh.Select(g => new SelectListItem($"{g}{(khungGioDaDat.Contains(g) ? " (Đã đặt)" : string.Empty)}", g)
        {
            Disabled = khungGioDaDat.Contains(g)
        }).ToList();

        return new DatLichViewModel
        {
            LichHen = lichHen,
            CoSoOptions = coSoOptions,
            BacSiOptions = bacSiOptions,
            GioOptions = gioOptions
        };
    }
}
