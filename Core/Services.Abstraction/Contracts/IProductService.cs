using Shared;
using Shared.Dtos;
using Shared.Enums;

namespace Services.Abstraction.Contracts
{
    public interface IProductService
    {
        // GetAllProducts
        Task<PaginatedResult<ProductResultDto>> GetAllProductsAsync(ProductSpacificationParameters parameters);
        // GetAllBrands
        Task<IEnumerable<BrandResultDto>> GetAllBrandsAsync();
        // GetAllTypes
        Task<IEnumerable<TypeResultDto>> GetAllTypesAsync();
        // GetProductById
        Task<ProductResultDto> GetProductByIdAsync(int id);
    }
}
