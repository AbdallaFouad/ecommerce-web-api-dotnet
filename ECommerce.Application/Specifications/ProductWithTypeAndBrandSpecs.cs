using ECommerce.Application.Common;
using ECommerce.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace ECommerce.Application.Specifications
{
    public class ProductWithTypeAndBrandSpecs : BaseSpecification<Product, int>
    {
        public ProductWithTypeAndBrandSpecs(ProductQueryParams queryParams) 
            : base( p => (!queryParams.BrandId.HasValue || p.BrandId == queryParams.BrandId.Value) 
               && (!queryParams.TypeId.HasValue || p.TypeId == queryParams.TypeId.Value)
               && (string.IsNullOrWhiteSpace(queryParams.SearchValue) || p.Name.Contains(queryParams.SearchValue)))

        {
            AddTypeAndBrand();
            switch (queryParams.Sort)
            {
                case ProductSortingOptions.PriceAsc:
                    AddOrderBy(p => p.Price);
                    break;
                case ProductSortingOptions.PriceDesc:
                    AddOrderByDesc(p => p.Price);
                    break;
                case ProductSortingOptions.NameAsc:
                    AddOrderBy(p => p.Name);
                    break;
                case ProductSortingOptions.NameDesc:
                    AddOrderByDesc(p => p.Name);
                    break;
                case ProductSortingOptions.None:
                default:
                    AddOrderBy(p => p.Id);
                    break;
            }

            ApplyPaging(queryParams.PageSize, queryParams.PageIndex);

        }



        public ProductWithTypeAndBrandSpecs(int id) : base(p => p.Id == id)
        {
            AddTypeAndBrand();
        }

        private void AddTypeAndBrand()
        {
            AddInclude(p => p.ProductType);
            AddInclude(p => p.ProductBrand);
        }
    }
}
