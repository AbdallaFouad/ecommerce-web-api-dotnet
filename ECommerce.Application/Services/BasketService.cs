using AutoMapper;
using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.Baskets;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.Baskets;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Services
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

        public async Task<Result<BasketDTO>> CreateOrUpdateBasketAsync(BasketDTO basketDTO, TimeSpan? timeToLive = null, CancellationToken ct = default)
        {
            var basket = _mapper.Map<CustomerBasket>(basketDTO);
            var result = await _basketRepository.CreateOrUpdateBasketAsync(basket, timeToLive, ct);
            return result == null ? Result<BasketDTO>.Fail(Error.Failure("Basket.CreateFailed", "Cannot create or update basket.")) : Result<BasketDTO>.Ok(basketDTO);
        }

        public async Task<Result<bool>> DeleteBasketAsync(string basketId, CancellationToken ct = default)
        {
            var result = await _basketRepository.DeleteBasketAsync(basketId, ct);
            return result ? Result<bool>.Ok(true) : Result<bool>.Fail(Error.NotFound("Basket.NotFound", $"Basket with ID {basketId} not found."));
        }

        public async Task<Result<BasketDTO>> GetBasketByIdAsync(string basketId, CancellationToken ct = default)
        {
            var basket = await _basketRepository.GetBasketByIdAsync(basketId, ct);
            return basket == null ? Result<BasketDTO>.Fail(Error.NotFound("Basket.NotFound", $"Basket with ID {basketId} not found.")) : Result<BasketDTO>.Ok(_mapper.Map<BasketDTO>(basket));
        }
    }
}
