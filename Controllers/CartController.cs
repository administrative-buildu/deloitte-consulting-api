using Deloitte.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Deloitte.Api.Controllers;

[ApiController]
[Route("api")]
public class CartController : ControllerBase
{
    private readonly CartService _cartService;

    public CartController(CartService cartService)
    {
        _cartService = cartService;
    }

    public record CartRequest(List<CartService.CartItem> Items, string? DiscountCode);

    [HttpPost("cart/total")]
    public IActionResult Total([FromBody] CartRequest req)
    {
        var total = _cartService.CalculateTotal(req.Items, req.DiscountCode);
        return Ok(new { total });
    }
}
