using ECommerce.API.Attributes;
using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.Products;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    public class ProductsController : ApiBaseController
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        [RedisCache(90)]
        public async Task<ActionResult<PaginatedResult<ProductDTO>>> GetAllProducts([FromQuery] ProductQueryParams queryParams, CancellationToken ct)
        {
           var result = await _productService.GetAllProductsAsync(queryParams, ct);            
           return ToActionResult(result);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ProductDTO),200)]
        [ProducesResponseType(typeof(ProblemDetails),StatusCodes.Status404NotFound)]

        public async Task<ActionResult<ProductDTO>> GetProduct(int id, CancellationToken ct )
        {
            var result = await _productService.GetProductByIdAsync(id,ct);
            return ToActionResult(result);
        }


        [HttpGet("brands")]
        public async Task<ActionResult<IReadOnlyList<BrandDTO>>> GetAllBrands(CancellationToken ct)
        {
            return ToActionResult(await _productService.GetAllBrandsAsync(ct));
        }

        [HttpGet("Types")]
        public async Task<ActionResult<IReadOnlyList<TypeDTO>>> GetAllTypes(CancellationToken ct)
        {
            return ToActionResult(await _productService.GetAllTypesAsync(ct));
        }

    }
}
