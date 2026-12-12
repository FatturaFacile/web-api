// <copyright file="RebateAccrualRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Rebates;

/// <summary>
/// The periodic accrual of a supplier rebate, table "rebate_accrual_runs" (Laravel "RebateAccrualRun"): it covers one accrual period
/// of the agreement and books the rebate gained since the previous runs.
/// </summary>
public sealed class RebateAccrualRun : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The longest reversal reason.</summary>
    public const int ReasonMaxLength = 200;

    /// <summary>
    /// Initializes a new instance of the <see cref="RebateAccrualRun"/> class, posted.
    /// </summary>
    /// <param name="agreementId">The agreement.</param>
    /// <param name="periodStart">The first day of the period.</param>
    /// <param name="periodEnd">The last day of the period.</param>
    public RebateAccrualRun(Guid agreementId, DateOnly periodStart, DateOnly periodEnd)
    {
        AgreementId = agreementId;
        PeriodStart = periodStart;
        PeriodEnd = periodEnd;
        Status = RebateAccrualRunStatuses.Posted;
    }

    /// <summary>Initializes a new instance of the <see cref="RebateAccrualRun"/> class for the persistence layer.</summary>
    private RebateAccrualRun()
    {
        Status = RebateAccrualRunStatuses.Posted;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the agreement.</summary>
    public Guid AgreementId { get; }

    /// <summary>Gets the first day of the period.</summary>
    public DateOnly PeriodStart { get; }

    /// <summary>Gets the last day of the period.</summary>
    public DateOnly PeriodEnd { get; }

    /// <summary>Gets the status.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the qualifying volume at the end of the period.</summary>
    public decimal BaseAmount { get; private set; }

    /// <summary>Gets the rebate earned at the end of the period.</summary>
    public decimal CumulativeRebate { get; private set; }

    /// <summary>Gets the rebate accrued by the run.</summary>
    public decimal DeltaAmount { get; private set; }

    /// <summary>Gets the ledger entry that booked the accrual.</summary>
    public Guid? JournalEntryId { get; private set; }

    /// <summary>Gets the ledger entry that reversed the accrual.</summary>
    public Guid? ReversalJournalEntryId { get; private set; }

    /// <summary>Gets when the run was reversed.</summary>
    public DateTime? ReversedAt { get; private set; }

    /// <summary>Gets why the run was reversed.</summary>
    public string? ReversalReason { get; private set; }

    /// <summary>Gets a value indicating whether the run is posted.</summary>
    public bool IsPosted => string.Equals(Status, RebateAccrualRunStatuses.Posted, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Records the result of the run.</summary>
    /// <param name="baseAmount">The qualifying volume.</param>
    /// <param name="cumulativeRebate">The rebate earned.</param>
    /// <param name="deltaAmount">The rebate accrued by the run.</param>
    /// <param name="journalEntryId">The ledger entry, or <see langword="null"/> when the agreement has no accounts.</param>
    public void Record(decimal baseAmount, decimal cumulativeRebate, decimal deltaAmount, Guid? journalEntryId)
    {
        BaseAmount = baseAmount;
        CumulativeRebate = cumulativeRebate;
        DeltaAmount = deltaAmount;
        JournalEntryId = journalEntryId;
    }

    /// <summary>Reverses the run.</summary>
    /// <param name="at">When.</param>
    /// <param name="reason">Why.</param>
    /// <param name="reversalJournalEntryId">The reversal entry, or <see langword="null"/> when the run booked nothing.</param>
    public void Reverse(DateTime at, string reason, Guid? reversalJournalEntryId)
    {
        Status = RebateAccrualRunStatuses.Reversed;
        ReversedAt = at;
        ReversalReason = CatalogText.Required(reason, ReasonMaxLength, nameof(reason));
        ReversalJournalEntryId = reversalJournalEntryId;
    }
}
