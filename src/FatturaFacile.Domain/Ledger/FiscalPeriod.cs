// <copyright file="FiscalPeriod.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A fiscal (accounting) period (table "fiscal_periods", Laravel "Modules\GeneralLedger\Models\FiscalPeriod"): a regular period
/// (1 to 12) or the adjustment period (13) of a fiscal year. Its status follows <see cref="PeriodStatusMachine"/>; closing it locks
/// every subledger.
/// </summary>
public sealed class FiscalPeriod : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="FiscalPeriod"/> class.
    /// </summary>
    /// <param name="fiscalYearId">The fiscal year.</param>
    /// <param name="periodNumber">The number of the period, from 1 to 13.</param>
    /// <param name="periodName">The name.</param>
    /// <param name="startDate">The first day of the period.</param>
    /// <param name="endDate">The last day of the period, after the first one; the adjustment period may be a single day.</param>
    public FiscalPeriod(Guid fiscalYearId, int periodNumber, string periodName, DateOnly startDate, DateOnly endDate)
    {
        if (periodNumber is < FiscalCalendarRules.FirstPeriodNumber or > FiscalCalendarRules.AdjustmentPeriodNumber)
        {
            throw new ArgumentOutOfRangeException(nameof(periodNumber), periodNumber, "The period number must be between 1 and 13.");
        }

        if (endDate < startDate || (endDate == startDate && periodNumber != FiscalCalendarRules.AdjustmentPeriodNumber))
        {
            throw new ArgumentException("The end date must be after the start date.", nameof(endDate));
        }

        FiscalYearId = fiscalYearId;
        PeriodNumber = periodNumber;
        PeriodName = CatalogText.Required(periodName, FiscalCalendarRules.PeriodNameMaxLength, nameof(periodName));
        StartDate = startDate;
        EndDate = endDate;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the fiscal year the period belongs to.
    /// </summary>
    public Guid FiscalYearId { get; }

    /// <summary>
    /// Gets the number of the period (1 to 12 are the months, 13 is the adjustment period).
    /// </summary>
    public int PeriodNumber { get; }

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string PeriodName { get; }

    /// <summary>
    /// Gets the first day of the period.
    /// </summary>
    public DateOnly StartDate { get; }

    /// <summary>
    /// Gets the last day of the period.
    /// </summary>
    public DateOnly EndDate { get; }

    /// <summary>
    /// Gets the status, see <see cref="FiscalPeriodStatuses"/>.
    /// </summary>
    public string Status { get; private set; } = FiscalPeriodStatuses.Open;

    /// <summary>
    /// Gets the instant the fiduciary locked the period.
    /// </summary>
    public DateTime? FiduciaryLockedAt { get; private set; }

    /// <summary>
    /// Gets who locked the period for the fiduciary.
    /// </summary>
    public string? FiduciaryLockedBy { get; private set; }

    /// <summary>
    /// Gets the reason of the fiduciary lock.
    /// </summary>
    public string? FiduciaryLockReason { get; private set; }

    /// <summary>
    /// Gets the ledger of the period, as "statutory".
    /// </summary>
    public string LedgerType { get; private set; } = JournalTypes.StatutoryLedger;

    /// <summary>
    /// Gets the concurrency token: it changes with every change of the status or of the locks of the period, so that a posting
    /// that read the previous state is refused when it is saved.
    /// </summary>
    public long RowVersion { get; private set; }

    /// <summary>
    /// Gets the counter the postings advance, which makes them write the period row and be checked against <see cref="RowVersion"/>.
    /// </summary>
    public long PostingSequence { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the period is the special (adjustment) period of its year.
    /// </summary>
    public bool IsSpecial => PeriodNumber == FiscalCalendarRules.AdjustmentPeriodNumber;

    /// <summary>
    /// Gets a value indicating whether the period is soft closed.
    /// </summary>
    public bool IsSoftClosed => string.Equals(Status, FiscalPeriodStatuses.SoftClosed, StringComparison.Ordinal);

    /// <summary>
    /// Gets a value indicating whether the period is closed.
    /// </summary>
    public bool IsClosed => string.Equals(Status, FiscalPeriodStatuses.Closed, StringComparison.Ordinal);

    /// <summary>
    /// Gets a value indicating whether the fiduciary locked the period.
    /// </summary>
    public bool IsFiduciaryLocked => string.Equals(Status, FiscalPeriodStatuses.LockedByFiduciary, StringComparison.Ordinal) || FiduciaryLockedAt is not null;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Sets the ledger of the period.
    /// </summary>
    /// <param name="ledgerType">The ledger, as "statutory".</param>
    public void AssignLedger(string ledgerType) =>
        LedgerType = CatalogText.Required(ledgerType, JournalTypes.ClassifierMaxLength, nameof(ledgerType));

    /// <summary>
    /// Soft closes an open period. A period that is soft closed already is left as it is.
    /// </summary>
    /// <exception cref="InvalidOperationException">The period is neither open nor soft closed.</exception>
    public void SoftClose()
    {
        if (IsSoftClosed)
        {
            return;
        }

        if (!PeriodStatusMachine.CanTransition(Status, FiscalPeriodStatuses.SoftClosed))
        {
            throw new InvalidOperationException("Only an open period can be soft closed.");
        }

        MoveTo(FiscalPeriodStatuses.SoftClosed);
    }

    /// <summary>
    /// Closes the period.
    /// </summary>
    public void Close() => MoveTo(FiscalPeriodStatuses.Closed);

    /// <summary>
    /// Opens the period again.
    /// </summary>
    public void Reopen() => MoveTo(FiscalPeriodStatuses.Open);

    /// <summary>
    /// Records that the subledger locks of the period changed.
    /// </summary>
    public void RegisterLockChange() => RowVersion++;

    /// <summary>
    /// Records that a posting is written to the period.
    /// </summary>
    public void RecordPosting() => PostingSequence++;

    /// <summary>
    /// Locks the period for the fiduciary.
    /// </summary>
    /// <param name="at">The instant of the lock.</param>
    /// <param name="by">Who locked the period.</param>
    /// <param name="reason">The reason, if any.</param>
    public void LockByFiduciary(DateTime at, string by, string? reason)
    {
        FiduciaryLockedBy = CatalogText.Required(by, FiscalCalendarRules.PeriodNameMaxLength, nameof(by));
        FiduciaryLockReason = CatalogText.Optional(reason, FiscalCalendarRules.TaskNoteMaxLength, nameof(reason));
        MoveTo(FiscalPeriodStatuses.LockedByFiduciary);
        FiduciaryLockedAt = at;
    }

    private void MoveTo(string status)
    {
        Status = status;
        RowVersion++;
    }
}
