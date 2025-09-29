using System.ComponentModel.DataAnnotations;

namespace ProductManagementAPI.Models
{
    /// <summary>
    /// Brand model represents a brand in the system
    /// Each brand can have multiple collections and products
    /// </summary>
    public class Brand
    {
        /// <summary>
        /// Primary key - unique identifier for the brand
        /// </summary>
        [Key]
        public int ID { get; set; }

        /// <summary>
        /// Brand code - short identifier for the brand (max 50 characters)
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// Brand description - full name or description of the brand (max 250 characters)
        /// </summary>
        [Required]
        [MaxLength(250)]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Navigation property - collections that belong to this brand
        /// One brand can have many collections
        /// </summary>
        public virtual ICollection<Collection> Collections { get; set; } = new List<Collection>();

        /// <summary>
        /// Navigation property - products that belong to this brand
        /// One brand can have many products
        /// </summary>
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
