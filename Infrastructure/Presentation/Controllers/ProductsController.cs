using Microsoft.AspNetCore.Mvc;
using Services.Abstraction.Contracts;
using Shared;
using Shared.Dtos;
using Shared.Enums;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController(IServiceManager _serviceManager) : ControllerBase
    {
        // EndPoint ==> Get AllProducts
        [HttpGet] // BaseUrl/Products [GET]
        public async Task<ActionResult<PaginatedResult<ProductResultDto>>> GetAllProductsAsync([FromQuery]ProductSpacificationParameters parameters)
            => Ok(await _serviceManager.ProductService.GetAllProductsAsync(parameters));

        // EndPoint ==> Get AllBrands
        [HttpGet("Brands")] // BaseUrl/Products/Brands [GET]
        public async Task<ActionResult<IEnumerable<BrandResultDto>>> GetAllBrandsAsync()
            => Ok(await _serviceManager.ProductService.GetAllBrandsAsync());
        // EndPoint ==> Get AllTypes
        [HttpGet("Types")] // BaseUrl/Products/Types [GET]
        public async Task<ActionResult<IEnumerable<TypeResultDto>>> GetAllTypesAsync()
            => Ok(await _serviceManager.ProductService.GetAllTypesAsync());
        // EndPoint ==> Get ProductById
        [HttpGet("{id:int}")] // BaseUrl/Products/{id} [GET]
        public async Task<ActionResult<ProductResultDto>> GetProductById(int id)
            => Ok(await _serviceManager.ProductService.GetProductByIdAsync(id));
    }
}
