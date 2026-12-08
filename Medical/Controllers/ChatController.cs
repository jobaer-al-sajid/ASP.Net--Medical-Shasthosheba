using Medical.Data;
using Medical.Models;
using Medical.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Medical.Controllers;

[Authorize]
[Route("chat")]
public class ChatController : Controller
{
    private readonly AppDbContext _db;
    private readonly UserManager<ApplicationUser> _um;

    public ChatController(AppDbContext db, UserManager<ApplicationUser> um)
    {
        _db = db;
        _um = um;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var me = _um.GetUserId(User)!;

        var msgs = await _db.ChatMessages
            .Where(m => m.SenderId == me || m.ReceiverId == me)
            .OrderByDescending(m => m.SentAtUtc)
            .ToListAsync();

        var otherIds = msgs
            .Select(m => m.SenderId == me ? m.ReceiverId : m.SenderId)
            .Distinct().ToList();

        var names = await _um.Users
            .Where(u => otherIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.FullName ?? u.UserName ?? "User");

        var list = otherIds.Select(o =>
        {
            var last = msgs.First(m => m.SenderId == o || m.ReceiverId == o);
            return new ChatListItem
            {
                OtherId = o,
                Name = names.TryGetValue(o, out var n) ? n : "User",
                LastText = last.Text,
                LastAtUtc = last.SentAtUtc,
                Unread = msgs.Count(m => m.SenderId == o && m.ReceiverId == me && !m.IsRead)
            };
        }).OrderByDescending(x => x.LastAtUtc).ToList();

        return View(list);
    }

    [HttpGet("{otherId}")]
    public async Task<IActionResult> Room(string otherId)
    {
        var me = _um.GetUserId(User)!;
        if (otherId == me) return RedirectToAction(nameof(Index));

        var meUser = await _um.FindByIdAsync(me);
        var other = await _um.FindByIdAsync(otherId);
        if (meUser == null || other == null) return NotFound();

        var meIsDoctor = await _um.IsInRoleAsync(meUser, "Doctor");
        var otherIsDoctor = await _um.IsInRoleAsync(other, "Doctor");
        if (meIsDoctor == otherIsDoctor) return Forbid();

        var msgs = await _db.ChatMessages
            .Where(m => (m.SenderId == me && m.ReceiverId == otherId) ||
                        (m.SenderId == otherId && m.ReceiverId == me))
            .OrderByDescending(m => m.SentAtUtc)
            .Take(100)
            .ToListAsync();
        msgs.Reverse();

        await _db.ChatMessages
            .Where(m => m.SenderId == otherId && m.ReceiverId == me && !m.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.IsRead, true));

        var vm = new ChatRoomVm
        {
            MyId = me,
            OtherId = otherId,
            OtherName = other.FullName ?? other.UserName ?? "User",
            Messages = msgs.Select(m => new ChatMsgVm
            {
                Mine = m.SenderId == me,
                Text = m.Text,
                SentAtUtc = m.SentAtUtc
            }).ToList()
        };
        return View(vm);
    }
}