using backend.Auth;
using backend.Data;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly TokenStore _tokens;

    public AuthController(AppDbContext db, TokenStore tokens)
    {
        _db = db;
        _tokens = tokens;
    }

    public class LoginRequest
    {
        public string Login { get; set; } = "";
        public string Password { get; set; } = "";
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest dto)
    {
        var user = _db.Users.FirstOrDefault(x => x.Login == dto.Login);
        if (user == null || !AuthHelper.CheckPassword(user, dto.Password))
            return Unauthorized();

        var token = _tokens.Create(user.Id);
        return Ok(new
        {
            token,
            user = new { id = user.Id, fullName = user.FullName, role = user.Role }
        });
    }
}