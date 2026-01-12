using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebChat.Data;
using WebChat.Helpers;
using WebChat.Models;

namespace WebChat.Controllers;

[ApiController]
[Route("api/conversations")]
[Authorize]
public class ConversationsController : ControllerBase
{
    private readonly AppDbContext _db;
    public ConversationsController(AppDbContext db) => _db = db;

    // Tạo chat 1–1
    [HttpPost("direct/{otherUserId:guid}")]
    public async Task<IActionResult> CreateDirect(Guid otherUserId)
    {
        var me = User.GetUserId();
        if (me == otherUserId) return BadRequest();

        // tìm hội thoại đã tồn tại
        var existed = await _db.Conversations
            .Where(c => c.Type == "Direct")
            .Where(c => _db.ConversationMembers.Count(m => m.ConversationId == c.Id) == 2)
            .Where(c =>
                _db.ConversationMembers.Any(m => m.ConversationId == c.Id && m.UserId == me) &&
                _db.ConversationMembers.Any(m => m.ConversationId == c.Id && m.UserId == otherUserId)
            )
            .Select(c => c.Id)
            .FirstOrDefaultAsync();

        if (existed != Guid.Empty)
            return Ok(new { conversationId = existed });

        var conv = new Conversation { Type = "Direct" };
        _db.Conversations.Add(conv);

        _db.ConversationMembers.AddRange(
            new ConversationMember { ConversationId = conv.Id, UserId = me },
            new ConversationMember { ConversationId = conv.Id, UserId = otherUserId }
        );

        await _db.SaveChangesAsync();
        return Ok(new { conversationId = conv.Id });
    }
}
