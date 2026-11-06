using Microsoft.AspNetCore.Mvc;
using TechStore.Api.Models;
using TechStore.Api.Services;

namespace TechStore.Api.Controllers;

[ApiController]
[Route("api/admin")]
public sealed class AdminController(StoreService store) : ControllerBase
{
    [HttpGet("users")]
    public IActionResult Users() => Allowed() ? Ok(store.Users) : Denied();

    [HttpGet("logs")]
    public IActionResult Logs([FromQuery] string? author, [FromQuery] string? entity, [FromQuery] string? action, [FromQuery] DateTime? from, [FromQuery] DateTime? to)
        => Allowed() ? Ok(store.QueryLogs(author, entity, action, from, to)) : Denied();

    [HttpGet("logs/overview")]
    public IActionResult Overview([FromQuery] string? author, [FromQuery] string? entity, [FromQuery] string? action, [FromQuery] DateTime? from, [FromQuery] DateTime? to)
        => Allowed() ? Ok(store.GetAuditOverview(author, entity, action, from, to)) : Denied();

    [HttpGet("users/{login}/history")]
    public IActionResult UserHistory(string login) => Allowed() ? Ok(store.QueryLogs(login, null, null, null, null)) : Denied();

    [HttpPatch("logs/{id:int}")]
    public IActionResult CorrectLog(int id, LogCorrectionRequest request)
    {
        if (!Allowed()) return Denied();
        try { return Ok(store.CorrectLog(id, request)); }
        catch (InvalidOperationException ex) { return NotFound(new { message = ex.Message }); }
    }

    private bool Allowed() => Request.Headers["X-Demo-Role"].ToString().Equals("ADMIN", StringComparison.OrdinalIgnoreCase);

    private IActionResult Denied() => StatusCode(403, new { message = "Раздел доступен только администратору." });
}
