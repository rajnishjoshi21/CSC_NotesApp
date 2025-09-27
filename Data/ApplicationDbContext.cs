using Microsoft.EntityFrameworkCore;
using CSC_Notes_App.Models;

namespace CSC_Notes_App.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Note> Notes { get; set; } = null!;
    }
}
