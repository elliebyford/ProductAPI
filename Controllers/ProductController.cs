using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using ProductDataAPI.Models;
using ProductDataAPI.Services;


namespace ProductDataAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ApplicationDbContext context;
        private readonly IWebHostEnvironment env;
        private readonly List<string> listCategories = new List<string>()
        {
            "Technology", "Books", "Home", "Pets", "DIY"
        };
        public ProductController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            this.context = context;
            this.env = env;

        }

        // Retrieves list of categories
        [HttpGet("categories")]
        public IActionResult GetCategories()
        {
            return Ok(listCategories);
        }


        [HttpGet]
        public IActionResult GetProducts()
        {
            var products = context.Products.ToList();
            return Ok(products);
        }

        // Get Product by ID
        [HttpGet("{id}")]
        public IActionResult GetProduct(int id)
        {
            var product = context.Products.Find(id);

            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }

        // Create a new Product
        [HttpPost]
        public IActionResult CreateProduct([FromForm] ProductDto productDto)
        {
            if (!listCategories.Contains(productDto.Category))
            {
                ModelState.AddModelError("Category", "Please select a valid category");
                return BadRequest(ModelState);
            }
            if (productDto.ImageFile == null)
            {
                ModelState.AddModelError("ImageFile", "The Image file is required");
                return BadRequest(ModelState);
            }


            // saves the image on the server
            string imageFileName = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            imageFileName += Path.GetExtension(productDto.ImageFile.FileName);

            string imagesFolder = env.WebRootPath + "/images/products/";

            using (var stream = System.IO.File.Create(imagesFolder + imageFileName))
            {
                productDto.ImageFile.CopyTo(stream);
            }

            // saves the product in the database
            Product product = new Product()
            {
                ProductName = productDto.ProductName,
                Description = productDto.Description ?? "",
                ManufacturerName = productDto.ManufacturerName,
                Category = productDto.Category,
                Price = productDto.Price,
                ImageFileName = imageFileName

            };

            context.Products.Add(product);
            context.SaveChanges();

                return Ok(product);

        }

        // Update a product
        [HttpPut("{id}")]
        public IActionResult UpdateProduct(int id, [FromForm] ProductDto productDto)
        {
            if (!listCategories.Contains(productDto.Category))
            {
                ModelState.AddModelError("Category", "Please select a valid category");
                return BadRequest(ModelState);
            }

            var product = context.Products.Find(id);

            if(product == null)
            {
                return NotFound();
            }

            string imageFileName = product.ImageFileName;
            if (productDto.ImageFile != null)
            {
                // if a new image is found, saves the image on the server
                imageFileName = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                imageFileName += Path.GetExtension(productDto.ImageFile.FileName);

                string imagesFolder = env.WebRootPath + "/images/products/";
                using (var stream = System.IO.File.Create(imagesFolder + imageFileName))
                {
                    productDto.ImageFile.CopyTo(stream);
                }

                // deletes the old image
                System.IO.File.Delete(imagesFolder + product.ImageFileName);
            }

            // update the product in the database
            product.ProductName = productDto.ProductName;
            product.Description = productDto.Description ?? "";
            product.ManufacturerName = productDto.ManufacturerName;
            product.Category = productDto.Category;
            product.Price = productDto.Price;
            product.ImageFileName = imageFileName;

            context.SaveChanges();

            return Ok(product);
        }

        // Delete a product
        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var product = context.Products.Find(id);

            if (product == null)
            {
                return NotFound();
            }
            // deletes the image on the server
            string imagesFolder = env.WebRootPath + "/images/products";
            System.IO.File.Delete(imagesFolder + product.ImageFileName);

            // deletes the product from the database
            context.Products.Remove(product);
            context.SaveChanges();

            return Ok();
        }
    }
}
