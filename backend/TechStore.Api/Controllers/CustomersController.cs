using Microsoft.AspNetCore.Mvc;
using TechStore.Api.Models;
using TechStore.Api.Services;

namespace TechStore.Api.Controllers;

[ApiController]
[Route("api/customers")]
public sealed class CustomersController(StoreService store) : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(store.Customers);

    [HttpPost]
    public IActionResult Create(CustomerRequest request)
        => Allowed("SALES", "ADMIN") ? Ok(store.CreateCustomer(request)) : StatusCode(403, new { message = "Клиентов может добавлять продавец или администратор." });

    private bool Allowed(params string[] roles) => roles.Contains(Request.Headers["X-Demo-Role"].ToString(), StringComparer.OrdinalIgnoreCase);
}
