using AutoMapper;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Domain.Entities.Products;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Profiles
{
    internal class PictureResolver : IValueResolver<Product, ProductDto, string>
    {
        private readonly UrlSettings _urlSettings;
        public PictureResolver(IOptions<UrlSettings> urlSettings)
        {
            _urlSettings = urlSettings.Value;
        }

      

        public string Resolve(Product source, ProductDto destination, string destMember, ResolutionContext context)
        {
            if (!string.IsNullOrEmpty(source.PictureUrl))
            {
                return $"{_urlSettings.BaseUrl.TrimEnd('/')}/Files/{source.PictureUrl.TrimStart('/')}";
            }
            return null!;
        }

    }
    public class UrlSettings
    {
        public string BaseUrl { get; set; } = default!;
    }
}
