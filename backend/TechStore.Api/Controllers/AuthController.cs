using Microsoft.AspNetCore.Mvc;

namespace TechStore.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        var users = new Dictionary<string, (string Password, string Role, string Name)>(StringComparer.OrdinalIgnoreCase)
        {
            ["admin"] = ("admin", "ADMIN", "Александр Лепетун"),
            ["sales"] = ("sales", "SALES", "Продавец"),
            ["warehouse"] = ("warehouse", "WAREHOUSE", "Склад"),
            ["procurement"] = ("procurement", "PROCUREMENT", "Закупки"),
            ["manager"] = ("manager", "MANAGER", "Руководитель")
        };
        if (!users.TryGetValue(request.Login, out var user) || user.Password != request.Password)
            return Unauthorized(new { message = "Неверный логин или пароль" });
        return Ok(new { token = $"demo-{user.Role.ToLowerInvariant()}", user = new { login = request.Login, name = user.Name, role = user.Role } });
    }
}

public sealed record LoginRequest(string Login, string Password);
