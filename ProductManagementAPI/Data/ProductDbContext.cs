using Microsoft.EntityFrameworkCore;
using ProductManagementAPI.Models;

namespace ProductManagementAPI.Data
{
    /// <summary>
    /// DbContext class that represents the database context for the Product Management system
    /// This class manages the connection to the database and defines the tables
    /// </summary>
    public class ProductDbContext : DbContext
    {
        /// <summary>
        /// Constructor that takes DbContextOptions
        /// This allows us to configure the database connection from outside this class
        /// </summary>
        /// <param name="options">Database configuration options</param>
        public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// DbSet for Brand table - represents all brands in the database
        /// This allows us to query, insert, update, and delete brands
        /// </summary>
        public DbSet<Brand> Brands { get; set; }

        /// <summary>
        /// DbSet for Collection table - represents all collections in the database
        /// This allows us to query, insert, update, and delete collections
        /// </summary>
        public DbSet<Collection> Collections { get; set; }

        /// <summary>
        /// DbSet for Product table - represents all products in the database
        /// This allows us to query, insert, update, and delete products
        /// </summary>
        public DbSet<Product> Products { get; set; }

        /// <summary>
        /// DbSet for File table - represents all files in the database
        /// This allows us to query, insert, update, and delete files
        /// </summary>
        public DbSet<Models.File> Files { get; set; }

        /// <summary>
        /// DbSet for ProductFile table - represents the junction table between products and files
        /// This allows us to query, insert, update, and delete product-file relationships
        /// </summary>
        public DbSet<ProductFile> ProductFiles { get; set; }

        /// <summary>
        /// OnModelCreating method - called when Entity Framework is creating the database model
        /// Here we can configure relationships, constraints, and other database-specific settings
        /// </summary>
        /// <param name="modelBuilder">Builder used to configure the model</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure the Brand entity
            modelBuilder.Entity<Brand>(entity =>
            {
                // Set the table name
                entity.ToTable("Brand");
                
                // Configure the primary key
                entity.HasKey(e => e.ID);
                
                // Make Code field required and set max length
                entity.Property(e => e.Code)
                    .IsRequired()
                    .HasMaxLength(50);
                
                // Make Description field required and set max length
                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250);
            });

            // Configure the Collection entity
            modelBuilder.Entity<Collection>(entity =>
            {
                // Set the table name
                entity.ToTable("Collection");
                
                // Configure the primary key
                entity.HasKey(e => e.ID);
                
                // Make FIDBrand field required
                entity.Property(e => e.FIDBrand)
                    .IsRequired();
                
                // Make Code field required and set max length
                entity.Property(e => e.Code)
                    .IsRequired()
                    .HasMaxLength(50);
                
                // Make Description field required and set max length
                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250);
                
                // Configure the relationship with Brand
                entity.HasOne(d => d.Brand)
                    .WithMany(p => p.Collections)
                    .HasForeignKey(d => d.FIDBrand)
                    .OnDelete(DeleteBehavior.Cascade); // If brand is deleted, delete all its collections
            });

            // Configure the Product entity
            modelBuilder.Entity<Product>(entity =>
            {
                // Set the table name
                entity.ToTable("Product");
                
                // Configure the primary key
                entity.HasKey(e => e.ID);
                
                // Make Code field required and set max length
                entity.Property(e => e.Code)
                    .IsRequired()
                    .HasMaxLength(50);
                
                // Make Description field required and set max length
                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250);
                
                // Set max length for ExtendedDescription
                entity.Property(e => e.ExtendedDescription)
                    .HasMaxLength(250);
                
                // Configure the relationship with Brand (optional)
                entity.HasOne(d => d.Brand)
                    .WithMany(p => p.Products)
                    .HasForeignKey(d => d.FIDBrand)
                    .OnDelete(DeleteBehavior.SetNull); // If brand is deleted, set FIDBrand to null
                
                // Configure the relationship with Collection (optional)
                entity.HasOne(d => d.Collection)
                    .WithMany(p => p.Products)
                    .HasForeignKey(d => d.FIDCollection)
                    .OnDelete(DeleteBehavior.SetNull); // If collection is deleted, set FIDCollection to null
            });

            // Configure the File entity
            modelBuilder.Entity<Models.File>(entity =>
            {
                // Set the table name
                entity.ToTable("File");
                
                // Configure the primary key
                entity.HasKey(e => e.ID);
                
                // Make FileName field required and set max length
                entity.Property(e => e.FileName)
                    .IsRequired()
                    .HasMaxLength(250);
                
                // Make AbsolutePath field required and set max length
                entity.Property(e => e.AbsolutePath)
                    .IsRequired()
                    .HasMaxLength(250);
            });

            // Configure the ProductFile junction table
            modelBuilder.Entity<ProductFile>(entity =>
            {
                // Set the table name
                entity.ToTable("ProductFile");
                
                // Configure the primary key
                entity.HasKey(e => e.ID);
                
                // Make FIDProduct field required
                entity.Property(e => e.FIDProduct)
                    .IsRequired();
                
                // Make FIDFile field required
                entity.Property(e => e.FIDFile)
                    .IsRequired();
                
                // Configure the relationship with Product
                entity.HasOne(d => d.Product)
                    .WithMany(p => p.ProductFiles)
                    .HasForeignKey(d => d.FIDProduct)
                    .OnDelete(DeleteBehavior.Cascade); // If product is deleted, delete all its file relationships
                
                // Configure the relationship with File
                entity.HasOne(d => d.File)
                    .WithMany(p => p.ProductFiles)
                    .HasForeignKey(d => d.FIDFile)
                    .OnDelete(DeleteBehavior.Cascade); // If file is deleted, delete all its product relationships
            });

            // Call the base method to ensure all configurations are applied
            base.OnModelCreating(modelBuilder);
        }
    }
}
