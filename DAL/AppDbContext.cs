using AdminTaskk.Models;
using Microsoft.EntityFrameworkCore;

namespace AdminTaskk.DAL
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Project> Projects { get; set; }
    }
}
