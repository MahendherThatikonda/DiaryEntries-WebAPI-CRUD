using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace PracticeWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        // Shared in-memory data
        private static List<Product> products = new List<Product>
        {

            new Product { Id = 1, Name = "A", Price = 10 },
            new Product { Id = 2, Name = "B", Price = 20 },
            new Product { Id = 3, Name = "C", Price = 30 },
            new Product { Id = 4, Name = "D", Price = 40 },
            new Product { Id = 5, Name = "E", Price = 50 },
            new Product { Id = 6, Name = "F", Price = 60 }
        };

        [HttpPost]
        public IActionResult Write()
        {
            Product product = new Product
            {
                Id = 1,
                Name = "Mahi",
                Price = 15.4f
            };

            products.Add(product);
            return Ok(products);
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Welcome to the Products API!");
        }

        [HttpGet("All")]
        public IActionResult Get(int page=1,int pageSize=3)
        {
             var pagedProducts = products
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
             .ToList();

            return Ok(pagedProducts);
 //           return Ok(product);
        }
        
        [HttpPut]
        public IActionResult Update(Product product)
        {
            var existing = products.FirstOrDefault(x => x.Id == product.Id);

            if (existing == null)
            {
                return NotFound("The row not found");
            }

            existing.Name = product.Name;
            existing.Price = product.Price;

            return Ok(new
            {
                message = "Product updated successfully",
                product = existing
            });
        }

        [HttpDelete]
        public IActionResult Delete(Product product)
        {
            var existing = products.FirstOrDefault(x => x.Id == product.Id);

            products.Remove(existing);

            return Ok(new
            {
                message = "Product deleted successfully",
                product = existing
            });        }
    }
}
