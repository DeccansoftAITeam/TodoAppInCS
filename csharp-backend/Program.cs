using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;

// Configures and starts the ASP.NET Core Todo API.
var builder = WebApplication.CreateBuilder(args);

// ---- Services ----
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Emit snake_case JSON so the React frontend reads `created_at` / `updated_at`
        // exactly like the Python FastAPI backend it replaces.
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

// SQLite via EF Core. The connection string points at a file in the app's working dir.
builder.Services.AddDbContext<TodoContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")
        ?? "Data Source=todos.db"));

// Allow the Vite dev server to call the API (mirrors the Python CORS config).
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:5173", "http://127.0.0.1:5173")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

// ---- Pipeline ----
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors();

app.MapControllers();

// Create the SQLite database and tables on first run (mirrors FastAPI's create_all).
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TodoContext>();
    db.Database.EnsureCreated();
    EnsureCategoryColumn(db);
}

app.Run();

static void EnsureCategoryColumn(TodoContext db)
{
    using var connection = db.Database.GetDbConnection();
    connection.Open();

    var hasCategory = false;
    using (var tableInfo = connection.CreateCommand())
    {
        tableInfo.CommandText = "PRAGMA table_info('Todos');";
        using var reader = tableInfo.ExecuteReader();
        while (reader.Read())
        {
            var columnName = reader[1]?.ToString();
            if (string.Equals(columnName, "Category", StringComparison.OrdinalIgnoreCase))
            {
                hasCategory = true;
                break;
            }
        }
    }

    if (!hasCategory)
    {
        using var alterTable = connection.CreateCommand();
        alterTable.CommandText = "ALTER TABLE Todos ADD COLUMN Category TEXT NOT NULL DEFAULT 'General';";
        alterTable.ExecuteNonQuery();
        return;
    }

    using var normalize = connection.CreateCommand();
    normalize.CommandText = "UPDATE Todos SET Category = 'General' WHERE Category IS NULL OR trim(Category) = '';";
    normalize.ExecuteNonQuery();
}