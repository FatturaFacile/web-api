// <copyright file="BulkDuplicateReview.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.BulkOperations;

/// <summary>A duplicate row parked by the flag-for-review strategy.</summary>
public sealed class BulkDuplicateReview : IEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid Id { get; private set; } = Guid.CreateVersion7();

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the operation.</summary>
    public Guid BulkOperationId { get; set; }

    /// <summary>Gets or sets the key of the entity.</summary>
    public string EntityType { get; set; } = string.Empty;

    /// <summary>Gets or sets the row number in the file.</summary>
    public int RowNumber { get; set; }

    /// <summary>Gets or sets the existing record the row matches.</summary>
    public Guid MatchedRecordId { get; set; }

    /// <summary>Gets or sets the duplicate key that matched.</summary>
    public string MatchKey { get; set; } = string.Empty;

    /// <summary>Gets or sets the JSON of the parsed values of the row.</summary>
    public string PayloadJson { get; set; } = "{}";

    /// <summary>Gets or sets the status, one of <see cref="BulkReviewStatuses"/>.</summary>
    public string Status { get; set; } = BulkReviewStatuses.Pending;

    /// <summary>Gets or sets when the review was resolved.</summary>
    public DateTime? ResolvedAt { get; set; }

    /// <summary>Gets or sets who resolved the review.</summary>
    public Guid? ResolvedBy { get; set; }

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
