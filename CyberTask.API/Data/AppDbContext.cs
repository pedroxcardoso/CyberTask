using CyberTask.API.Models;
using Microsoft.EntityFrameworkCore;

namespace CyberTask.API.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Board> Boards => Set<Board>();
    public DbSet<BoardUser> BoardUsers => Set<BoardUser>();
    public DbSet<Column> Columns => Set<Column>();
    public DbSet<Card> Cards => Set<Card>();
    public DbSet<Sprint> Sprints => Set<Sprint>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<Attachment> Attachments => Set<Attachment>();
    public DbSet<BoardActivity> BoardActivities => Set<BoardActivity>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        // Soft delete filters
        mb.Entity<Board>().HasQueryFilter(b => b.DeletedAt == null);
        mb.Entity<Card>().HasQueryFilter(c => c.DeletedAt == null);
        mb.Entity<Comment>().HasQueryFilter(c => c.DeletedAt == null);

        // Unique email
        mb.Entity<User>().HasIndex(u => u.Email).IsUnique();

        // BoardUser composite unique
        mb.Entity<BoardUser>().HasIndex(bu => new { bu.BoardId, bu.UserId }).IsUnique();

        // Payload stored as nvarchar(max)
        mb.Entity<BoardActivity>().Property(a => a.Payload).HasColumnType("nvarchar(max)");

        // Enums as strings
        mb.Entity<BoardUser>().Property(bu => bu.Role).HasConversion<string>();
        mb.Entity<Card>().Property(c => c.Priority).HasConversion<string>();
        mb.Entity<Sprint>().Property(s => s.Status).HasConversion<string>();
        mb.Entity<BoardActivity>().Property(a => a.Type).HasConversion<string>();

        // Cascade delete: board → columns → cards
        mb.Entity<Column>().HasMany(c => c.Cards).WithOne(c => c.Column).OnDelete(DeleteBehavior.Cascade);
        mb.Entity<Board>().HasMany(b => b.Columns).WithOne(c => c.Board).OnDelete(DeleteBehavior.Cascade);

        // Avoid multiple cascade paths on Card
        mb.Entity<Card>().HasOne(c => c.Assignee).WithMany().HasForeignKey(c => c.AssigneeId).OnDelete(DeleteBehavior.SetNull);
        mb.Entity<Card>().HasOne(c => c.Sprint).WithMany(s => s.Cards).HasForeignKey(c => c.SprintId).OnDelete(DeleteBehavior.SetNull);
        mb.Entity<BoardActivity>().HasOne(a => a.Card).WithMany(c => c.Activities).HasForeignKey(a => a.CardId).OnDelete(DeleteBehavior.SetNull);

        // Restrict to avoid multiple cascade paths
        mb.Entity<Attachment>()
            .HasOne(a => a.UploadedBy)
            .WithMany()
            .HasForeignKey(a => a.UploadedById)
            .OnDelete(DeleteBehavior.Restrict);

        mb.Entity<Comment>()
            .HasOne(c => c.Author)
            .WithMany()
            .HasForeignKey(c => c.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        mb.Entity<BoardUser>()
            .HasOne(bu => bu.User)
            .WithMany(u => u.BoardUsers)
            .HasForeignKey(bu => bu.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        mb.Entity<Notification>()
            .HasOne(n => n.User)
            .WithMany(u => u.Notifications)
            .HasForeignKey(n => n.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
