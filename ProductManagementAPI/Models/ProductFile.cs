using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductManagementAPI.Models
{
    /// <summary>
    /// ProductFile model represents the junction table between Product and File
    /// This allows many-to-many relationship: one product can have many files, one file can belong to many products
    /// </summary>
    public class ProductFile
    {
        /// <summary>
        /// Primary key - unique identifier for the product-file relationship
        /// </summary>
        [Key]
        public int ID { get; set; }

        /// <summary>
        /// Foreign key - references the product
        /// This is required - every ProductFile must reference a product
        /// </summary>
        [Required]
        public int FIDProduct { get; set; }

        /// <summary>
        /// Foreign key - references the file
        /// This is required - every ProductFile must reference a file
        /// </summary>
        [Required]
        public int FIDFile { get; set; }

        /// <summary>
        /// Navigation property - the product this relationship belongs to
        /// Many ProductFiles can belong to one product
        /// </summary>
        [ForeignKey("FIDProduct")]
        public virtual Product Product { get; set; } = null!;

        /// <summary>
        /// Navigation property - the file this relationship belongs to
        /// Many ProductFiles can belong to one file
        /// </summary>
        [ForeignKey("FIDFile")]
        public virtual File File { get; set; } = null!;
    }
}
