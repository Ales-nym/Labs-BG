namespace backend.Dtos;

public class CreateRequest
{
    public string Title { get; set; } = "";
    public int SystemId { get; set; }
    public string Description { get; set; } = "";
}