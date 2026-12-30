// <copyright file="BulkOperationError.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.BulkOperations;

/// <summary>A rejected row of an import with its raw values and issues.</summary>
public sealed class BulkOperationError : IEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid Id { get; private set; } = Guid.CreateVersion7();

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the operation.</summary>
    public Guid BulkOperationId { get; set; }

    /// <summary>Gets or sets the row number in the file.</summary>
    public int RowNumber { get; set; }

    /// <summary>Gets or sets the JSON of the raw values by column header.</summary>
    public string RawJson { get; set; } = "{}";

    /// <summary>Gets or sets the JSON of the issues.</summary>
    public string IssuesJson { get; set; } = "[]";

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
