using APIAnnons.Models;
using Microsoft.EntityFrameworkCore;

namespace APIAnnons.Data;

public class AdsDbContext(DbContextOptions<AdsDbContext> options) : DbContext(options)
{
    public DbSet<Ad> Ads => Set<Ad>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ad>().Property(ad => ad.Price).HasPrecision(18, 2);
    }
}
