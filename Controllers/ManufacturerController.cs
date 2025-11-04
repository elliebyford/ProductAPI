using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using ProductDataAPI.Models;
using ProductDataAPI.Services;


namespace ProductDataAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class ManufacturerController : ControllerBase
    {
        private readonly ApplicationDbContext context;
        private readonly IWebHostEnvironment env;

        public ManufacturerController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            this.context = context;
            this.env = env;

        }

        [HttpGet]
        public IActionResult GetManufacturers()
        {
            var manufacturers = context.Manufacturer.ToList();
            return Ok(manufacturers);
        }

        // Get Manufacturer by ID
        [HttpGet("{id}")]
        public IActionResult GetManufacturer(int id)
        {
            var manufacturer = context.Manufacturer.Find(id);
            var product = context.Products.Find(id);

            if (manufacturer == null)
            {
                return NotFound();
            }
            return Ok(manufacturer);
     
        }

        // Create a new Manufacturer
        [HttpPost]
        public IActionResult CreateManufacturer([FromForm] ManufacturerDto manufacturerDto)
        {

            // saves the manufacturer in the database
            Manufacturer manufacturer = new Manufacturer()
            {
                ManufacturerName = manufacturerDto.ManufacturerName,

            };
            context.Manufacturer.Add(manufacturer);
            context.SaveChanges();

            return Ok(manufacturer);
        }
    }
    }
