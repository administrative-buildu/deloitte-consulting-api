using Microsoft.AspNetCore.Mvc;

namespace Deloitte.Api.Controllers;

/// <summary>
/// Login endpoint.
///
/// TICKET (tpl_spec_ratelimit): this endpoint currently has NO protection
/// against repeated failed attempts — that's exactly the gap the
/// rate-limiting ticket asks you to close. Add rate limiting (e.g. lock out
/// or slow down after N failed attempts per email/IP within a time window),
/// and explain your approach, edge cases, and tradeoffs in your PR
/// description.
/// </summary>
[ApiController]
[Route("api")]
public class LoginController : ControllerBase
{
    // Toy in-memory user store for this exercise — never do this in real production.
    private static readonly Dictionary<string, string> Users = new()
    {
        ["demo@deloitte.com"] = "demo-password-123"
    };

    public record LoginRequest(string Email, string Password);

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest req)
    {
        if (!Users.TryGetValue(req.Email, out var stored) || stored != req.Password)
        {
            return Unauthorized(new { detail = "invalid credentials" });
        }
        return Ok(new { status = "ok", email = req.Email });
    }
}
