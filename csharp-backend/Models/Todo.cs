namespace TodoApi.Models;

/// <summary>A single todo item.</summary>
public class Todo
{
    /// <summary>Database identifier.</summary>
    public int Id { get; set; }

    /// <summary>Short title shown in the todo list.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Optional long description for the task.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Marks whether the task is completed.</summary>
    public bool Completed { get; set; }

    /// <summary>One of "low", "medium", "high".</summary>
    public string Priority { get; set; } = "medium";

    /// <summary>Logical grouping for a todo (for example: General, Work, Personal).</summary>
    public string Category { get; set; } = "General";

    /// <summary>UTC timestamp when the todo was created.</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>UTC timestamp when the todo was last updated.</summary>
    public DateTime UpdatedAt { get; set; }
}