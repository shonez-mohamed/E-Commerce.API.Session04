using Domain.Entities.ProductModule;
using Shared;
using Shared.Enums;

namespace Services.Specifications
{
    internal class ProductWithBrandAndTypeSpecifications : BaseSpecifications<Product , int>
    {
        // Get All Products ==> Include Brands and Types [Include]
        public ProductWithBrandAndTypeSpecifications(ProductSpacificationParameters parameters) : base(p => (!parameters.TypeId.HasValue || p.TypeId == parameters.TypeId) && (!parameters.BrandId.HasValue || p.BrandId == parameters.BrandId) && (string.IsNullOrEmpty(parameters.Search) || p.Name.ToLower().Contains(parameters.Search.ToLower()))) // Where(p => p.BrandId == brandId && p => p.TypeId == typeId )
        {
            AddIncludes(p => p.ProductBrand);
            AddIncludes(p => p.ProductType);
            // Switch 4 [NameAsc , NameDesc , PriceAsc , PriceDesc]
            switch (parameters.Sort)
            { 
                case ProductSortingOptions.NameAsc:
                    AddOrderBy(p => p.Name);
                    break;
                case ProductSortingOptions.NameDesc: 
                    AddOrderByDescending(p => p.Name);
                    break;
                case ProductSortingOptions.PriceAsc:
                    AddOrderBy(p => p.Price);
                    break;
                case ProductSortingOptions.PriceDesc:
                    AddOrderByDescending(p => p.Price);
                    break;
                default:
                    break;
            }
            // Apply Pagination
            ApplyPagination(parameters.PageSize , parameters.PageIndex);
        }
        // Get Product By Id (int id) ==> Included Brand and Type [Include] . Where [Crieteria]
        public ProductWithBrandAndTypeSpecifications(int id) : base(p => p.Id == id)
        {
            AddIncludes(p => p.ProductBrand);
            AddIncludes(p => p.ProductType);
        }
    }
}
