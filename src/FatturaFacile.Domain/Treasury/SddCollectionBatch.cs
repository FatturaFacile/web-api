// <copyright file="SddCollectionBatch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>A collection batch: open receivables of one scheme collected on one date ("sdd_collection_batches").</summary>
public sealed class SddCollectionBatch : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the creditor bank account.</summary>
    public Guid BankAccountId { get; set; }

    /// <summary>Gets or sets the reference.</summary>
    public string BatchReference { get; set; } = string.Empty;

    /// <summary>Gets or sets CORE or B2B.</summary>
    public string Scheme { get; set; } = SddSchemes.Core;

    /// <summary>Gets or sets the requested collection date.</summary>
    public DateOnly CollectionDate { get; set; }

    /// <summary>Gets or sets the SEPA creditor identifier.</summary>
    public string CreditorIdentifier { get; set; } = string.Empty;

    /// <summary>Gets or sets the CBI identifier of the initiating party.</summary>
    public string? CbiCuc { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = SddBatchStatuses.Draft;

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the number of debits.</summary>
    public int ItemsCount { get; set; }

    /// <summary>Gets or sets the total amount.</summary>
    public decimal TotalAmount { get; set; }

    /// <summary>Gets or sets the message id of the exported file.</summary>
    public string? MessageId { get; set; }

    /// <summary>Gets or sets the exported pain.008 file.</summary>
    public string? XmlContent { get; set; }

    /// <summary>Gets or sets the SHA-256 of the file.</summary>
    public string? XmlSha256 { get; set; }

    /// <summary>Gets or sets a value indicating whether the batch is released from the advance notices.</summary>
    public bool PrenotificationWaived { get; set; }

    /// <summary>Gets or sets when the file was built.</summary>
    public DateTime? ExportedAt { get; set; }

    /// <summary>Gets or sets when the file was sent to the bank.</summary>
    public DateTime? SubmittedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
