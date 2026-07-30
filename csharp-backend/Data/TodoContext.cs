using Microsoft.EntityFrameworkCore;
using TodoApi.Models;

namespace TodoApi.Data;

/// <summary>EF Core DbContext backed by SQLite.</summary>
public class TodoContext : DbContext
{
    /// <summary>Creates a context configured by dependency injection.</summary>
    public TodoContext(DbContextOptions<TodoContext> options) : base(options) { }

    /// <summary>Todo records stored in SQLite.</summary>
    public DbSet<Todo> Todos => Set<Todo>();

    /// <summary>Applies table and column constraints for Todo.</summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Todo>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Description).HasMaxLength(1024);
            entity.Property(e => e.Priority).IsRequired().HasMaxLength(16);
            entity.Property(e => e.Category).IsRequired().HasMaxLength(64);
            entity.HasIndex(e => e.Title);
        });
    }
}