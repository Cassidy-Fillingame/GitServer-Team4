using Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(b =>
        {
            b.HasKey(u => u.UserId);
            b.Property(u => u.Name).IsRequired().HasMaxLength(200);
            // Stored as text so the DB is readable and survives enum reordering
            b.Property(u => u.Role).HasConversion<string>().HasMaxLength(20);
        });
    }
}
