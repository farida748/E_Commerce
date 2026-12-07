using E_Commerce.Application.Common;
using E_Commerce.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Specification
{
    internal class ProductCountSpecification : BaseSpecification<Product, int>
    {
        public ProductCountSpecification(ProductQueryParams param) : base(p => (!param.BrandId.HasValue || p.BrandId == param.BrandId) && (!param.TypeId.HasValue || p.TypeId == param.TypeId) &&
            (string.IsNullOrEmpty(param.searchvalue) || p.Name.ToLower().Contains(param.searchvalue.ToLower())))
        {
            
        }
    }
}
