using Microsoft.EntityFrameworkCore;
using BackEnd.Models; // <-- Tự động dùng tên project "BackEnd"

namespace BackEnd.Data // <-- Tự động dùng tên project "BackEnd"
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
    }
}