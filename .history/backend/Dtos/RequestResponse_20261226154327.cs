namespace backend.Dtos;

public class RequestResponse
{
    public int Id { get; set; }
    public string Number { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Status { get; set; } = "";
    public int SystemId { get; set; }
    public int? ExecutorId { get; set; }
    public string? ExecutorName { get; set; }
}