// <copyright file="FiscalCalendarErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Ledger.FiscalYears;

/// <summary>
/// The errors of the fiscal calendar (Laravel "LedgerConflictException" of "PeriodClosingService" and
/// "PeriodCloseChecklistService"). The codes are the keys under "problems" in the translations; the placeholders are ":year",
/// ":period", ":count", ":issues", ":stage" and ":previous".
/// </summary>
public static class FiscalCalendarErrors
{
    /// <summary>
    /// The code of a fiscal year that does not exist (or belongs to another tenant or company).
    /// </summary>
    public const string YearNotFound = "ledger_fiscal_year_not_found";

    /// <summary>
    /// The code of a fiscal period that does not exist (or belongs to another tenant or company).
    /// </summary>
    public const string PeriodNotFound = "ledger_fiscal_period_not_found";

    /// <summary>
    /// The code of a close task that does not exist in the period.
    /// </summary>
    public const string TaskNotFound = "ledger_period_close_task_not_found";

    /// <summary>
    /// The code of a year-end stage that is not one of the four stages.
    /// </summary>
    public const string StageNotFound = "ledger_closing_stage_not_found";

    /// <summary>
    /// The code of a year without the period that receives the closing entries.
    /// </summary>
    public const string ClosingPeriodNotFound = "ledger_closing_period_not_found";

    /// <summary>
    /// The code of a period that cannot be closed because the checklist has blocking items.
    /// </summary>
    public const string PeriodCloseBlocked = "ledger_period_close_blocked";

    /// <summary>
    /// The code of a period that cannot be reopened because its year is closed.
    /// </summary>
    public const string PeriodYearClosed = "ledger_period_year_closed";

    /// <summary>
    /// The code of a period whose checklist cannot change because the period is closed.
    /// </summary>
    public const string PeriodChecklistLocked = "ledger_period_checklist_locked";

    /// <summary>
    /// The code of a year that is closed already.
    /// </summary>
    public const string YearAlreadyClosed = "ledger_year_already_closed";

    /// <summary>
    /// The code of a year that cannot be closed because periods are still open.
    /// </summary>
    public const string YearPeriodsOpen = "ledger_year_periods_open";

    /// <summary>
    /// The code of a year that cannot be reopened because the general assembly approved it.
    /// </summary>
    public const string YearApprovedAtAgm = "ledger_year_approved_at_agm";

    /// <summary>
    /// The code of a year that cannot be reopened because it is not closed.
    /// </summary>
    public const string YearNotClosed = "ledger_year_not_closed";

    /// <summary>
    /// The code of a year that cannot be approved at the general assembly before it is closed.
    /// </summary>
    public const string YearNotClosedForAgm = "ledger_year_not_closed_for_agm";

    /// <summary>
    /// The code of a year whose balances cannot be carried forward before it is closed.
    /// </summary>
    public const string YearNotClosedForCarryForward = "ledger_year_not_closed_for_carry_forward";

    /// <summary>
    /// The code of a workflow stage that cannot run before an earlier stage is completed.
    /// </summary>
    public const string StageOutOfOrder = "ledger_closing_stage_out_of_order";

