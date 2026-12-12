// <copyright file="RebateAccrual.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Rebates;

/// <summary>
/// One calculation of an agreement, table "rebate_accruals" (Laravel "RebateAccrual"): the volume from the start of the agreement up
/// to the date, the rebate earned on it so far and the part of it that was not accrued yet (the amount of this row).
/// </summary>
public sealed class RebateAccrual : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RebateAccrual"/> class, accrued.
    /// </summary>
    /// <param name="agreementId">The agreement.</param>
    /// <param name="asOf">The calculation date.</param>
    /// <param name="baseAmount">The volume up to the date.</param>
    /// <param name="cumulativeRebate">The rebate earned up to the date.</param>
    /// <param name="rebateAmount">The part of the rebate not accrued before.</param>
    /// <param name="appliedRatePercent">The rate of the highest tier reached, or <see langword="null"/>.</param>
    /// <param name="accrualRunId">The accrual run that created the row, or <see langword="null"/> for a manual calculation.</param>
    public RebateAccrual(Guid agreementId, DateOnly asOf, decimal baseAmount, decimal cumulativeRebate, decimal rebateAmount, decimal? appliedRatePercent, Guid? accrualRunId)
    {
        AgreementId = agreementId;
        AsOf = asOf;
        BaseAmount = baseAmount;
        CumulativeRebate = cumulativeRebate;
        RebateAmount = rebateAmount;
        AppliedRatePercent = appliedRatePercent;
        AccrualRunId = accrualRunId;
        Status = RebateAccrualStatuses.Accrued;
    }

    /// <summary>Initializes a new instance of the <see cref="RebateAccrual"/> class for the persistence layer.</summary>
    private RebateAccrual()
    {
        Status = RebateAccrualStatuses.Accrued;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the agreement.</summary>
    public Guid AgreementId { get; }

    /// <summary>Gets the calculation date.</summary>
    public DateOnly AsOf { get; }

    /// <summary>Gets the volume up to the date.</summary>
    public decimal BaseAmount { get; }

    /// <summary>Gets the rebate earned up to the date.</summary>
    public decimal CumulativeRebate { get; }

    /// <summary>Gets the part of the rebate that was not accrued before: the amount of this row.</summary>
    public decimal RebateAmount { get; }

    /// <summary>Gets the rate of the highest tier reached.</summary>
    public decimal? AppliedRatePercent { get; }

    /// <summary>Gets the status.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the settlement that settled the accrual.</summary>
    public Guid? SettlementId { get; private set; }

    /// <summary>Gets the accrual run that created the accrual.</summary>
    public Guid? AccrualRunId { get; }

    /// <summary>Gets the ledger entry that booked the accrual.</summary>
    public Guid? JournalEntryId { get; private set; }

    /// <summary>Gets a value indicating whether the accrual is open: accrued and not settled.</summary>
    public bool IsOpen => string.Equals(Status, RebateAccrualStatuses.Accrued, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Records the ledger entry that booked the accrual.</summary>
    /// <param name="journalEntryId">The entry.</param>
    public void LinkJournalEntry(Guid? journalEntryId) => JournalEntryId = journalEntryId;

    /// <summary>Puts the accrual in a settlement proposal: it is no longer open until the proposal is executed or cancelled.</summary>
    /// <param name="settlementId">The settlement proposal.</param>
    public void Propose(Guid settlementId)
    {
        Status = RebateAccrualStatuses.Proposed;
        SettlementId = settlementId;
    }

    /// <summary>Takes the accrual out of a cancelled settlement proposal: it is open again.</summary>
    public void Reopen()
    {
        Status = RebateAccrualStatuses.Accrued;
        SettlementId = null;
    }

    /// <summary>Settles the accrual.</summary>
    /// <param name="settlementId">The settlement.</param>
    public void Settle(Guid settlementId)
    {
        Status = RebateAccrualStatuses.Settled;
        SettlementId = settlementId;
    }

    /// <summary>Cancels the accrual with its accrual run.</summary>
    public void Reverse() => Status = RebateAccrualStatuses.Reversed;
}
