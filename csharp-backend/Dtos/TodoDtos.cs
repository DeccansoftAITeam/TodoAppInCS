using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TodoApi.Dtos;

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
}

public class TodoUpdateDto
{
    [StringLength(255, MinimumLength = 1)]
    public string? Title { get; set; }

    [StringLength(1024)]
    public string? Description { get; set; }

    public bool? Completed { get; set; }

    [RegularExpression("^(low|medium|high)$")]
    public string? Priority { get; set; }
}

public class TodoOutDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool Completed { get; set; }
    public string Priority { get; set; } = string.Empty;

    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; set; }

    [JsonPropertyName("updated_at")]
    public DateTime UpdatedAt { get; set; }
}

public class TodoStatsDto
{
    public int Total { get; set; }
    public int Completed { get; set; }
    public int Pending { get; set; }
    public int Low { get; set; }
    public int Medium { get; set; }
    public int High { get; set; }
}