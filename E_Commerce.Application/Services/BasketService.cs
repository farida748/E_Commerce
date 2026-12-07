using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Baskets;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Baskets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Services
{
    internal class BasketService : IBasketService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IMapper _mapper;

        public BasketService(IBasketRepository basketRepository, IMapper mapper)
        {
            _basketRepository = basketRepository;
            _mapper = mapper;
        }
        public async Task<Result<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basket, TimeSpan?TLV =null,CancellationToken ct = default)
        {
           var basketEntity = _mapper.Map<CustomerBasket>(basket);
            var result = await _basketRepository.CreateOrUpdateBasketAsync(basketEntity, TLV, ct);
           return result == null? Result<BasketDto>.Fail(Error.Failure("BasketCreate.Failure", "Failed to create or update basket.")): Result<BasketDto>.Ok(basket);


        }

        public async Task<Result<bool>> DeleteBasketAsync(string basketId, CancellationToken ct = default)
        { 
            var result = await _basketRepository.DeleteBasketAsync(basketId, ct);
            return result ? Result<bool>.Fail(Error.Failure("BasketDelete.Failure", "Failed to delete basket.")) : Result<bool>.Ok(true);
        }

        public async Task<Result<BasketDto>> GetBasketAsync(string basketId, CancellationToken ct = default)
        {
            var result = await _basketRepository.GetBasketAsync(basketId, ct);
            return result == null ? Result<BasketDto>.Fail(Error.Failure("BasketGet.NotFound", "Failed to get basket.")) : Result<BasketDto>.Ok(_mapper.Map<BasketDto>(result));
        }
    }
}
