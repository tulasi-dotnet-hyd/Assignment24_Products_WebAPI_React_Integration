using Microsoft.EntityFrameworkCore;

namespace Products_WebAPI_React_Integration.Models
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions options):base(options) { }
        public DbSet<Product> Products { get; set; } 
    }
}
