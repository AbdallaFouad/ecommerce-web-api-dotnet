using ECommerce.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Specifications
{
    public class ProductWithTypeAndBrandSpecs : BaseSpecification<Product, int>
    {
        public ProductWithTypeAndBrandSpecs()
        {
            AddInclude(p => p.ProductType);
            AddInclude(p => p.ProductBrand);
        }
    }
}
