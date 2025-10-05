using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public class ProductCatalogDbContext : DbContext
    {
        public ProductCatalogDbContext(DbContextOptions<ProductCatalogDbContext> options)
            : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>()
                .HasKey(p => p._id);  // Explicitly mark as PK

            modelBuilder.Entity<Category>()
                .HasKey(c => c._id);  // Explicitly mark as PK
            // Configure many-to-many relationship between Product and Category
            modelBuilder.Entity<Product>()
                .HasMany(p => p.Categories)
                .WithMany()
                .UsingEntity(j => j.ToTable("ProductCategories")); // optional join table name

            modelBuilder.Entity<Product>().Property(p => p._id).ValueGeneratedOnAdd();//esi nra hamara vor auto-increment ani Id-nery.
            modelBuilder.Entity<Category>().Property(c => c._id).ValueGeneratedOnAdd();//Without explicitly telling EF Core that the Id should be ValueGeneratedOnAdd(), EF Core might not know that the database should auto-generate the ID.

        }
    }
}
