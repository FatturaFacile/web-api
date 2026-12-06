// <copyright file="CommissionPeriodRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// The rules of the period of Laravel "CommissionPeriodRequest" ("from" required, "to" required and not before "from", both in
/// the "Y-m-d" format), shared by the accrual, the statements and the attainment.
/// </summary>
public static class CommissionPeriodRules
{
    private const string DateFormat = "yyyy-MM-dd";

    /// <summary>
    /// Parses a "Y-m-d" date.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <param name="date">The date, when the text is valid.</param>
    /// <returns><see langword="true"/> when the text is a "Y-m-d" date.</returns>
    public static bool TryParseDate(string? text, out DateOnly date) =>
        DateOnly.TryParseExact(text, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out date);

    /// <summary>
    /// Requires the first day of a period sent in a body.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="rule">The rule builder of the first day.</param>
    /// <returns>The rule options.</returns>
    public static IRuleBuilderOptions<T, DateOnly?> RequiredFrom<T>(this IRuleBuilderInitial<T, DateOnly?> rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        return rule
            .NotNull()
            .WithMessage("The from field is required.")
            .OverridePropertyName("from");
    }

    /// <summary>
    /// Requires the last day of a period sent in a body, not before the first one.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="rule">The rule builder of the last day.</param>
    /// <param name="from">Reads the first day of the period.</param>
    /// <returns>The rule options.</returns>
    public static IRuleBuilderOptions<T, DateOnly?> RequiredTo<T>(this IRuleBuilderInitial<T, DateOnly?> rule, Func<T, DateOnly?> from)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(from);
        return rule
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The to field is required.")
            .Must((command, end) => from(command) is not { } start || end >= start)
            .WithMessage("The to field must be a date after or equal to from.")
            .OverridePropertyName("to");
    }
}
