namespace Domain.Models;

public class TodoItem
{
    public int Id { get; set; }
    public int UserId { get; set; }

    public string Title { get; set; } = "";
    public bool IsDone { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}