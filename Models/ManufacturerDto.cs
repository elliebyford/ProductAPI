using System.ComponentModel.DataAnnotations;

namespace ProductDataAPI.Models
{
    public class ManufacturerDto
    {
        [Required, MaxLength(100)]
        public string ManufacturerName { get; set; } = "";
    }
}
