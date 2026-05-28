using Microsoft.AspNetCore.Mvc;
using SupermarketDebtAPI.DTOs;
using SupermarketDebtAPI.ViewModels;
using SupermarketDebtAPI.Service;

namespace SupermarketDebtAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly ProductService _productService;

        public ProductController(ProductService productService)
        {
            _productService = productService;
        }

        // GET: api/product
        [HttpGet]
        public ActionResult<IEnumerable<ProductViewModel>> GetAll()
        {
            var products = _productService.GetAllProducts();
            return Ok(products);
        }

        // GET: api/product/{id}
        [HttpGet("{id}")]
        public ActionResult<ProductViewModel> GetById(int id)
        {
            var product = _productService.GetProductById(id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        // POST: api/product
        [HttpPost]
        public ActionResult<ProductViewModel> Create(ProductDto dto)
        {
            var product = _productService.AddProduct(dto);
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }

        // GET: api/product/cheap/{maxPrice}
        [HttpGet("cheap/{maxPrice}")]
        public ActionResult<IEnumerable<ProductViewModel>> GetCheapProducts(decimal maxPrice)
        {
            var result = _productService.GetCheapProducts(maxPrice);
            return Ok(result);
        }
    }
}
