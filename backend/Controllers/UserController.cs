using backend.Auth;
using backend.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly JwtService _jwt;

    public UsersController(AppDbContext db, JwtService jwt)
    {
        _db = db;
        _jwt = jwt;
    }

    [HttpGet("admins")]
    public IActionResult GetEmployees()
    {
        var user = AuthHelper.GetCurrentUser(Request, _db, _jwt);
        if (user == null) return Unauthorized();

        var employees = _db.Users
            .Include(x => x.Role)
            .Where(x => x.Role != null && x.Role.Code == "Employee")
            .Select(x => new { id = x.Id, fullName = x.FullName })
            .ToList();

        return Ok(employees);
    }
}