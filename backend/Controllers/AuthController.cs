using backend.Auth;
using backend.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly JwtService _jwt;

    public AuthController(AppDbContext db, JwtService jwt)
    {
        _db = db;
        _jwt = jwt;
    }

    public class LoginRequest
    {
        public string Login { get; set; } = "";
        public string Password { get; set; } = "";
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest dto)
    {
        var user = _db.Users
            .Include(x => x.Role)
            .FirstOrDefault(x => x.Login == dto.Login);

        if (user == null || !AuthHelper.CheckPassword(user, dto.Password))
            return Unauthorized();

        var token = _jwt.Create(user);
        return Ok(new
        {
            token,
            user = new
            {
                id = user.Id,
                fullName = user.FullName,
                role = user.Role?.Code
            }
        });
    }
}