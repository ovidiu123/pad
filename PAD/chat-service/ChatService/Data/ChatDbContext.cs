using Microsoft.EntityFrameworkCore;
using ChatService.Models;

namespace ChatService.Data
{
    public class ChatDbContext : DbContext
    {
        public ChatDbContext(DbContextOptions<ChatDbContext> options) : base(options) {}

        public DbSet<ChatRoom> Rooms { get; set; }
        public DbSet<ChatMessage> Messages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ChatRoom>()
                .HasKey(r => r.Id);

            modelBuilder.Entity<ChatRoom>()
                .Property(r => r.Name)
                .IsRequired()
                .HasMaxLength(120);

            modelBuilder.Entity<ChatMessage>()
                .HasKey(m => m.Id);

            modelBuilder.Entity<ChatMessage>()
                .Property(m => m.Sender)
                .IsRequired()
                .HasMaxLength(120);

            modelBuilder.Entity<ChatMessage>()
                .Property(m => m.Recipient)
                .HasMaxLength(120);

            modelBuilder.Entity<ChatMessage>()
                .Property(m => m.Text)
                .IsRequired()
                .HasMaxLength(2000);

            modelBuilder.Entity<ChatMessage>()
                .Property(m => m.MessageType)
                .HasMaxLength(32);

            modelBuilder.Entity<ChatMessage>()
                .HasOne(m => m.Room)
                .WithMany(r => r.Messages)
                .HasForeignKey(m => m.RoomId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
