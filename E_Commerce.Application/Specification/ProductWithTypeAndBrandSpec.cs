using E_Commerce.Application.Common;
using E_Commerce.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Specification
{
   internal  class ProductWithTypeAndBrandSpec :BaseSpecification<Product,int>
    {
        public ProductWithTypeAndBrandSpec(ProductQueryParams param) :base(
            p => (!param.BrandId.HasValue || p.BrandId == param.BrandId) && (!param.TypeId.HasValue || p.TypeId == param.TypeId) &&
            (string.IsNullOrEmpty(param.searchvalue) || p.Name.ToLower().Contains(param.searchvalue.ToLower()))
            )
        {
            AddInclude(p => p.ProductBrand);
            AddInclude(p => p.ProductType);
            switch(param.SortingOption)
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
                    AddOrderBy(p => p.id);
                    break;

                 
            }
            ApplyPagination(param.PageSize, param.PageIndex);
        }
        public ProductWithTypeAndBrandSpec(int id) : base(p => p.id == id)
        {
            AddInclude(p => p.ProductBrand);
            AddInclude(p => p.ProductType);
        }
       
    }
}
