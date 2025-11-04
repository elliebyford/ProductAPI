using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace ProductDataAPI.Models
{
    public class Product
    {
        public int Id { get; set; }
        [MaxLength(100)]
        public string ProductName { get; set; } = "";
        [MaxLength(4000)]
        public string? Description { get; set; } = "";
        [MaxLength(100)]
        public string ManufacturerName { get; set; } = "";
        [MaxLength(100)]
        public string Category { get; set; } = "";
        [Precision(16, 2)]
        public decimal Price { get; set; }
        [MaxLength(100)]
        public string ImageFileName { get; set; } = "";
    }
}
