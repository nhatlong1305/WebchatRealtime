using Microsoft.EntityFrameworkCore;
using WebChat.Models;

namespace WebChat.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Conversation> Conversations => Set<Conversation>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<ConversationMember> ConversationMembers => Set<ConversationMember>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<ConversationMember>()
            .HasKey(x => new { x.ConversationId, x.UserId });

        base.OnModelCreating(modelBuilder);
    }
}
