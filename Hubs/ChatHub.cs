using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebChat.Data;
using WebChat.Models;

namespace WebChat.Hubs;

[Authorize]
public class ChatHub : Hub
{
    private readonly AppDbContext _db;
    public ChatHub(AppDbContext db) => _db = db;

    private Guid GetUserId()
    {
        var userIdClaim =
            Context.User?.Claims.FirstOrDefault(c =>
                c.Type == "sub" ||
                c.Type == "id" ||
                c.Type == ClaimTypes.NameIdentifier);

        if (userIdClaim == null)
            throw new HubException("UserId claim not found");

        return Guid.Parse(userIdClaim.Value);
    }


    public async Task JoinConversation(string conversationId)
    {
        var userId = GetUserId();
        var cid = Guid.Parse(conversationId);

        var isMember = await _db.ConversationMembers
            .AnyAsync(x => x.ConversationId == cid && x.UserId == userId);

        if (!isMember)
            throw new HubException("Not a member");

        await Groups.AddToGroupAsync(Context.ConnectionId, cid.ToString());

        // ✅ GỬI XÁC NHẬN JOIN
        await Clients.Caller.SendAsync("Joined", cid.ToString());
    }

    public async Task SendMessage(string conversationId, string content)
    {
        var userId = GetUserId();
        var cid = Guid.Parse(conversationId);

        var isMember = await _db.ConversationMembers
            .AnyAsync(x => x.ConversationId == cid && x.UserId == userId);

        if (!isMember)
            throw new HubException("Not a member");

        var msg = new Message
        {
            Id = Guid.NewGuid(),
            ConversationId = cid,
            SenderId = userId,
            Content = content,
            SentAt = DateTime.UtcNow
        };

        _db.Messages.Add(msg);
        await _db.SaveChangesAsync();

        var user = await _db.Users.FindAsync(userId);

        // ✅ QUAN TRỌNG: tên field phải khớp JS
        await Clients.Group(cid.ToString()).SendAsync("NewMessage", new
        {
            senderName = user!.FullName, // camelCase
            content = msg.Content,
            sentAt = msg.SentAt
        });
    }
}
