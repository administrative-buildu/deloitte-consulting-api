namespace Deloitte.Api.Services;

/// <summary>
/// TICKET (tpl_bug_cart): "total is sometimes wrong" — there's a real bug in
/// CalculateTotal below. Find the root cause, fix it, and explain your fix +
/// how you verified it in your PR description. See CartServiceTests for a
/// test that currently fails against this starter code.
/// </summary>
public class CartService
{
    public record CartItem(string Sku, decimal Price, int Quantity);

    private static readonly Dictionary<string, decimal> DiscountCodes = new()
    {
        ["SAVE10"] = 0.10m,
        ["SAVE20"] = 0.20m,
    };

    public decimal CalculateTotal(List<CartItem> items, string? discountCode)
    {
        decimal subtotal = items.Sum(i => i.Price);   // bug: ignores i.Quantity

        if (discountCode is not null && DiscountCodes.TryGetValue(discountCode, out var pct))
        {
            subtotal -= subtotal * pct;
        }
        return Math.Round(subtotal, 2);
    }
}
