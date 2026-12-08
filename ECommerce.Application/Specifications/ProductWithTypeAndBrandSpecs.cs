using ECommerce.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace ECommerce.Application.Specifications
{
    public class ProductWithTypeAndBrandSpecs : BaseSpecification<Product, int>
    {
        public ProductWithTypeAndBrandSpecs(int? brandId, int? typeId) 
            : base( p => (!brandId.HasValue || p.BrandId == brandId.Value) 
               && (!typeId.HasValue || p.TypeId == typeId.Value))
        {
            AddTypeAndBrand();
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
