using LocalBazar.Entities;
using Microsoft.EntityFrameworkCore;


namespace LocalBazar.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductCategory> ProductCategories { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<District> Districts { get; set; }
        public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }
        public DbSet<Order>Orders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // seed product categories
            modelBuilder.Entity<ProductCategory>().HasData(
                new ProductCategory { Id = 1, Name = "Groceries & Food" },
                new ProductCategory { Id = 2, Name = "Electronics & Gadgets" },
                new ProductCategory { Id = 3, Name = "Clothing & Apparel" },
                new ProductCategory { Id = 4, Name = "Home & Living" },
                new ProductCategory { Id = 5, Name = "Health & Beauty" },
                new ProductCategory { Id = 6, Name = "Sports & Outdoors" },
                new ProductCategory { Id = 7, Name = "Toys & Games" },
                new ProductCategory { Id = 8, Name = "Automotive & Tools" },
                new ProductCategory { Id = 9, Name = "Books & Media" },
                new ProductCategory { Id = 10, Name = "Miscellaneous" }
            );
                

                // Countries + District seeding handled by DbInitializer
        }
    }
}