using System.ComponentModel.DataAnnotations;

namespace ProductManagementAPI.Models
{
    /// <summary>
    /// File model represents a file in the system
    /// Files can be associated with products through the ProductFile junction table
    /// </summary>
    public class File
    {
        /// <summary>
        /// Primary key - unique identifier for the file
        /// </summary>
        [Key]
        public int ID { get; set; }

        /// <summary>
        /// File name - the name of the file (max 250 characters)
        /// </summary>
        [Required]
        [MaxLength(250)]
        public string FileName { get; set; } = string.Empty;

        /// <summary>
        /// Absolute path - the full path where the file is stored (max 250 characters)
        /// </summary>
        [Required]
        [MaxLength(250)]
        public string AbsolutePath { get; set; } = string.Empty;

        /// <summary>
        /// Navigation property - product files that reference this file
        /// One file can be associated with many products through ProductFile
        /// </summary>
        public virtual ICollection<ProductFile> ProductFiles { get; set; } = new List<ProductFile>();
    }
}
