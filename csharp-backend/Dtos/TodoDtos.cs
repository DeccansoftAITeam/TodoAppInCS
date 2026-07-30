using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TodoApi.Dtos;

/// <summary>Request payload for creating a todo item.</summary>
public class TodoCreateDto
{
    [Required]
    [StringLength(255, MinimumLength = 1)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1024)]
    public string Description { get; set; } = string.Empty;

    public bool Completed { get; set; }

    [RegularExpression("^(low|medium|high)$")]
    public string Priority { get; set; } = "medium";

    [StringLength(64)]
    public string Category { get; set; } = "General";
}

/// <summary>Request payload for partially updating a todo item.</summary>
public class TodoUpdateDto
{
    [StringLength(255, MinimumLength = 1)]
    public string? Title { get; set; }

    [StringLength(1024)]
    public string? Description { get; set; }

    public bool? Completed { get; set; }

    [RegularExpression("^(low|medium|high)$")]
    public string? Priority { get; set; }

    [StringLength(64)]
    public string? Category { get; set; }
}

/// <summary>Response payload for a single todo item.</summary>
public class TodoOutDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool Completed { get; set; }
    public string Priority { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;

    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; set; }

    [JsonPropertyName("updated_at")]
    public DateTime UpdatedAt { get; set; }
}

/// <summary>Aggregated todo statistics returned by the stats endpoint.</summary>
public class TodoStatsDto
{
    public int Total { get; set; }
    public int Completed { get; set; }
    public int Pending { get; set; }
    public int Low { get; set; }
    public int Medium { get; set; }
    public int High { get; set; }
}