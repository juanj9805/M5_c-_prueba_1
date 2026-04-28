using Microsoft.EntityFrameworkCore;
using test.Models;

namespace test.Data;

public class MysqlDbContext : DbContext
{
    public MysqlDbContext(DbContextOptions<MysqlDbContext> options) : base(options)
    {
    }
    
    public DbSet<User> users { get; set; }
    public DbSet<Booking> bookings { get; set; }
    public DbSet<SportSpace> sportSpaces { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(user =>
        {
            user.Property(u => u.Name).IsRequired();
            
            user.Property(u => u.Document).IsRequired();
            user.HasIndex(u => u.Document).IsUnique();
            
            user.Property(u => u.Email).IsRequired();
            user.HasIndex(u => u.Email).IsUnique();

            user.HasMany(u => u.Bookings).WithOne(b => b.User).HasForeignKey(b => b.UserId).OnDelete(DeleteBehavior.Cascade);
        });
        
        modelBuilder.Entity<Booking>(booking =>
        {
            booking.Property(b => b.UserId).IsRequired();
            booking.Property(b => b.SportSpaceId).IsRequired();
            booking.Property(b => b.DateStart).IsRequired();
            booking.Property(b => b.DateEnd).IsRequired();
        });
        
        modelBuilder.Entity<SportSpace>(sportSpaces =>
        {
            sportSpaces.Property(sp => sp.Name).IsRequired();
            sportSpaces.HasIndex(sp => sp.Name).IsUnique();
            
            sportSpaces.Property(sp => sp.TypeSport).IsRequired();
            sportSpaces.Property(sp => sp.Capacity).IsRequired();
            
            sportSpaces.HasMany(ss => ss.Bookings).WithOne(b => b.SportSpace).HasForeignKey(b => b.SportSpaceId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}