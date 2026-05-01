using AntChat.Models;
using Microsoft.EntityFrameworkCore;

namespace AntChat.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Message> Messages { get; set; } = null!;
        public DbSet<ChatSession> ChatSessions { get; set; } = null!;
    }
}
