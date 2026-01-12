using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebChat.Data;


[Authorize]
[ApiController]
[Route("api/conversations/{conversationId}/messages")]
public class MessagesController : ControllerBase
{
    private readonly AppDbContext _db;
    public MessagesController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetMessages(
        Guid conversationId,
        [FromQuery] int take = 50)
    {
        var userId = Guid.Parse(User.FindFirst("sub")!.Value);

        var isMember = await _db.ConversationMembers
            .AnyAsync(x => x.ConversationId == conversationId && x.UserId == userId);

        if (!isMember)
            return Forbid();

        var messages = await (
            from m in _db.Messages
            join u in _db.Users on m.SenderId equals u.Id
            where m.ConversationId == conversationId
            orderby m.SentAt
            select new
            {
                senderId = m.SenderId,
                senderName = u.FullName,
                content = m.Content,
                sentAt = m.SentAt
            }
        ).Take(take).ToListAsync();

        return Ok(messages);
    }
}
