using FreshCart.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace FreshCart.API.Controllers
{
    [ApiController]
    [Route("api/v1/brands")]
    public class BrandsController : ControllerBase
    {
        private readonly ProductService _productService;

        public BrandsController(ProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var brands = await _productService.GetBrandsAsync();
            return Ok(new { results = brands.Count, data = brands });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var brand = await _productService.GetBrandByIdAsync(id);
            if (brand == null)
                return NotFound(new { message = "Brand not found" });

            return Ok(new { data = brand });
        }
    }
}
