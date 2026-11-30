using BarAPI.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BarAPI.Data;

public class BarDbContext : IdentityDbContext<ApplicationUser>
{
    public BarDbContext(DbContextOptions<BarDbContext> options)
        : base(options)
    {
    }

    public DbSet<Producto> Productos { get; set; }

    public DbSet<CambioStock> CambiosStock { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<CambioStock>()
            .HasOne(c => c.Producto)
            .WithMany()
            .HasForeignKey(c => c.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}