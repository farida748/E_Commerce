using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Common
{
   public class ProductQueryParams
    {
        public int? BrandId { get; set; }
        public int? TypeId { get; set; }

        public string?searchvalue { get; set; }
        public ProductSortingOptions SortingOption { get; set; } 

        public int PageIndex { get; set; } = 1;
        private const int DefaultPageSize = 5;
        private int Pagesize = DefaultPageSize;

        public int PageSize
        {
            get => Pagesize;
            set => Pagesize = (value > DefaultPageSize) ? DefaultPageSize :( value < 1 ? DefaultPageSize : value);
        }
    }
}
