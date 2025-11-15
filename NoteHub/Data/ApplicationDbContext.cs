using Microsoft.EntityFrameworkCore;
using NoteHub.Models;

namespace NoteHub.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Note> Notes => Set<Note>();
    }
}
