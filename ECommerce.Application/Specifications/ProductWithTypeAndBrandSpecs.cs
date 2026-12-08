using ECommerce.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace ECommerce.Application.Specifications
{
    public class ProductWithTypeAndBrandSpecs : BaseSpecification<Product, int>
    {
        public ProductWithTypeAndBrandSpecs() : base(null)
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
