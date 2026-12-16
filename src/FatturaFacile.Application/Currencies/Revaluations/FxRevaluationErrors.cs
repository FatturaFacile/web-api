// <copyright file="FxRevaluationErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Currencies.Revaluations;

/// <summary>The refusals of the period-end revaluation.</summary>
public static class FxRevaluationErrors
{
    /// <summary>The code of an unknown revaluation.</summary>
    public const string NotFoundCode = "currency_revaluation_not_found";

    /// <summary>The code of a period with nothing to revalue.</summary>
    public const string NothingToRevalueCode = "currency_nothing_to_revalue";

    /// <summary>The code of a day that does not close the period.</summary>
    public const string PeriodEndInvalidCode = "currency_period_end_invalid";

    /// <summary>The code of a revaluation already posted.</summary>
    public const string AlreadyPostedCode = "currency_revaluation_already_posted";

    /// <summary>The code of a revaluation already reversed.</summary>
    public const string AlreadyReversedCode = "currency_revaluation_already_reversed";

    /// <summary>The code of a day already revalued.</summary>
    public const string PeriodConflictCode = "currency_revaluation_period_conflict";

    /// <summary>The code of a revaluation that was not posted.</summary>
    public const string NotPostedCode = "currency_revaluation_not_posted";

    /// <summary>The code of a reversal date that is not after the period end.</summary>
    public const string ReversalDateInvalidCode = "currency_reversal_date_invalid";

    /// <summary>The code of a line without a ledger account.</summary>
    public const string LineAccountMissingCode = "currency_fx_account_missing";

    /// <summary>Unknown revaluation.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException NotFound() => new(NotFoundCode, "The revaluation does not exist.", parameters: null);

    /// <summary>Nothing to revalue.</summary>
    /// <param name="date">The period end.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException NothingToRevalue(DateOnly date) =>
        new(NothingToRevalueCode, "period_end", $"There is no foreign currency position to revalue at {Day(date)}.", Parameters("date", Day(date)));

    /// <summary>The day does not close the period.</summary>
    /// <param name="periodType">The period type.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException PeriodEndInvalid(string periodType) =>
        new(PeriodEndInvalidCode, "period_end", $"The period end is not the last day of a {periodType} period.", Parameters("type", periodType));

    /// <summary>The revaluation was posted.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException AlreadyPosted() => new(AlreadyPostedCode, "The revaluation was already posted.");

    /// <summary>The revaluation was reversed.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException AlreadyReversed() => new(AlreadyReversedCode, "The revaluation was already reversed.");

    /// <summary>The same day was revalued already.</summary>
    /// <param name="date">The period end.</param>
    /// <returns>The exception.</returns>
    public static ConflictException PeriodConflict(DateOnly date) =>
        new(PeriodConflictCode, $"The positions at {Day(date)} were already revalued.", Parameters("date", Day(date)));

    /// <summary>The revaluation was not posted.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException NotPosted() => new(NotPostedCode, "Only a posted revaluation can be reversed.");

    /// <summary>The reversal date is too early.</summary>
    /// <param name="periodEnd">The period end.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ReversalDateInvalid(DateOnly periodEnd) =>
        new(ReversalDateInvalidCode, "reversal_date", $"The reversal date must be after {Day(periodEnd)}.", Parameters("date", Day(periodEnd)));

    /// <summary>A line has no ledger account to post on.</summary>
    /// <param name="reference">The reference of the line.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException LineAccountMissing(string? reference) =>
        new(LineAccountMissingCode, "lines", $"The line {reference} has no ledger account.", Parameters("reference", reference ?? string.Empty));

    private static string Day(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static Dictionary<string, object?> Parameters(string name, object value) => new(StringComparer.Ordinal) { [name] = value };
}
