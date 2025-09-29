using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductManagementAPI.Models
{
    /// <summary>
    /// Collection model represents a collection within a brand
    /// Each collection belongs to a brand and can have multiple products
    /// </summary>
    public class Collection
    {
        /// <summary>
        /// Primary key - unique identifier for the collection
        /// </summary>
        [Key]
        public int ID { get; set; }

        /// <summary>
        /// Foreign key - references the brand this collection belongs to
        /// This is required - every collection must belong to a brand
        /// </summary>
        [Required]
        public int FIDBrand { get; set; }

        /// <summary>
        /// Collection code - short identifier for the collection (max 50 characters)
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// Collection description - full name or description of the collection (max 250 characters)
        /// </summary>
        [Required]
        [MaxLength(250)]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Navigation property - the brand this collection belongs to
        /// Many collections belong to one brand
        /// </summary>
        [ForeignKey("FIDBrand")]
        public virtual Brand Brand { get; set; } = null!;

        /// <summary>
        /// Navigation property - products that belong to this collection
        /// One collection can have many products
        /// </summary>
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
