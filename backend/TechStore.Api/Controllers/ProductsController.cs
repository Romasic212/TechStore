using Microsoft.AspNetCore.Mvc;
using TechStore.Api.Models;
using TechStore.Api.Services;

namespace TechStore.Api.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController(StoreService store) : ControllerBase
{
    [HttpGet]
    public IActionResult Get([FromQuery] string? query, [FromQuery] string? category, [FromQuery] bool? lowStock)
        => Ok(new { items = store.SearchProducts(query, category, lowStock), categories = store.Categories });

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var product = store.SearchProducts(null, null, null).FirstOrDefault(p => p.Id == id);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpPost]
    public IActionResult Create(ProductRequest request)
        => Allowed("ADMIN") ? Ok(store.CreateProduct(request)) : StatusCode(403, new { message = "Добавлять товары может только администратор в учебной версии." });

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, ProductRequest request)
    {
        if (!Allowed("ADMIN")) return StatusCode(403, new { message = "Изменять каталог может только администратор в учебной версии." });
        try { return Ok(store.UpdateProduct(id, request)); }
        catch (InvalidOperationException ex) { return NotFound(new { message = ex.Message }); }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        if (!Allowed("ADMIN")) return StatusCode(403, new { message = "Удалять товары может только администратор." });
        try { store.DeleteProduct(id); return NoContent(); }
        catch (InvalidOperationException ex) { return NotFound(new { message = ex.Message }); }
    }

    private bool Allowed(params string[] roles) => roles.Contains(Request.Headers["X-Demo-Role"].ToString(), StringComparer.OrdinalIgnoreCase);
}
