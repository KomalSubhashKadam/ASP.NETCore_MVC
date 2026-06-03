using Microsoft.EntityFrameworkCore;
using MVCWebApp.Models;

namespace MVCWebApp.Data
{
    //initialization using constructor
    //public class AppDbContext:DbContext
    //{
    //    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { } 
    //}

    public class AppDbContext(DbContextOptions<AppDbContext> options):DbContext(options)
    {
        public DbSet<User> MVC_Users { get; set; }

    }
}
