using Microsoft.AspNetCore.Mvc;
using TechStore.Api.Models;
using TechStore.Api.Services;

namespace TechStore.Api.Controllers;

[ApiController]
[Route("api/procurement")]
public sealed class ProcurementController(StoreService store) : ControllerBase
{
    [HttpGet("suppliers")]
    public IActionResult Suppliers() => Ok(store.Suppliers);

    [HttpGet("purchases")]
    public IActionResult Purchases() => Ok(store.Purchases);

    [HttpPost("purchases")]
    public IActionResult Create(CreatePurchaseRequest request)
    {
        if (!Allowed("PROCUREMENT", "ADMIN")) return StatusCode(403, new { message = "Закупки доступны специалисту по закупкам и администратору." });
        try { return Ok(store.CreatePurchase(request)); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPost("purchases/{id:int}/receive")]
    public IActionResult Receive(int id)
    {
        if (!Allowed("WAREHOUSE", "ADMIN")) return StatusCode(403, new { message = "Приём поставки доступен складу и администратору." });
        try { return Ok(store.ReceivePurchase(id)); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    private bool Allowed(params string[] roles) => roles.Contains(Request.Headers["X-Demo-Role"].ToString(), StringComparer.OrdinalIgnoreCase);
}
