using System.ComponentModel.DataAnnotations;

namespace ProductDataAPI.Models
{
    public class Manufacturer
    {
        public int Id { get; set; }
        [MaxLength(100)]
        public string ManufacturerName { get; set; } = "";

    }
}
