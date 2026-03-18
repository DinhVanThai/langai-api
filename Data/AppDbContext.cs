using LangAI.Models;
using Microsoft.EntityFrameworkCore;
namespace LangAI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<ChatMessage> ChatMessages { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ChatMessage>()
                .HasIndex(x => x.SessionId);
        }
        public DbSet<UserMemory> UserMemories { get; set; }
    }
}