// <copyright file="FiscalPeriod.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A fiscal period (table "fiscal_periods", Laravel "Modules\GeneralLedger\Models\FiscalPeriod"): a month (1 to 12) or the
/// adjustment period (13) of a fiscal year. Closing it locks every subledger.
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
    /// <param name="endDate">The last day of the period, after the first one.</param>
    public FiscalPeriod(Guid fiscalYearId, int periodNumber, string periodName, DateOnly startDate, DateOnly endDate)
    {
        if (periodNumber is < FiscalCalendarRules.FirstPeriodNumber or > FiscalCalendarRules.AdjustmentPeriodNumber)
        {
            throw new ArgumentOutOfRangeException(nameof(periodNumber), periodNumber, "The period number must be between 1 and 13.");
        }

        if (endDate <= startDate)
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
    /// Closes the period.
    /// </summary>
    public void Close() => Status = FiscalPeriodStatuses.Closed;

    /// <summary>
    /// Opens the period again.
    /// </summary>
    public void Reopen() => Status = FiscalPeriodStatuses.Open;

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
        Status = FiscalPeriodStatuses.LockedByFiduciary;
        FiduciaryLockedAt = at;
    }
}
