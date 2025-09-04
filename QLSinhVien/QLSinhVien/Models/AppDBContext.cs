using Microsoft.EntityFrameworkCore;

namespace QLSinhVien.Models
{
    public class AppDBContext : DbContext
    {

        public DbSet<Class> Classes { get; set; }
        public DbSet<Student> Students { get; set; }

        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
            //Add-Migration Name
            //Remove-Migration
            //Update-Database
            //CRUD
        }

    }

}
