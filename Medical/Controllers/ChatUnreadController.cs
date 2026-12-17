using System.Security.Claims;
using Medical.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Medical.Controllers;

[Authorize(Roles = "Doctor")]
public class ChatUnreadController : Controller
{
    private readonly AppDbContext _db;

    public ChatUnreadController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("doctor/chat-unread")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var doctorUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(doctorUserId))
            return Challenge();

        var count = await _db.ChatMessages.CountAsync(
            m => m.ReceiverId == doctorUserId && !m.IsRead,
            cancellationToken);

        return Ok(new { count });
    }
}