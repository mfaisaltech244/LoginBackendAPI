using Microsoft.EntityFrameworkCore;
using LoginBeckend.Models;
namespace LoginBeckend.Data
{
    public class AppDbContextSqlite:DbContext
    {
        public AppDbContextSqlite(DbContextOptions<AppDbContextSqlite> options) : base(options) { }
        public DbSet<Book> Books { get; set; }
    }
}
