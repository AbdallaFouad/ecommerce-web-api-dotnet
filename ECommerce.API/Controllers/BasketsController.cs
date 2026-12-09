using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.Baskets;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    public class BasketsController : ApiBaseController
    {
        private readonly IBasketService _basketService;

        public BasketsController(IBasketService basketService)
        {
            _basketService = basketService;
        }

        [HttpGet("{basketId}")]
        public async Task<ActionResult<BasketDTO>> GetBasketByIdAsync(string basketId, CancellationToken ct = default)
        {
            var result = await _basketService.GetBasketByIdAsync(basketId, ct);
            return ToActionResult(result);
        }

        [HttpPost]
        public async Task<ActionResult<BasketDTO>> CreateOrUpdateBasketAsync(BasketDTO basketDTO, CancellationToken ct = default)
        {
            var result = await _basketService.CreateOrUpdateBasketAsync(basketDTO, ct: ct);
            return ToActionResult(result);
        }

        [HttpDelete("{basketId}")]
        public async Task<ActionResult<bool>> DeleteBasketAsync(string basketId, CancellationToken ct = default)
        {
            var result = await _basketService.DeleteBasketAsync(basketId, ct);
            return ToActionResult(result);
        }
    }
}
