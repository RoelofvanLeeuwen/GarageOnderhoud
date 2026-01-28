namespace GarageOnderhoud.Domain.Entities;

/// <summary>
/// Abstract base entity providing common audit fields for all entities.
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// Unique identifier for the entity.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// UTC timestamp when the entity was created.
    /// </summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// UTC timestamp when the entity was last modified (null if never modified).
    /// </summary>
    public DateTime? ModifyDate { get; set; }

    /// <summary>
    /// UTC timestamp when the entity was soft-deleted (null if active).
    /// </summary>
    public DateTime? DeletedDate { get; set; }
}
