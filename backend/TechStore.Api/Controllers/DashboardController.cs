using Microsoft.AspNetCore.Mvc;
using TechStore.Api.Services;

namespace TechStore.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
public sealed class DashboardController(StoreService store) : ControllerBase
{
    [HttpGet("summary")]
    public IActionResult Summary() => Ok(store.GetSummary());

    [HttpGet("movements")]
    public IActionResult Movements() => Ok(store.Movements);

    [HttpGet("notifications")]
    public IActionResult Notifications() => Ok(store.Notifications);
}
