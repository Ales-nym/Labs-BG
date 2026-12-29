using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class TicketService : ITicketService
{
    private readonly AppDbContext _db;

    public TicketService(AppDbContext db) => _db = db;

    public List<RequestItem> GetAll() =>
        _db.Requests.AsNoTracking()
            .Include(x => x.Status)
            .OrderByDescending(x => x.CreatedAt)
            .ToList();

    public RequestItem? GetById(int id) =>
        _db.Requests.AsNoTracking()
            .Include(x => x.Status)
            .FirstOrDefault(x => x.Id == id);

    public RequestItem Create(CreateRequest dto, int customerId)
    {
        var statusNew = _db.Statuses.First(x => x.Code == "New");
        var id = (_db.Requests.Max(x => (int?)x.Id) ?? 0) + 1;

        var item = new RequestItem
        {
            Id = id,
            Number = $"A-{100 + id}",
            Title = dto.Title,
            Description = dto.Description,
            SystemId = dto.SystemId,
            CustomerId = customerId,
            StatusId = statusNew.Id,
            ExecutorId = null,
            CreatedAt = DateTime.UtcNow
        };
        _db.Requests.Add(item);
        _db.SaveChanges();
        return GetById(id)!;
    }

    public RequestItem? AssignExecutor(int id, int executorId)
    {
        var item = _db.Requests.FirstOrDefault(x => x.Id == id);
        if (item == null) return null;
        item.ExecutorId = executorId;
        _db.SaveChanges();
        return GetById(id);
    }

    public (RequestItem? item, string? error) ChangeStatus(int id, string status)
    {
        var item = _db.Requests.FirstOrDefault(x => x.Id == id);
        if (item == null) return (null, "not_found");

        var statusEntity = _db.Statuses.FirstOrDefault(x => x.Code == status);
        if (statusEntity == null) return (null, "bad_status");

        if (status == "InProgress" && item.ExecutorId == null)
            return (null, "no_executor");

        item.StatusId = statusEntity.Id;
        _db.SaveChanges();
        return (GetById(id), null);
    }
}