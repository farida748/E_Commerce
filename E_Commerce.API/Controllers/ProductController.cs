using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Products;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ApiBaseController
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
           _productService = productService;
        }
        [HttpGet]
        public async Task<ActionResult<PaginatedResult<ProductDto>>> GetProducts([FromQuery]ProductQueryParams param, CancellationToken ct)
        {
            var products =await  _productService.GetAllProductsAsync(param , ct);
            return ToActionResult(products);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ProblemDetails),StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductDto>> GetProduct(int id, CancellationToken ct)
        {
            var product = await _productService.GetProductByIdAsync(id, ct);
           
            return ToActionResult(product);
        }
        [HttpGet("brands")]
        public async Task<ActionResult<IReadOnlyList<BrandDto>>> GetBrands(CancellationToken ct)
        {
           var brands = await _productService.GetAllBrandsAsync(ct);
            return ToActionResult(brands); 
        }

        [HttpGet("types") ]

        public async Task<ActionResult<IReadOnlyList<TypeDto>>> GetTypes(CancellationToken ct)
        {
            var types = await _productService.GetAllTypesAsync(ct);
            return ToActionResult(types);
        }    




    }
}
