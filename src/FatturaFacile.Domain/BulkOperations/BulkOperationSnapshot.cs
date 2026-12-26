// <copyright file="BulkOperationSnapshot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.BulkOperations;

/// <summary>What an operation did to one record, so it can be undone.</summary>
public sealed class BulkOperationSnapshot : IEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid Id { get; private set; } = Guid.CreateVersion7();

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the operation.</summary>
    public Guid BulkOperationId { get; set; }

    /// <summary>Gets or sets the key of the entity.</summary>
    public string EntityType { get; set; } = string.Empty;

    /// <summary>Gets or sets the record.</summary>
    public Guid RecordId { get; set; }

    /// <summary>Gets or sets the order of the snapshot inside the operation.</summary>
    public int Sequence { get; set; }

    /// <summary>Gets or sets a value indicating whether the operation created the record.</summary>
    public bool IsCreation { get; set; }

    /// <summary>Gets or sets the JSON of the values before an update.</summary>
    public string? BeforeJson { get; set; }

    /// <summary>Gets or sets the JSON of the values written by an update.</summary>
    public string? AfterJson { get; set; }

    /// <inheritdoc/>
    public void EnsureIdentity()
    {
        if (Id == Guid.Empty)
        {
            Id = Guid.CreateVersion7();
        }
    }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
