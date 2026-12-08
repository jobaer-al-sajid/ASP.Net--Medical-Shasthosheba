using Medical.Data;
using Medical.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Medical.Hubs;

[Authorize]
public class ChatHub : Hub
{
    private readonly AppDbContext _db;
    private readonly UserManager<ApplicationUser> _um;

    public ChatHub(AppDbContext db, UserManager<ApplicationUser> um)
    {
        _db = db;
        _um = um;
    }

    public async Task Send(string toUserId, string text)
    {
        text = (text ?? "").Trim();
        if (text.Length == 0 || text.Length > 1000) return;

        var me = Context.UserIdentifier;
        if (string.IsNullOrEmpty(me) || me == toUserId) return;

        var meUser = await _um.FindByIdAsync(me);
        var toUser = await _um.FindByIdAsync(toUserId);
        if (meUser == null || toUser == null) return;

        // Shudhu Patient <-> Doctor
        var meIsDoctor = await _um.IsInRoleAsync(meUser, "Doctor");
        var toIsDoctor = await _um.IsInRoleAsync(toUser, "Doctor");
        if (meIsDoctor == toIsDoctor) return;

        // Doctor reply dile reply time hishab
        int? replySeconds = null;
        if (meIsDoctor)
        {
            var lastIn = await _db.ChatMessages
                .Where(m => m.SenderId == toUserId && m.ReceiverId == me)
                .OrderByDescending(m => m.SentAtUtc)
                .FirstOrDefaultAsync();

            if (lastIn != null)
            {
                var alreadyAnswered = await _db.ChatMessages.AnyAsync(m =>
                    m.SenderId == me && m.ReceiverId == toUserId && m.SentAtUtc > lastIn.SentAtUtc);

                if (!alreadyAnswered)
                    replySeconds = (int)(DateTime.UtcNow - lastIn.SentAtUtc).TotalSeconds;
            }
        }

        var msg = new ChatMessage
        {
            SenderId = me,
            ReceiverId = toUserId,
            Text = text,
            SentAtUtc = DateTime.UtcNow,
            ReplySeconds = replySeconds
        };
        _db.ChatMessages.Add(msg);
        await _db.SaveChangesAsync();

        var payload = new
        {
            id = msg.Id,
            senderId = me,
            receiverId = toUserId,
            text = msg.Text,
            time = msg.SentAtUtc.ToString("o")
        };

        await Clients.Users(new[] { me, toUserId }).SendAsync("Receive", payload);
    }

    public async Task MarkRead(string otherUserId)
    {
        var me = Context.UserIdentifier;
        if (string.IsNullOrEmpty(me)) return;

        await _db.ChatMessages
            .Where(m => m.SenderId == otherUserId && m.ReceiverId == me && !m.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.IsRead, true));
    }
}