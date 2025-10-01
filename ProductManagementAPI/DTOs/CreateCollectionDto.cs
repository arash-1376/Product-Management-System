using System.ComponentModel.DataAnnotations;

namespace ProductManagementAPI.DTOs
{
    public class CreateCollectionDto
    {
        [Required]
        [MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [MaxLength(250)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public int FIDBrand { get; set; }
    }
}

