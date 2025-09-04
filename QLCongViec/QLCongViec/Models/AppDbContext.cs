using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLCongViec.Models
{
   
    public class AppDbContext : DbContext
    {
        public DbSet<Tag> Tags { get; set; }
        public DbSet<TaskItem> TaskItems { get; set; }
        public AppDbContext (DbContextOptions<AppDbContext> options) :base(options) { }


    }
}
