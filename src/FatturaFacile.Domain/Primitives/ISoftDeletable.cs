// <copyright file="ISoftDeletable.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Primitives;

/// <summary>
/// Entity removed logically (column "deleted_at"): a delete marks the row and the soft-delete query filter hides it.
/// </summary>
public interface ISoftDeletable
{
    /// <summary>
    /// Gets the UTC instant the entity was deleted, or <see langword="null"/> while it is alive.
    /// </summary>
    public DateTime? DeletedAt { get; }

    /// <summary>
    /// Gets the identifier of the user who deleted the entity, when known.
    /// </summary>
    public Guid? DeletedBy { get; }

    /// <summary>
    /// Gets a value indicating whether the entity is logically deleted.
    /// </summary>
    public bool IsDeleted { get; }

    /// <summary>
    /// Marks the entity as deleted.
    /// </summary>
    /// <param name="at">The UTC deletion instant.</param>
    /// <param name="by">The deleting user, when known.</param>
    public void MarkDeleted(DateTime at, Guid? by);

    /// <summary>
    /// Restores a logically deleted entity.
    /// </summary>
    public void Restore();
}
