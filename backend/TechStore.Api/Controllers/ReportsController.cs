using Microsoft.AspNetCore.Mvc;
using TechStore.Api.Services;

namespace TechStore.Api.Controllers;

[ApiController]
[Route("api/reports")]
public sealed class ReportsController(StoreService store) : ControllerBase
{
    [HttpGet("sales")]
    public IActionResult Sales() => Ok(store.SalesReport());

    [HttpGet("stock")]
    public IActionResult Stock() => Ok(store.StockReport());

    [HttpGet("purchases")]
    public IActionResult Purchases() => Ok(store.PurchaseReport());

    [HttpGet("export")]
    public IActionResult Export([FromQuery] string type = "sales")
    {
        var lines = type == "stock" ? store.StockReport() : type == "purchases" ? store.PurchaseReport() : store.SalesReport();
        var csv = "Показатель;Сумма;Количество\n" + string.Join("\n", lines.Select(x => $"{x.Label};{x.Value};{x.Count}"));
        return File(System.Text.Encoding.UTF8.GetBytes(csv), "text/csv", $"techstore-{type}.csv");
    }
}
