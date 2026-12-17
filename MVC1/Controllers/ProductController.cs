using Microsoft.AspNetCore.Mvc;
using MVC1.Models;
namespace MVC1.Controllers
{
    // [Route("shop")]
    public class ProductController : Controller
    {
        public IActionResult Search([FromQuery] int id, [FromQuery(Name = "id2")] int anotherId)
        {
            return Json(new { id, anotherId });//url: https://localhost:7244/Product/Search?id=1&anotherId=2
        }
        public string GetString()
        {
            return "Hello from ProductController";//url: https://localhost:7244/Product/GetString
        }
        public JsonResult GetProducts()
        {
            return Json(new Product[]//url: https://localhost:7244/Product/GetProducts 
                {
                    new Product() { Id = 1, Name = "Rice", Price = 10 },
                    new Product() { Id = 2, Name = "Wheat", Price = 20 },
                    new Product() { Id = 3, Name = "Barley", Price = 30 }
                });
        }
        [HttpGet("getbyid/{id:int}")]//url: https://localhost:7244/shop/getbyid/1
        public IActionResult GetProductById(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }
            else if (id > 7)
            {
                return NotFound();
            }
            else
            {
                return Ok(new Product() { Id = id, Name = "Product", Price = 10 });
            }
            //attribute routing overrides conventional routing, so this action will be accessible via the specified route.
        }
    }
}
