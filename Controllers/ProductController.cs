using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtApiDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // 🔐 Protected API
    public class ProductController : ControllerBase
    {
        static List<string> products = new List<string>
        {
            "Laptop", "Mobile"
        };

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(products);
        }

        [HttpPost]
        public IActionResult Post(string product)
        {
            products.Add(product);
            return Ok(products);
        }

        [HttpPut]
        public IActionResult Put(int index, string product)
        {
            if (index < products.Count)
            {
                products[index] = product;
                return Ok(products);
            }
            return NotFound();
        }

        [HttpDelete]
        public IActionResult Delete(int index)
        {
            if (index < products.Count)
            {
                products.RemoveAt(index);
                return Ok(products);
            }
            return NotFound();
        }
    }
}