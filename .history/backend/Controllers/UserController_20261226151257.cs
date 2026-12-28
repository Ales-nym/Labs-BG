using backend.Auth;
using backend.Data;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly TokenStore _tokens;

    public UsersController(AppDbContext db, TokenStore tokens)
    {
        _db = db;
        _tokens = tokens;
    }

    [HttpGet("admins")]
    public IActionResult GetAdmins()
    {
        var user = AuthHelper.GetCurrentUser(Request, _db, _tokens);
        if (user == null) return Unauthorized();

        var admins = _db.Users
            .Where(x => x.Role == "Admin")
            .Select(x => new { id = x.Id, fullName = x.FullName })
            .ToList();

        return Ok(admins);
    }
}