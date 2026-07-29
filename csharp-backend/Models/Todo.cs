namespace TodoApi.Models;

/// <summary>A single todo item.</summary>
public class Todo
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public bool Completed { get; set; }

    /// <summary>One of "low", "medium", "high".</summary>
    public string Priority { get; set; } = "medium";

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}