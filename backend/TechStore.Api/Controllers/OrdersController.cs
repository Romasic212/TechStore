using Microsoft.AspNetCore.Mvc;
using TechStore.Api.Models;
using TechStore.Api.Services;

namespace TechStore.Api.Controllers;

[ApiController]
[Route("api/orders")]
public sealed class OrdersController(StoreService store) : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(store.Orders);

    [HttpPost]
    public IActionResult Create(CreateOrderRequest request)
    {
        if (!Allowed("SALES", "ADMIN")) return StatusCode(403, new { message = "Заказы доступны продавцу и администратору." });
        try { return Ok(store.CreateOrder(request)); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPatch("{id:int}/status")]
    public IActionResult Status(int id, StatusRequest request)
    {
        if (!Allowed("SALES", "ADMIN")) return StatusCode(403, new { message = "Изменение заказа доступно продавцу и администратору." });
        try { return Ok(store.UpdateOrderStatus(id, request.Status)); }
        catch (InvalidOperationException ex) { return NotFound(new { message = ex.Message }); }
    }

    private bool Allowed(params string[] roles) => roles.Contains(Request.Headers["X-Demo-Role"].ToString(), StringComparer.OrdinalIgnoreCase);
}

public sealed record StatusRequest(string Status);
