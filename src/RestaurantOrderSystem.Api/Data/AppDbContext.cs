using Microsoft.EntityFrameworkCore;
using RestaurantOrderSystem.Api.Domain;

namespace RestaurantOrderSystem.Api.Data;

// The gateway between your C# classes and the database tables
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<RestaurantTable> Tables => Set<RestaurantTable>();
    public DbSet<MenuCategory> MenuCategories => Set<MenuCategory>();
    public DbSet<MenuItem> MenuItems => Set<MenuItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Bill> Bills => Set<Bill>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(u => u.UserName).IsUnique();                       // no duplicate usernames
            e.Property(u => u.UserName).HasMaxLength(50);
            e.Property(u => u.Role).HasConversion<string>().HasMaxLength(20);   // store "Waiter", not 1
        });

        modelBuilder.Entity<RestaurantTable>(e =>
        {
            e.HasIndex(t => t.Number).IsUnique();                         // table numbers are unique
        });

        modelBuilder.Entity<MenuCategory>(e =>
        {
            e.Property(c => c.Name).HasMaxLength(100);
            e.HasIndex(c => c.Name).IsUnique();
        });

        modelBuilder.Entity<MenuItem>(e =>
        {
            e.Property(m => m.Name).HasMaxLength(100);
            e.Property(m => m.Price).HasPrecision(10, 2);                 // money: up to 10 digits, 2 decimals
            e.HasOne(m => m.Category).WithMany(c => c.Items)
                .HasForeignKey(m => m.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);                       // can't delete a category that has items
        });

        modelBuilder.Entity<Order>(e =>
        {
            e.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);
            e.HasOne(o => o.Table).WithMany().HasForeignKey(o => o.TableId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(o => o.Waiter).WithMany().HasForeignKey(o => o.WaiterId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OrderItem>(e =>
        {
            e.Property(i => i.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(i => i.UnitPrice).HasPrecision(10, 2);
            e.Property(i => i.Note).HasMaxLength(200);
            e.HasOne(i => i.Order).WithMany(o => o.Items)
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);                        // deleting an order deletes its lines
            e.HasOne(i => i.MenuItem).WithMany()
                .HasForeignKey(i => i.MenuItemId)
                .OnDelete(DeleteBehavior.Restrict);                       // can't delete a menu item that was ordered
        });

        modelBuilder.Entity<Bill>(e =>
        {
            e.Property(b => b.TotalAmount).HasPrecision(10, 2);
            e.Property(b => b.PaymentMethod).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(b => b.OrderId).IsUnique();                        // one bill per order
            e.HasOne(b => b.Order).WithOne(o => o.Bill)
                .HasForeignKey<Bill>(b => b.OrderId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(b => b.Cashier).WithMany().HasForeignKey(b => b.CashierId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}