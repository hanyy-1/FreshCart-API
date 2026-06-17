using FreshCart.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace FreshCart.API.Controllers
{
    [ApiController]
    [Route("api/v1/categories")]
    public class CategoriesController : ControllerBase
    {
        private readonly ProductService _productService;

        public CategoriesController(ProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _productService.GetCategoriesAsync();
            return Ok(new { results = categories.Count, data = categories });
        }
    }
}