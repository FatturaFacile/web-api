// <copyright file="FiscalYear.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A fiscal year (table "fiscal_years", Laravel "Modules\GeneralLedger\Models\FiscalYear"): the accounting year of a company, split
/// in fiscal periods. A closed year can be reopened until the general assembly (AGM) approves it; the approval locks it for good.
/// </summary>
public sealed class FiscalYear : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="FiscalYear"/> class.
    /// </summary>
    /// <param name="yearCode">The year code (for example "FY2026").</param>
    /// <param name="startDate">The first day of the year.</param>
    /// <param name="endDate">The last day of the year, after the first one.</param>
    public FiscalYear(string yearCode, DateOnly startDate, DateOnly endDate)
    {
        if (endDate <= startDate)
        {
            throw new ArgumentException("The end date must be after the start date.", nameof(endDate));
        }

        YearCode = CatalogText.Required(yearCode, FiscalCalendarRules.YearCodeMaxLength, nameof(yearCode));
        StartDate = startDate;
        EndDate = endDate;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the year code.
    /// </summary>
    public string YearCode { get; }

    /// <summary>
    /// Gets the first day of the year.
    /// </summary>
    public DateOnly StartDate { get; }

    /// <summary>
    /// Gets the last day of the year.
    /// </summary>
    public DateOnly EndDate { get; }

    /// <summary>
    /// Gets the status, see <see cref="FiscalYearStatuses"/>.
    /// </summary>
    public string Status { get; private set; } = FiscalYearStatuses.Open;

    /// <summary>
    /// Gets a value indicating whether the year is locked (closed, or approved at the AGM).
    /// </summary>
    public bool IsLocked { get; private set; }

    /// <summary>
    /// Gets the instant the year was closed.
    /// </summary>
    public DateTime? ClosedAt { get; private set; }

    /// <summary>
    /// Gets the user who closed the year.
    /// </summary>
    public Guid? ClosedBy { get; private set; }

    /// <summary>
    /// Gets the instant the year was last reopened.
    /// </summary>
    public DateTime? ReopenedAt { get; private set; }

    /// <summary>
    /// Gets the user who last reopened the year.
    /// </summary>
    public Guid? ReopenedBy { get; private set; }

    /// <summary>
    /// Gets the reason the year was last reopened.
    /// </summary>
    public string? ReopenReason { get; private set; }

    /// <summary>
    /// Gets the instant the general assembly approved the year.
    /// </summary>
    public DateTime? AgmApprovedAt { get; private set; }

    /// <summary>
    /// Gets the user who recorded the approval.
    /// </summary>
    public Guid? AgmApprovedBy { get; private set; }

    /// <summary>
    /// Gets the reference of the AGM resolution.
    /// </summary>
    public string? AgmResolutionReference { get; private set; }

    /// <summary>
    /// Gets the ledger of the year, as "statutory".
    /// </summary>
    public string LedgerType { get; private set; } = JournalTypes.StatutoryLedger;

    /// <summary>
    /// Gets the fiscal calendar the year was opened with, when it was opened from a calendar.
    /// </summary>
    public Guid? CalendarId { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the year is closed.
    /// </summary>
    public bool IsClosed => string.Equals(Status, FiscalYearStatuses.Closed, StringComparison.Ordinal);

    /// <summary>
    /// Gets a value indicating whether the general assembly approved the year.
    /// </summary>
    public bool IsApprovedAtAgm => AgmApprovedAt is not null;

    /// <summary>
    /// Gets a value indicating whether the year starts on 1 January and ends on 31 December of the same year.
    /// </summary>
    public bool IsCalendarYear => StartDate is { Month: 1, Day: 1 } && EndDate is { Month: 12, Day: 31 } && StartDate.Year == EndDate.Year;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Sets the ledger of the year and the calendar that defines its periods.
    /// </summary>
    /// <param name="ledgerType">The ledger, as "statutory".</param>
    /// <param name="calendarId">The fiscal calendar, if any.</param>
    public void AssignCalendar(string ledgerType, Guid? calendarId)
    {
        LedgerType = CatalogText.Required(ledgerType, JournalTypes.ClassifierMaxLength, nameof(ledgerType));
        CalendarId = calendarId;
    }

    /// <summary>
    /// Closes the year and locks it.
    /// </summary>
    /// <param name="at">The instant of the closing.</param>
    /// <param name="by">The user who closes the year.</param>
    public void Close(DateTime at, Guid by)
    {
        Status = FiscalYearStatuses.Closed;
        IsLocked = true;
        ClosedAt = at;
        ClosedBy = by;
    }

    /// <summary>
    /// Opens a closed year again, before the general assembly approves it, and records why.
    /// </summary>
    /// <param name="at">The instant of the reopening.</param>
    /// <param name="by">The user who reopens the year.</param>
    /// <param name="reason">The reason.</param>
    public void Reopen(DateTime at, Guid by, string reason)
    {
        ReopenReason = CatalogText.Required(reason, FiscalCalendarRules.ReopenReasonMaxLength, nameof(reason));
        Status = FiscalYearStatuses.Open;
        IsLocked = false;
        ReopenedAt = at;
        ReopenedBy = by;
    }

    /// <summary>
    /// Records the approval of the closed year at the general assembly and locks the year against reopening.
    /// </summary>
    /// <param name="at">The instant of the approval.</param>
    /// <param name="by">The user who records the approval.</param>
    /// <param name="resolutionReference">The reference of the resolution, if any.</param>
    public void ApproveAtAgm(DateTime at, Guid by, string? resolutionReference)
    {
        AgmResolutionReference = CatalogText.Optional(resolutionReference, FiscalCalendarRules.ResolutionReferenceMaxLength, nameof(resolutionReference));
        IsLocked = true;
        AgmApprovedAt = at;
        AgmApprovedBy = by;
    }
}
