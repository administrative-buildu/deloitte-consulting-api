using Microsoft.AspNetCore.Mvc;

namespace Deloitte.Api.Controllers;

/// <summary>
/// TICKET (tpl_spec_search): returns the full catalog, unfiltered. Add
/// search on top of this — handle typos, no-results, and large catalogs
/// gracefully. Explain your approach and tradeoffs in your PR description.
/// </summary>
[ApiController]
[Route("api")]
public class CatalogController : ControllerBase
{
    public record Product(string Id, string Name, string Category);

    private static readonly List<Product> Catalog = new()
    {
        new Product("p1", "Cloud Migration Assessment", "advisory"),
        new Product("p2", "Azure Landing Zone Template", "infrastructure"),
        new Product("p3", "Data Governance Playbook", "advisory"),
        new Product("p4", "Managed Detection Service", "security"),
    };

    [HttpGet("catalog/products")]
    public IActionResult ListProducts() => Ok(Catalog);
}
