using ChatApplication.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Security.Cryptography.X509Certificates;

namespace ChatApplication.Data
{
    //AppDbContext : Is a class that represents a database context — the main bridge between your C# code and your database when using Entity Framework Core.
    public class AppDbContext(DbContextOptions options) : DbContext(options)
    {
        public DbSet<AppUser> Users { get; set; }

    }
}
