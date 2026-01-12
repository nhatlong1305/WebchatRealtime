namespace WebChat.Models;

public class Conversation
{
    public Guid Id { get; set; } = Guid.NewGuid();

    // "Direct" trước, "Group" làm sau
    public string Type { get; set; } = "Direct";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
