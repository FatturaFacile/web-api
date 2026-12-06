// <copyright file="FinancialClosingRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The run of a year-end closing (table "financial_closing_runs", Laravel "Modules\GeneralLedger\Models\FinancialClosingRun"): the
/// result of the year and the closing journal it posted. Reopening the year marks the run reversed. The closing journal carries the
/// retained earnings line of the result, so "retained_earnings_journal_id" (which Laravel never writes) points to the same journal
/// when the year had a result.
/// </summary>
/// <param name="fiscalPeriodId">The period the closing entries were posted in.</param>
/// <param name="closingJournalId">The closing journal, if the year had anything to close.</param>
/// <param name="netIncomeAmount">The result of the year: positive for a profit, negative for a loss.</param>
/// <param name="executedBy">The user who closed the year.</param>
/// <param name="executedAt">The instant of the closing.</param>
public sealed class FinancialClosingRun(Guid fiscalPeriodId, Guid? closingJournalId, decimal netIncomeAmount, Guid executedBy, DateTime executedAt)
    : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// The closing type of the year-end closing.
    /// </summary>
    public const string YearEndType = "year_end";

    /// <summary>
    /// The status of a run whose closing stands.
    /// </summary>
    public const string CompletedStatus = "completed";

    /// <summary>
    /// The status of a run whose closing was reversed when the year was reopened.
    /// </summary>
    public const string ReversedStatus = "reversed";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the period the closing entries were posted in.
    /// </summary>
    public Guid FiscalPeriodId { get; } = fiscalPeriodId;

    /// <summary>
    /// Gets the closing type.
    /// </summary>
    public string ClosingType { get; } = YearEndType;

    /// <summary>
    /// Gets the status of the run.
    /// </summary>
    public string Status { get; private set; } = CompletedStatus;

    /// <summary>
    /// Gets the closing journal, if the year had anything to close.
    /// </summary>
    public Guid? ClosingJournalId { get; } = closingJournalId;

    /// <summary>
    /// Gets the journal that moved the result of the year to retained earnings, when the year had a result.
    /// </summary>
    public Guid? RetainedEarningsJournalId { get; private set; }

    /// <summary>
    /// Gets the result of the year.
    /// </summary>
    public decimal NetIncomeAmount { get; } = netIncomeAmount;

    /// <summary>
    /// Gets the user who closed the year.
    /// </summary>
    public Guid ExecutedBy { get; } = executedBy;

    /// <summary>
    /// Gets the instant of the closing.
    /// </summary>
    public DateTime ExecutedAt { get; } = executedAt;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Records the journal that moved the result of the year to retained earnings.
    /// </summary>
    /// <param name="journalId">The journal, or <see langword="null"/> when the year had no result.</param>
    public void LinkRetainedEarnings(Guid? journalId) => RetainedEarningsJournalId = journalId;

    /// <summary>
    /// Marks the run reversed.
    /// </summary>
    public void MarkReversed() => Status = ReversedStatus;
}
