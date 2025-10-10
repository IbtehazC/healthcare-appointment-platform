namespace Shared.Common.Models;

/// <summary>
/// Base entity with common properties for all database entities
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
