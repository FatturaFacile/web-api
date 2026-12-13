// <copyright file="SddCollectionItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>One direct debit of a batch ("sdd_collection_items").</summary>
public sealed class SddCollectionItem : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the batch.</summary>
    public Guid BatchId { get; set; }

    /// <summary>Gets or sets the mandate.</summary>
    public Guid MandateId { get; set; }

    /// <summary>Gets or sets the receivable collected.</summary>
    public Guid ReceivableItemId { get; set; }

    /// <summary>Gets or sets the advance notice covering the debit.</summary>
    public Guid? PreNotificationId { get; set; }

    /// <summary>Gets or sets the amount.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the sequence type (FRST, RCUR, FNAL, OOFF).</summary>
    public string SequenceType { get; set; } = SddSequenceTypes.First;

    /// <summary>Gets or sets the end-to-end id.</summary>
    public string EndToEndId { get; set; } = string.Empty;

    /// <summary>Gets or sets the remittance information.</summary>
    public string? RemittanceInfo { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = SddCollectionItemStatuses.Pending;

    /// <summary>Gets or sets the return reason code.</summary>
    public string? ReturnReasonCode { get; set; }

    /// <summary>Gets or sets when the debit came back.</summary>
    public DateTime? ReturnedAt { get; set; }

    /// <summary>Gets or sets the mandate reference amendment the export announced, restored when the file is cancelled.</summary>
    public string? AnnouncedMandateReference { get; set; }

    /// <summary>Gets or sets the debtor IBAN amendment the export announced, restored when the file is cancelled.</summary>
    public string? AnnouncedDebtorIban { get; set; }

    /// <summary>Gets or sets the last collection date of the mandate before the export.</summary>
    public DateOnly? PriorCollectionDate { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
