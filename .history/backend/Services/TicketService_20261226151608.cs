using backend.Dtos;
using backend.Models;

namespace backend.Services;

public interface ITicketService
{
    List<RequestItem> GetAll();
    RequestItem? GetById(int id);
    RequestItem Create(CreateRequest dto, int customerId);
    RequestItem? AssignExecutor(int id, int executorId);
    (RequestItem? item, string? error) ChangeStatus(int id, string status);
}