using backend.Auth;
using backend.Data;
using backend.Dtos;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/requests")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _service;
    private readonly ILogger<TicketsController> _logger;
    private readonly AppDbContext _db;
    private readonly JwtService _jwt;

    public TicketsController(ITicketService service, ILogger<TicketsController> logger,
        AppDbContext db, JwtService jwt)
    {
        _service = service;
        _logger = logger;
        _db = db;
        _jwt = jwt;
    }

    [HttpGet]
    public ActionResult<List<RequestResponse>> GetAll()
    {
        var user = AuthHelper.GetCurrentUser(Request, _db, _jwt);
        if (user == null) return Unauthorized();

        var all = _service.GetAll();
        List<RequestItem> filtered;

        if (user.Role?.Code == "Admin")
            filtered = all;
        else if (user.Role?.Code == "Employee")
            filtered = all.Where(x => x.ExecutorId == user.Id).ToList();
        else
            filtered = all.Where(x => x.CustomerId == user.Id).ToList();

        var users = _db.Users.ToDictionary(x => x.Id, x => x.FullName);
        return Ok(filtered.Select(x => ToResponse(x, users)).ToList());
    }

    [HttpGet("{id}")]
    public ActionResult<RequestResponse> GetById(int id)
    {
        var user = AuthHelper.GetCurrentUser(Request, _db, _jwt);
        if (user == null) return Unauthorized();

        var item = _service.GetById(id);
        if (item == null) return NotFound();

        var role = user.Role?.Code;
        if (role != "Admin" && item.CustomerId != user.Id && item.ExecutorId != user.Id)
            return StatusCode(403);

        var users = _db.Users.ToDictionary(x => x.Id, x => x.FullName);
        return Ok(ToResponse(item, users));
    }

    [HttpPost]
    public ActionResult<RequestResponse> Create([FromBody] CreateRequest dto)
    {
        var user = AuthHelper.GetCurrentUser(Request, _db, _jwt);
        if (user == null) return Unauthorized();
        if (user.Role?.Code != "User") return StatusCode(403);

        var title = (dto.Title ?? "").Trim();
        var description = (dto.Description ?? "").Trim();

        if (title.Length < 5 || title.Length > 80)
            return BadRequest(new { error = "title: 5–80 символов" });
        if (dto.SystemId <= 0)
            return BadRequest(new { error = "systemId: > 0" });
        if (description.Length < 10 || description.Length > 500)
            return BadRequest(new { error = "description: 10–500 символов" });

        try
        {
            var created = _service.Create(new CreateRequest
            {
                Title = title,
                SystemId = dto.SystemId,
                Description = description
            }, user.Id);

            var users = _db.Users.ToDictionary(x => x.Id, x => x.FullName);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, ToResponse(created, users));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "CreateTicket failed; systemId={SystemId}; error={Error}",
                dto.SystemId, ex.GetType().Name);
            return Problem("Не удалось создать заявку");
        }
    }

    [HttpPatch("{id}/executor")]
    public ActionResult<RequestResponse> AssignExecutor(int id, [FromBody] AssignExecutorRequest dto)
    {
        var user = AuthHelper.GetCurrentUser(Request, _db, _jwt);
        if (user == null) return Unauthorized();
        if (user.Role?.Code != "Admin") return StatusCode(403);

        var executor = _db.Users
            .Include(x => x.Role)
            .FirstOrDefault(x => x.Id == dto.ExecutorId);
        if (executor == null || executor.Role?.Code != "Employee")
            return BadRequest(new { error = "Исполнитель должен быть сотрудником" });

        var item = _service.AssignExecutor(id, dto.ExecutorId);
        if (item == null) return NotFound();

        var users = _db.Users.ToDictionary(x => x.Id, x => x.FullName);
        return Ok(ToResponse(item, users));
    }

    [HttpPatch("{id}/status")]
    public ActionResult<RequestResponse> ChangeStatus(int id, [FromBody] ChangeStatusRequest dto)
    {
        var user = AuthHelper.GetCurrentUser(Request, _db, _jwt);
        if (user == null) return Unauthorized();

        var item = _service.GetById(id);
        if (item == null) return NotFound();

        var role = user.Role?.Code;

        if (role == "Admin")
        {
            // Админ может менять статус любой заявки, но только на New или Closed
            if (dto.Status != "New" && dto.Status != "Closed")
                return StatusCode(403);
        }
        else if (role == "Employee")
        {
            if (dto.Status != "InProgress" && dto.Status != "Resolved")
                return StatusCode(403);
            if (item.ExecutorId != user.Id)
                return StatusCode(403);
        }
        else
        {
            return StatusCode(403);
        }

        var (updated, error) = _service.ChangeStatus(id, dto.Status);
        if (error == "not_found") return NotFound();
        if (error == "bad_status") return BadRequest(new { error = "Недопустимый статус" });
        if (error == "no_executor") return Conflict(new { error = "Нельзя перевести в работу без исполнителя" });

        var users = _db.Users.ToDictionary(x => x.Id, x => x.FullName);
        return Ok(ToResponse(updated!, users));
    }

    private static RequestResponse ToResponse(RequestItem x, Dictionary<int, string> users) => new()
    {
        Id = x.Id,
        Number = x.Number,
        Title = x.Title,
        Description = x.Description,
        Status = x.Status?.Code ?? "",
        SystemId = x.SystemId,
        ExecutorId = x.ExecutorId,
        ExecutorName = x.ExecutorId != null && users.TryGetValue(x.ExecutorId.Value, out var name)
            ? name
            : null
    };
}

public class AssignExecutorRequest
{
    public int ExecutorId { get; set; }
}

public class ChangeStatusRequest
{
    public string Status { get; set; } = "";
}