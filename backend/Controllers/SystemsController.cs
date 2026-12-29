using backend.Data;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/systems")]
public class SystemsController : ControllerBase
{
    private readonly AppDbContext _db;

    public SystemsController(AppDbContext db) => _db = db;

    [HttpGet]
    public IActionResult GetAll()
    {
        var systems = _db.Systems
            .OrderBy(x => x.Id)
            .Select(x => new { id = x.Id, name = x.Name })
            .ToList();

        return Ok(systems);
    }
}