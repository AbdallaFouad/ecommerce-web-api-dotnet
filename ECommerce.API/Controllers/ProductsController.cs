using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.Products;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<ActionResult<Result<IReadOnlyList<ProductDTO>>>> GetAllProducts(CancellationToken ct)
        {
           var result = await _productService.GetAllProductsAsync(ct);            
           return Ok(result.Data);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Result<ProductDTO>>> GetProduct(int id, CancellationToken ct )
        {
            var result = await _productService.GetProductByIdAsync(id,ct);
            return Ok(result);
        }


        [HttpGet("brands")]
        public async Task<ActionResult<Result<IReadOnlyList<BrandDTO>>>> GetAllBrands(CancellationToken ct)
        {
            var result = await _productService.GetAllBrandsAsync(ct);
            return Ok(result);
        }

        [HttpGet("Types")]
        public async Task<ActionResult<Result<IReadOnlyList<TypeDTO>>>> GetAllTypes(CancellationToken ct)
        {
            var result = await _productService.GetAllTypesAsync(ct);
            return Ok(result);
        }

    }
}
