using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using THLTW.Models;
using THLTW.Models; // Thay thế bằng namespace thực tế của bạn
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public
   ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : base(options)
    {
    }
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }

    public DbSet<ProductImage> ProductImages { get; set; }
    // Các DbSet khác nếu cần
}