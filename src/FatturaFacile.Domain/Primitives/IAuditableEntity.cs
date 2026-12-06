// <copyright file="IAuditableEntity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Primitives;

/// <summary>
/// Entity that records who created and last updated it, and when (columns "created_at", "created_by",
/// "updated_at", "updated_by").
/// </summary>
public interface IAuditableEntity
{
    /// <summary>
    /// Gets the UTC instant the entity was created.
    /// </summary>
    public DateTime? CreatedAt { get; }

    /// <summary>
    /// Gets the identifier of the user who created the entity, when known.
    /// </summary>
    public Guid? CreatedBy { get; }

    /// <summary>
    /// Gets the UTC instant the entity was last updated.
    /// </summary>
    public DateTime? UpdatedAt { get; }

    /// <summary>
    /// Gets the identifier of the user who last updated the entity, when known.
    /// </summary>
    public Guid? UpdatedBy { get; }

    /// <summary>
    /// Records the creation of the entity; also initializes the update stamp.
    /// </summary>
    /// <param name="at">The UTC creation instant.</param>
    /// <param name="by">The creating user, when known.</param>
    public void StampCreated(DateTime at, Guid? by);

    /// <summary>
    /// Records an update of the entity.
    /// </summary>
    /// <param name="at">The UTC update instant.</param>
    /// <param name="by">The updating user, when known.</param>
    public void StampUpdated(DateTime at, Guid? by);
}
