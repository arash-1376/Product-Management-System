using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductManagementAPI.Models
{
    /// <summary>
    /// Product model represents a product in the system
    /// Each product can belong to a brand and/or collection, and can have multiple files
    /// </summary>
    public class Product
    {
        /// <summary>
        /// Primary key - unique identifier for the product
        /// </summary>
        [Key]
        public int ID { get; set; }

        /// <summary>
        /// Product code - short identifier for the product (max 50 characters)
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// Product description - basic description of the product (max 250 characters)
        /// </summary>
        [Required]
        [MaxLength(250)]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Extended description - detailed description of the product (max 250 characters)
        /// This field is optional (nullable)
        /// </summary>
        [MaxLength(250)]
        public string? ExtendedDescription { get; set; }

        /// <summary>
        /// Timestamp for when the product was inserted/created
        /// This is automatically set by the database
        /// </summary>
        public DateTime TSINS { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Foreign key - references the brand this product belongs to
        /// This is optional - a product may not belong to a specific brand
        /// </summary>
        public int? FIDBrand { get; set; }

        /// <summary>
        /// Foreign key - references the collection this product belongs to
        /// This is optional - a product may not belong to a specific collection
        /// </summary>
        public int? FIDCollection { get; set; }

        /// <summary>
        /// Navigation property - the brand this product belongs to
        /// Many products can belong to one brand
        /// </summary>
        [ForeignKey("FIDBrand")]
        public virtual Brand? Brand { get; set; }

        /// <summary>
        /// Navigation property - the collection this product belongs to
        /// Many products can belong to one collection
        /// </summary>
        [ForeignKey("FIDCollection")]
        public virtual Collection? Collection { get; set; }

        /// <summary>
        /// Navigation property - product files associated with this product
        /// One product can have many files through ProductFile
        /// </summary>
        public virtual ICollection<ProductFile> ProductFiles { get; set; } = new List<ProductFile>();
    }
}
