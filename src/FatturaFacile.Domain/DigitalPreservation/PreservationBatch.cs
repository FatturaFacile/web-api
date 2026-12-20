// <copyright file="PreservationBatch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DigitalPreservation;

/// <summary>A batch of the digital preservation archive: a preservation package of the document trust module chained and sealed under a regime and handed to a conservator.</summary>
public sealed class PreservationBatch : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the preservation package that holds the documents of the batch.</summary>
    public Guid PackageId { get; set; }

    /// <summary>Gets or sets the number of the batch, unique in the company.</summary>
    public string BatchNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the regime of the batch.</summary>
    public string Jurisdiction { get; set; } = PreservationJurisdictions.Italy;

    /// <summary>Gets or sets the class of documents the batch keeps.</summary>
    public string DocumentCategory { get; set; } = string.Empty;

    /// <summary>Gets or sets the first day of the period.</summary>
    public DateOnly PeriodFrom { get; set; }

    /// <summary>Gets or sets the last day of the period.</summary>
    public DateOnly PeriodTo { get; set; }

    /// <summary>Gets or sets the state.</summary>
    public string Status { get; set; } = PreservationBatchStatuses.Draft;

    /// <summary>Gets or sets the SHA-256 of the submission package (the sealed manifest).</summary>
    public string? PdvSha256 { get; set; }

    /// <summary>Gets or sets the SHA-256 of the archive package (the submission package chained to the previous batch).</summary>
    public string? PdaSha256 { get; set; }

    /// <summary>Gets or sets the Merkle root of the SHA-256 hashes of the files.</summary>
    public string? MerkleRootSha256 { get; set; }

    /// <summary>Gets or sets the archive hash of the batch sealed before this one.</summary>
    public string? PreviousBatchSha256 { get; set; }

    /// <summary>Gets or sets the reference the conservator gave to the batch.</summary>
    public string? ExternalConservatorId { get; set; }

    /// <summary>Gets or sets the receipt of the conservator.</summary>
    public string? RdvReceipt { get; set; }

    /// <summary>Gets or sets when the batch was sealed.</summary>
    public DateTime? SealedAt { get; set; }

    /// <summary>Gets or sets who sealed the batch.</summary>
    public Guid? SealedBy { get; set; }

    /// <summary>Gets or sets when the batch was handed to the conservator.</summary>
    public DateTime? DispatchedAt { get; set; }

    /// <summary>Gets or sets who dispatched the batch.</summary>
    public Guid? DispatchedBy { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
