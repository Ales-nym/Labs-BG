using backend.Dtos;
using backend.Models;

namespace backend.Services;

public class TicketService : ITicketService
{
    private readonly List<RequestItem> _items = new();
    private int _nextId = 1;

    private static readonly string[] AllowedStatuses =
        { "New", "InProgress", "Closed", "Cancelled" };

    public List<RequestItem> GetAll() => _items;

    public RequestItem? GetById(int id) =>
        _items.FirstOrDefault(x => x.Id == id);

    public RequestItem Create(CreateRequestRequest dto)
    {
        var id = _nextId++;
        var item = new RequestItem
        {
            Id = id,
            Number = $"A-{100 + id}",
            Title = dto.Title,
            Description = dto.Description,
            SystemId = dto.SystemId,
            Status = "New",
            ExecutorId = null
        };
        _items.Add(item);
        return item;
    }

    public RequestItem? AssignExecutor(int id, int executorId)
    {
        var item = GetById(id);
        if (item == null) return null;
        item.ExecutorId = executorId;
        return item;
    }

    public (RequestItem? item, string? error) ChangeStatus(int id, string status)
    {
        var item = GetById(id);
        if (item == null) return (null, "not_found");

        if (!AllowedStatuses.Contains(status)) return (null, "bad_status");

        if (status == "InProgress" && item.ExecutorId == null)
            return (null, "no_executor");

        item.Status = status;
        return (item, null);
    }
}