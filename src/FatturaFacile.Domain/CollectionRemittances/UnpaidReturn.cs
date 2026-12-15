// <copyright file="UnpaidReturn.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CollectionRemittances;

/// <summary>A receivable the bank returned unpaid (Ri.Ba. unpaid, SEPA R-transaction, LSV+ rejection).</summary>
public sealed class UnpaidReturn : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the remittance.</summary>
    public Guid BatchId { get; set; }

    /// <summary>Gets or sets the remitted receivable.</summary>
    public Guid ItemId { get; set; }

    /// <summary>Gets or sets the installment that came back.</summary>
    public Guid OriginalInstallmentId { get; set; }

    /// <summary>Gets or sets the customer.</summary>
    public Guid CustomerId { get; set; }

    /// <summary>Gets or sets the kind of return.</summary>
    public string ReturnType { get; set; } = "UNPAID_RIBA";

    /// <summary>Gets or sets the SEPA R-transaction.</summary>
    public string? RTransaction { get; set; }

    /// <summary>Gets or sets the ISO 20022 reason.</summary>
    public string ReasonCode { get; set; } = "NARR";

    /// <summary>Gets or sets the code list of the reason given by the bank.</summary>
    public string ReasonSource { get; set; } = "ISO";

    /// <summary>Gets or sets the day of the return.</summary>
    public DateOnly ReturnDate { get; set; }

    /// <summary>Gets or sets the amount returned.</summary>
    public decimal OriginalAmount { get; set; }

    /// <summary>Gets or sets the charges of the bank.</summary>
    public decimal BankCharges { get; set; }

    /// <summary>Gets or sets the expenses charged again to the customer.</summary>
    public decimal PenaltyRebill { get; set; }

    /// <summary>Gets or sets the reopened receivable.</summary>
    public Guid? ReopenedInstallmentId { get; set; }

    /// <summary>Gets or sets the expense recovery debit note.</summary>
    public Guid? PenaltyDebitNoteId { get; set; }

    /// <summary>Gets or sets the journal entry.</summary>
    public Guid? JournalEntryId { get; set; }

    /// <summary>Gets or sets how the return arrived (MANUAL, CBI, LSV, CAMT054, PAIN002).</summary>
    public string InputChannel { get; set; } = "MANUAL";

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
