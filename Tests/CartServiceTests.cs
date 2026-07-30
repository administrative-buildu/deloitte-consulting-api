using Deloitte.Api.Services;
using Xunit;

namespace Deloitte.Api.Tests;

public class CartServiceTests
{
    private readonly CartService _cartService = new();

    [Fact]
    public void SingleQuantityItem()
    {
        var items = new List<CartService.CartItem> { new("p1", 10.00m, 1) };
        Assert.Equal(10.00m, _cartService.CalculateTotal(items, null));
    }

    [Fact]
    public void MultipleQuantityItem()
    {
        // This currently FAILS against the starter code — that's the bug the
        // "total is sometimes wrong" ticket asks you to find and fix.
        var items = new List<CartService.CartItem> { new("p1", 10.00m, 3) };
        Assert.Equal(30.00m, _cartService.CalculateTotal(items, null));
    }

    [Fact]
    public void DiscountAppliedAfterQuantity()
    {
        var items = new List<CartService.CartItem> { new("p1", 10.00m, 2) };
        Assert.Equal(18.00m, _cartService.CalculateTotal(items, "SAVE10"));
    }
}
