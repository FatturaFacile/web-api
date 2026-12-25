// <copyright file="CustomsLedgerPosting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Customs;

/// <summary>The ledger state of an assessment decision ("customs_ledger_postings"), one per decision.</summary>
public sealed class CustomsLedgerPosting : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the decision.</summary>
    public Guid AssessmentDecisionId { get; set; }

    /// <summary>Gets or sets the status, see <see cref="CustomsLedgerPostingStatuses"/>.</summary>
    public string Status { get; set; } = CustomsLedgerPostingStatuses.Pending;

    /// <summary>Gets or sets the journal entry; none when a corrected version does not change the amounts.</summary>
    public Guid? JournalEntryId { get; set; }

    /// <summary>Gets or sets the posting date.</summary>
    public DateOnly PostingDate { get; set; }

    /// <summary>Gets or sets the duty.</summary>
    public decimal DutyAmount { get; set; }

    /// <summary>Gets or sets the VAT.</summary>
    public decimal VatAmount { get; set; }

    /// <summary>Gets or sets why the decision could not be posted.</summary>
    public string? FailureReason { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
