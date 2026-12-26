namespace backend.Models;

public class RequestItem
{
    public int Id { get; set; }
    public string Number { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Status { get; set; } = "New";
    public int SystemId { get; set; }
    public int CustomerId { get; set; }
    public int? ExecutorId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}