    /// <summary>
    /// Builds the error of a fiscal year that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException YearMissing() =>
        new(YearNotFound, "The fiscal year does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of a fiscal period that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException PeriodMissing() =>
        new(PeriodNotFound, "The fiscal period does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of a close task that does not exist in the period.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException TaskMissing() =>
        new(TaskNotFound, "The close task does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of a year-end stage that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException StageMissing() =>
        new(StageNotFound, "The closing stage does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of a year without the period 13 or 12 that receives the closing entries.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException ClosingPeriodMissing() =>
        new(ClosingPeriodNotFound, "The fiscal year has no period 12 or 13 to receive the closing entries.", parameters: null);

    /// <summary>
    /// Builds the error of a period that cannot be closed.
    /// </summary>
    /// <param name="periodName">The period name.</param>
    /// <param name="issues">The messages of the blocking items.</param>
    /// <returns>The error (409).</returns>
    public static ConflictException CloseBlocked(string periodName, IReadOnlyCollection<string> issues)
    {
        ArgumentNullException.ThrowIfNull(issues);
        var joined = string.Join(' ', issues);
        return new ConflictException(
            PeriodCloseBlocked,
            $"Cannot close fiscal period [{periodName}]: {joined}",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["period"] = periodName, ["issues"] = joined });
    }

    /// <summary>
    /// Builds the error of a period that cannot be reopened because its year is closed.
    /// </summary>
    /// <param name="periodName">The period name.</param>
    /// <param name="yearCode">The year code.</param>
    /// <returns>The error (409).</returns>
    public static ConflictException PeriodYearIsClosed(string periodName, string yearCode) =>
        new(
            PeriodYearClosed,
            $"Cannot reopen fiscal period [{periodName}]: parent fiscal year [{yearCode}] is closed.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["period"] = periodName, ["year"] = yearCode });

    /// <summary>
    /// Builds the error of a checklist that cannot change because its period is closed.
    /// </summary>
    /// <param name="periodName">The period name.</param>
    /// <returns>The error (409).</returns>
    public static ConflictException ChecklistLocked(string periodName) =>
        new(
            PeriodChecklistLocked,
            $"Fiscal period [{periodName}] is closed: its checklist cannot change.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["period"] = periodName });

    /// <summary>
    /// Builds the error of a year that is closed already.
    /// </summary>
    /// <param name="yearCode">The year code.</param>
    /// <returns>The error (409).</returns>
    public static ConflictException AlreadyClosed(string yearCode) =>
        new(YearAlreadyClosed, $"Fiscal year [{yearCode}] is already closed.", Year(yearCode));

    /// <summary>
    /// Builds the error of a year that still has open periods.
    /// </summary>
    /// <param name="yearCode">The year code.</param>
    /// <param name="openPeriods">The number of open periods.</param>
    /// <returns>The error (409).</returns>
    public static ConflictException PeriodsStillOpen(string yearCode, int openPeriods) =>
        new(
            YearPeriodsOpen,
            $"Cannot close fiscal year [{yearCode}]: {openPeriods.ToString(CultureInfo.InvariantCulture)} fiscal periods are still open.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["year"] = yearCode, ["count"] = openPeriods });

    /// <summary>
    /// Builds the error of a year that cannot be reopened because the general assembly approved it.
    /// </summary>
    /// <param name="yearCode">The year code.</param>
    /// <returns>The error (409).</returns>
    public static ConflictException ApprovedAtAgm(string yearCode) =>
        new(
            YearApprovedAtAgm,
            $"Cannot reopen fiscal year [{yearCode}]: financial statements have already been approved by the General Assembly (CO Art. 958c / 698).",
            Year(yearCode));

    /// <summary>
    /// Builds the error of a year that is reopened although it is not closed.
    /// </summary>
    /// <param name="yearCode">The year code.</param>
    /// <returns>The error (409).</returns>
    public static ConflictException NotClosed(string yearCode) =>
        new(YearNotClosed, $"Fiscal year [{yearCode}] is not closed.", Year(yearCode));

    /// <summary>
    /// Builds the error of a year approved at the general assembly before it is closed.
    /// </summary>
    /// <param name="yearCode">The year code.</param>
    /// <returns>The error (409).</returns>
    public static ConflictException NotClosedForAgm(string yearCode) =>
        new(YearNotClosedForAgm, $"Fiscal year [{yearCode}] must be closed before General Assembly (AGM) approval.", Year(yearCode));

    /// <summary>
    /// Builds the error of a year whose balances are carried forward before it is closed.
    /// </summary>
    /// <param name="yearCode">The year code.</param>
    /// <returns>The error (409).</returns>
    public static ConflictException NotClosedForCarryForward(string yearCode) =>
        new(YearNotClosedForCarryForward, $"Fiscal year [{yearCode}] must be closed before carrying its balances forward.", Year(yearCode));

    /// <summary>
    /// Builds the error of a workflow stage that runs before an earlier one.
    /// </summary>
    /// <param name="yearCode">The year code.</param>
    /// <param name="stage">The stage that was asked.</param>
    /// <param name="previous">The earlier stage that is not completed.</param>
    /// <returns>The error (409).</returns>
    public static ConflictException OutOfOrder(string yearCode, int stage, int previous) =>
        new(
            StageOutOfOrder,
            $"Stage {stage.ToString(CultureInfo.InvariantCulture)} of the closing of fiscal year [{yearCode}] cannot run before stage {previous.ToString(CultureInfo.InvariantCulture)} is completed.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["year"] = yearCode, ["stage"] = stage, ["previous"] = previous });

    private static Dictionary<string, object?> Year(string yearCode) =>
        new(StringComparer.Ordinal) { ["year"] = yearCode };
}
