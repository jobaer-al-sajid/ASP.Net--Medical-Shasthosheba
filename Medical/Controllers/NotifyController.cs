using System.Security.Claims;
using Medical.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Medical.Controllers;

[Authorize]
[Route("notify")]
public class NotifyController : Controller
{
    private readonly AppDbContext _db;
    public NotifyController(AppDbContext db) => _db = db;

    [HttpGet("unread")]
    public async Task<IActionResult> Unread()
    {
        var me = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var n = await _db.ChatMessages.CountAsync(m => m.ReceiverId == me && !m.IsRead);
        return Json(new { count = n });
    }

    // Shesh unread message + total unread count
    [HttpGet("latest")]
    public async Task<IActionResult> Latest()
    {
        var me = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var count = await _db.ChatMessages.CountAsync(m => m.ReceiverId == me && !m.IsRead);
        if (count == 0) return Json(new { count = 0 });

        var last = await _db.ChatMessages
            .Where(m => m.ReceiverId == me && !m.IsRead)
            .OrderByDescending(m => m.SentAtUtc)
            .FirstAsync();

        var name = await _db.Users
            .Where(u => u.Id == last.SenderId)
            .Select(u => u.FullName)
            .FirstOrDefaultAsync();

        return Json(new { count, senderId = last.SenderId, name = name ?? "", text = last.Text });
    }
}