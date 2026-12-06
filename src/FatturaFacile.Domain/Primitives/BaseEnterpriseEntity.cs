// <copyright file="BaseEnterpriseEntity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Primitives;

/// <summary>
/// Base class of every domain entity (Laravel "BaseEnterpriseModel"): UUIDv7 key generated at construction and
/// immutable afterwards, audit stamps and soft delete.
/// </summary>
public abstract class BaseEnterpriseEntity : IEntity, IAuditableEntity, ISoftDeletable
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BaseEnterpriseEntity"/> class with a new UUIDv7 identifier.
    /// </summary>
    protected BaseEnterpriseEntity()
    {
        Id = Guid.CreateVersion7();
    }

    /// <inheritdoc/>
    public Guid Id { get; private set; }

    /// <inheritdoc/>
    public DateTime? CreatedAt { get; private set; }

    /// <inheritdoc/>
    public Guid? CreatedBy { get; private set; }

    /// <inheritdoc/>
    public DateTime? UpdatedAt { get; private set; }

    /// <inheritdoc/>
    public Guid? UpdatedBy { get; private set; }

    /// <inheritdoc/>
    public DateTime? DeletedAt { get; private set; }

    /// <inheritdoc/>
    public Guid? DeletedBy { get; private set; }

    /// <inheritdoc/>
    public bool IsDeleted => DeletedAt is not null;

    /// <inheritdoc/>
    public void EnsureIdentity()
    {
        if (Id == Guid.Empty)
        {
            Id = Guid.CreateVersion7();
        }
    }

    /// <inheritdoc/>
    public void StampCreated(DateTime at, Guid? by)
    {
        CreatedAt = at;
        CreatedBy = by;
        UpdatedAt = at;
        UpdatedBy = by;
    }

    /// <inheritdoc/>
    public void StampUpdated(DateTime at, Guid? by)
    {
        UpdatedAt = at;
        UpdatedBy = by;
    }

    /// <inheritdoc/>
    public void MarkDeleted(DateTime at, Guid? by)
    {
        DeletedAt = at;
        DeletedBy = by;
    }

    /// <inheritdoc/>
    public void Restore()
    {
        DeletedAt = null;
        DeletedBy = null;
    }

    /// <summary>
    /// Replaces the generated identifier with an existing one, for the entities that share the key of the record they
    /// extend (a procurement supplier has the identifier of its contact). Call it from the constructor only.
    /// </summary>
    /// <param name="id">The identifier to use.</param>
    /// <exception cref="ArgumentException">The identifier is empty.</exception>
    protected void AssignId(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("The identifier cannot be empty.", nameof(id));
        }

        Id = id;
    }
}
