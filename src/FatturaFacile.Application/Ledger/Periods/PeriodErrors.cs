// <copyright file="PeriodErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// The errors of the accounting periods. Each code is also the translation key of the message.
/// </summary>
public static class PeriodErrors
{
    /// <summary>
    /// A closed period is reopened without a reason.
    /// </summary>
    public const string ReasonRequired = "period.reopen.reasonRequired";

    /// <summary>
    /// The reason of a reopening is too short or too long.
    /// </summary>
    public const string ReasonLength = "period.reopen.reasonLength";

    /// <summary>
    /// A period is reopened although the next fiscal year has postings.
    /// </summary>
    public const string NextYearPosted = "period.reopen.nextYearPosted";

    /// <summary>
    /// A year-end close is reversed although the next fiscal year has postings.
    /// </summary>
    public const string ReversalBlocked = "period.yearEnd.reversalBlocked";

    /// <summary>
    /// A subledger is still open.
    /// </summary>
    public const string SubledgerOpen = "period.close.subledgerOpen";

    /// <summary>
    /// Open items in foreign currency are not revalued.
    /// </summary>
    public const string RevaluationRequired = "period.close.revaluationRequired";

    /// <summary>
    /// A status change that the state machine does not allow.
    /// </summary>
    public const string InvalidTransition = "period.transition.invalid";

    /// <summary>
    /// A fiscal year shares days with another one of the same ledger.
    /// </summary>
    public const string YearOverlap = "period.year.overlap";

    /// <summary>
    /// A period shares days with another regular period, or repeats its number.
    /// </summary>
    public const string PeriodOverlap = "period.overlap";

    /// <summary>
    /// The fiscal calendar does not exist.
    /// </summary>
    public const string CalendarNotFound = "period.calendar.notFound";

    /// <summary>
    /// The subledger module is unknown.
    /// </summary>
    public const string SubledgerUnknown = "period.subledger.unknown";

    /// <summary>
    /// Builds the error of a posting that a period refuses.
    /// </summary>
    /// <param name="periodName">The name of the period.</param>
    /// <param name="date">The posting date.</param>
    /// <returns>The error (409).</returns>
    public static PeriodLockedException PostingRefused(string periodName, DateOnly date) =>
        new(JournalErrors.PeriodField, $"Fiscal period [{periodName}] is locked: nothing can be posted on {LedgerDateFormat.Day(date)}.");

    /// <summary>
    /// Builds the error of a reopening without reason.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static RequestValidationException MissingReason() =>
        RequestValidationException.ForKey(ReasonRequired, "reason", "A reason is required to reopen a closed period.");

    /// <summary>
    /// Builds the error of a reason out of range.
    /// </summary>
    /// <param name="min">The shortest reason.</param>
    /// <param name="max">The longest reason.</param>
    /// <returns>The error (422).</returns>
    public static RequestValidationException BadReason(int min, int max) =>
        RequestValidationException.ForKey(ReasonLength, "reason", string.Create(System.Globalization.CultureInfo.InvariantCulture, $"The reason must be between {min} and {max} characters."));

    /// <summary>
    /// Builds the error of a reopening that the postings of the next year block.
    /// </summary>
    /// <returns>The error (409).</returns>
    public static ConflictException NextYearHasPostings() =>
        new(NextYearPosted, "The next fiscal year already has postings beyond its opening entries.");

    /// <summary>
    /// Builds the error of a reversal of the year-end close that the postings of the next year block.
    /// </summary>
    /// <returns>The error (409).</returns>
    public static ConflictException YearEndCannotBeReversed() =>
        new(ReversalBlocked, "The year-end close cannot be reversed: the next fiscal year has postings beyond its opening entries.");

    /// <summary>
    /// Builds the error of open subledgers.
    /// </summary>
    /// <param name="subledgers">The open subledger modules.</param>
    /// <returns>The error (409).</returns>
    public static ConflictException OpenSubledgers(IReadOnlyCollection<string> subledgers)
    {
        ArgumentNullException.ThrowIfNull(subledgers);
        var names = string.Join(", ", subledgers);
        return new ConflictException(
            SubledgerOpen,
            $"Close the subledgers first: {names}.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["subledgers"] = names });
    }

    /// <summary>
    /// Builds the error of a missing currency revaluation.
    /// </summary>
    /// <returns>The error (409).</returns>
    public static ConflictException RevaluationMissing() =>
        new(RevaluationRequired, "Revalue the open items in foreign currency at the year end before closing the year.");

    /// <summary>
    /// Builds the error of a status change that is not allowed.
    /// </summary>
    /// <param name="periodName">The name of the period.</param>
    /// <param name="status">The current status.</param>
    /// <returns>The error (409).</returns>
    public static ConflictException Transition(string periodName, string status) =>
        new(
            InvalidTransition,
            $"Fiscal period [{periodName}] in status [{status}] does not allow this change.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["name"] = periodName, ["status"] = status });

    /// <summary>
    /// Builds the error of a fiscal year that overlaps another one.
    /// </summary>
    /// <returns>The error (409).</returns>
    public static ConflictException OverlappingYear() =>
        new(YearOverlap, "A fiscal year of this ledger already covers some of these days.");

    /// <summary>
    /// Builds the error of a period that overlaps or repeats another one.
    /// </summary>
    /// <returns>The error (409).</returns>
    public static ConflictException OverlappingPeriod() =>
        new(PeriodOverlap, "The fiscal year already has a period with this number or these days.");

    /// <summary>
    /// Builds the error of a calendar that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException CalendarMissing() =>
        new(CalendarNotFound, "The fiscal calendar does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of an unknown subledger module.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static RequestValidationException UnknownSubledger() =>
        RequestValidationException.ForKey(SubledgerUnknown, "subledger", "The subledger is not known.");
}
