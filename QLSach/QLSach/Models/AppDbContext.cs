using Microsoft.EntityFrameworkCore;

namespace QLSach.Models
{
    public class AppDbContext : DbContext
    {

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public object Product { get; internal set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            //Add-Migration Name
            //Remove-Migration
            //Update-Database
            //CRUD
        }
    }
    }
