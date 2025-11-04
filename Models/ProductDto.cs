using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ProductDataAPI.Models
{
    public class ProductDto
    {
        [Required, MaxLength(100)]
        public string ProductName { get; set; } = "";
        [MaxLength(4000)]
        public string? Description { get; set; }
        [Required, MaxLength(100)]
        public string ManufacturerName { get; set; } = "";
        [Required, MaxLength(100)]
        public string Category { get; set; } = "";
        [Required]
        public decimal Price { get; set; }
        
        public IFormFile? ImageFile { get; set; }
    }
}
