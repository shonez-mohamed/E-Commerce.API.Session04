using AutoMapper;
using Domain.Contracts;
using Domain.Entities.ProductModule;
using Domain.Exceptions;
using Services.Abstraction.Contracts;
using Services.Specifications;
using Shared;
using Shared.Dtos;
using Shared.Enums;

namespace Services.Implementations
{
    public class ProductService(IUnitOfWork _unitOfWork , IMapper _mapper) : IProductService
    {
        public async Task<IEnumerable<BrandResultDto>> GetAllBrandsAsync()
        {
            // 1] UnitOfWork ==> GenericRepo ==> GetAllBrands() ==> IEnumerable<ProductBrand>
           var brands = await _unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync();
            // 2] Mapping IEnumerable<ProductBrand> ==> IEnumerable<BrandResultDto> [AutoMupper]
           var brandsResult = _mapper.Map<IEnumerable<BrandResultDto>>(brands);
            return brandsResult;
        }

        public async Task<PaginatedResult<ProductResultDto>> GetAllProductsAsync(ProductSpacificationParameters parameters)
        {
            var productRepo = _unitOfWork.GetRepository<Product, int>();
            var spicifications = new ProductWithBrandAndTypeSpecifications(parameters);
            var products = await productRepo.GetAllAsync(spicifications);
            var productsResult = _mapper.Map<IEnumerable<ProductResultDto>>(products);
            var pageSize = productsResult.Count();
            var countSpicifications = new ProductCountSpecifications(parameters);
            var totalCount = await productRepo.CountAsync(countSpicifications);
            // Front end 2 ==> 10 ==> parameters.PageSize == 10 ==> Backend : 8 
            return new PaginatedResult<ProductResultDto>(parameters.PageIndex , pageSize , totalCount , productsResult);
        }

        public async Task<IEnumerable<TypeResultDto>> GetAllTypesAsync()
        {
            var types = await _unitOfWork.GetRepository<ProductType, int>().GetAllAsync();
            var typesResult = _mapper.Map<IEnumerable<TypeResultDto>>(types);
            return typesResult;
        }

        public async Task<ProductResultDto> GetProductByIdAsync(int id)
        {
            var spicifications = new ProductWithBrandAndTypeSpecifications(id);
            var product = await _unitOfWork.GetRepository<Product , int>().GetByIdAsync(spicifications);
            //var productResult = _mapper.Map<ProductResultDto>(product);
            //return productResult;
            return product is null ? throw new ProductNotFoundException(id) : _mapper.Map<ProductResultDto>(product);
        }
    }
}

// GetProductById ==> NotFoundProduct
// GetBaketById ==> NotFoundBasket