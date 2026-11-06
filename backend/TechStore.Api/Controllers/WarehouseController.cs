using Microsoft.AspNetCore.Mvc;
using TechStore.Api.Models;
using TechStore.Api.Services;

namespace TechStore.Api.Controllers;

[ApiController]
[Route("api/warehouse")]
public sealed class WarehouseController(StoreService store) : ControllerBase
{
    [HttpGet("movements")]
    public IActionResult Movements() => Ok(store.Movements);

    [HttpPost("receipt")]
    public IActionResult Receipt(StockOperationRequest request) => Change(request, "Поступление", Math.Abs(request.Quantity));

    [HttpPost("writeoff")]
    public IActionResult Writeoff(StockOperationRequest request) => Change(request, "Списание", -Math.Abs(request.Quantity));

    [HttpPost("transfer")]
    public IActionResult Transfer(StockOperationRequest request) => Change(request, "Перемещение", request.Quantity);

    private IActionResult Change(StockOperationRequest request, string type, int quantity)
    {
        if (!Allowed("WAREHOUSE", "ADMIN")) return StatusCode(403, new { message = "Складские операции доступны сотруднику склада и администратору." });
        try { return Ok(store.ChangeStock(request.ProductId, quantity, type, request.Author, request.Note)); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    private bool Allowed(params string[] roles) => roles.Contains(Request.Headers["X-Demo-Role"].ToString(), StringComparer.OrdinalIgnoreCase);
}
