// <copyright file="CollectionRemittanceItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CollectionRemittances;

/// <summary>
/// One receivable of a remittance, the Laravel table "collection_remittance_items".
/// </summary>
public sealed class CollectionRemittanceItem : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the remittance.</summary>
    public Guid BatchId { get; set; }

    /// <summary>Gets or sets the installment.</summary>
    public Guid InstallmentId { get; set; }

    /// <summary>Gets or sets the customer.</summary>
    public Guid CustomerId { get; set; }

    /// <summary>Gets or sets the mandate of a direct debit.</summary>
    public Guid? MandateId { get; set; }

    /// <summary>Gets or sets the amount.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the advanced amount.</summary>
    public decimal AdvanceAmount { get; set; }

    /// <summary>Gets or sets the fee.</summary>
    public decimal FeeAmount { get; set; }

    /// <summary>Gets or sets the end of the refund window of the debtor.</summary>
    public DateOnly? RefundWindowEndsAt { get; set; }

    /// <summary>Gets or sets the due date.</summary>
    public DateOnly DueDate { get; set; }

    /// <summary>Gets or sets the sequence type of a direct debit.</summary>
    public string? SequenceType { get; set; }

    /// <summary>Gets or sets the end to end identifier.</summary>
    public string? EndToEndId { get; set; }

    /// <summary>Gets or sets the QR reference.</summary>
    public string? QrrReference { get; set; }

    /// <summary>Gets or sets the status, one of <see cref="CollectionItemStatuses"/>.</summary>
    public string Status { get; set; } = CollectionItemStatuses.Pending;

    /// <summary>Gets or sets the settlement time.</summary>
    public DateTime? SettledAt { get; set; }

    /// <summary>Gets or sets the journal entry of the settlement.</summary>
    public Guid? SettlementJournalEntryId { get; set; }

    /// <summary>Gets or sets the reference of the mandate used.</summary>
    public string? MandateReference { get; set; }

    /// <summary>Gets or sets the account of the debtor.</summary>
    public string? DebtorIban { get; set; }

    /// <summary>Gets or sets the ABI of the debtor bank.</summary>
    public string? DebtorAbi { get; set; }

    /// <summary>Gets or sets the CAB of the debtor branch.</summary>
    public string? DebtorCab { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
