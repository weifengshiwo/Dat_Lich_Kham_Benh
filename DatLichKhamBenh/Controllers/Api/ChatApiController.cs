using DatLichKhamBenh.Data;
using DatLichKhamBenh.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DatLichKhamBenh.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class ChatApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ChatApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("messages")]
    public async Task<IActionResult> Messages(string sessionId)
    {
        var messages = await _context.TinNhanHoTros
            .Where(x => x.SessionId == sessionId)
            .OrderBy(x => x.NgayGui)
            .Select(x => new
            {
                x.NoiDung,
                x.TuNguoiDung,
                x.NgayGui
            })
            .ToListAsync();

        if (messages.Count == 0)
        {
            var welcome = new TinNhanHoTro
            {
                SessionId = sessionId,
                NoiDung = "Xin chào, BookingCare có th? h? tr? d?t l?ch, ch?n bác si và thanh toán cho b?n.",
                TuNguoiDung = false
            };
            _context.TinNhanHoTros.Add(welcome);
            await _context.SaveChangesAsync();
            messages.Add(new { welcome.NoiDung, welcome.TuNguoiDung, welcome.NgayGui });
        }

        return Ok(messages);
    }

    [HttpPost("send")]
    public async Task<IActionResult> Send([FromBody] ChatRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.SessionId) || string.IsNullOrWhiteSpace(request.NoiDung))
            return BadRequest();

        var userMessage = new TinNhanHoTro
        {
            SessionId = request.SessionId,
            NoiDung = request.NoiDung.Trim(),
            TuNguoiDung = true
        };
        _context.TinNhanHoTros.Add(userMessage);

        var botReply = new TinNhanHoTro
        {
            SessionId = request.SessionId,
            NoiDung = "Ðã ghi nh?n yêu c?u c?a b?n. Nhân viên s? liên h? xác nh?n l?ch khám trong ít phút.",
            TuNguoiDung = false
        };
        _context.TinNhanHoTros.Add(botReply);

        await _context.SaveChangesAsync();
        return Ok();
    }

    public class ChatRequest
    {
        public string SessionId { get; set; } = string.Empty;
        public string NoiDung { get; set; } = string.Empty;
    }
}
