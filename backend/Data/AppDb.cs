using ImperialGems.Api.Auth;
using ImperialGems.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace ImperialGems.Api.Data
{
    public class AppDb : DbContext
    {
        public AppDb(DbContextOptions<AppDb> options) : base(options) { }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<AppUser> Users => Set<AppUser>();
        public DbSet<CartItem> CartItems => Set<CartItem>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();

        protected override void OnModelCreating(ModelBuilder mb)
        {
            mb.Entity<AppUser>().HasIndex(u => u.Login).IsUnique();

            mb.Entity<Product>().HasIndex(p => p.Sku).IsUnique();
            mb.Entity<Product>().HasIndex(p => new { p.Category, p.Metal, p.Gemstone });

            mb.Entity<CartItem>().HasIndex(c => new { c.UserId, c.ProductId }).IsUnique();
            mb.Entity<Order>().HasMany(o => o.Items).WithOne(i => i.Order!).HasForeignKey(i => i.OrderId);
        }
    }

    public static class DbSeeder
    {
        public static async Task SeedAsync(AppDb db, ILogger logger, string envName)
        {
            if (await db.Users.AnyAsync())
            {
                logger.LogInformation("Seed: Users already exist, skipping admin seed");
                return;
            }

            var envPassword = Environment.GetEnvironmentVariable("ADMIN_PASSWORD");
            string? finalPassword = null;

            if (!string.IsNullOrWhiteSpace(envPassword))
            {
                finalPassword = envPassword;
                logger.LogInformation("Seed: Using ADMIN_PASSWORD from environment for admin user.");
            }
            else if (string.Equals(envName, "Development", StringComparison.OrdinalIgnoreCase))
            {
                finalPassword = "admin";
                logger.LogWarning("Seed: Using default admin/admin in Development environment ONLY.");
            }
            else
            {
                logger.LogWarning("Seed: No ADMIN_PASSWORD provided and not Development. Admin user will NOT be created.");
            }

            if (finalPassword != null)
            {
                var adminUser = new AppUser
                {
                    Login = "admin",
                    PasswordHash = PasswordHasher.Hash(finalPassword),
                    Role = "admin"
                };

                db.Users.Add(adminUser);
                await db.SaveChangesAsync();

                logger.LogInformation("Seed: Admin user 'admin' created.");
            }
        }
    }

}