// <copyright file="TreasuryRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.Treasury.Common;

/// <summary>
/// The validation rules the treasury forms share, worded like the Laravel rules.
/// </summary>
public static class TreasuryRules
{
    /// <summary>The largest amount of a movement (Laravel "max:9999999999999").</summary>
    public const decimal MaxAmount = 9_999_999_999_999m;

    /// <summary>
    /// Checks that a sent amount has at most two decimals (Laravel "decimal:0,2").
    /// </summary>
    /// <param name="failures">The failures to add to.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The amount.</param>
    public static void TwoDecimals(ICollection<ValidationFailure> failures, string field, Optional<decimal?> value)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (value.Value is { } amount && decimal.Round(amount, 2, MidpointRounding.AwayFromZero) != amount)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must have 0-2 decimal places.");
        }
    }

    /// <summary>
    /// Checks that a day is not after today (Laravel "before_or_equal:today").
    /// </summary>
    /// <param name="failures">The failures to add to.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The day.</param>
    /// <param name="today">Today.</param>
    public static void NotAfter(ICollection<ValidationFailure> failures, string field, Optional<DateOnly?> value, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (value.Value is { } day && day > today)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be a date before or equal to today.");
        }
    }

    /// <summary>
    /// Checks that a day is not before today (Laravel "after_or_equal:today").
    /// </summary>
    /// <param name="failures">The failures to add to.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The day.</param>
    /// <param name="today">Today.</param>
    public static void NotBefore(ICollection<ValidationFailure> failures, string field, Optional<DateOnly?> value, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (value.Value is { } day && day < today)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be a date after or equal to today.");
        }
    }

    /// <summary>
    /// Checks a currency: required, three letters (Laravel "size:3|alpha").
    /// </summary>
    /// <param name="failures">The failures to add to.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The currency.</param>
    public static void CurrencyCode(ICollection<ValidationFailure> failures, string field, Optional<string?> value)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ContractRules.Text(failures, field, value, Presence.Required, 64);
        if (value.Value is { Length: > 0 } text && !BankAccounts.BankAccountPatterns.IsCurrency(text))
        {
            ContractRules.Add(failures, field, text.Length == 3 ? $"The {ContractRules.Label(field)} field must only contain letters." : $"The {ContractRules.Label(field)} field must be 3 characters.");
        }
    }

    /// <summary>
    /// Checks that a sent number has at most the given decimals (Laravel "decimal:0,N").
    /// </summary>
    /// <param name="failures">The failures to add to.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The number.</param>
    /// <param name="places">The most decimals.</param>
    public static void MaxDecimals(ICollection<ValidationFailure> failures, string field, Optional<decimal?> value, int places)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (value.Value is { } number && decimal.Round(number, places, MidpointRounding.AwayFromZero) != number)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must have 0-{places.ToString(System.Globalization.CultureInfo.InvariantCulture)} decimal places.");
        }
    }

    /// <summary>
    /// Checks that a sent integer is between two bounds, inclusive (Laravel "between").
    /// </summary>
    /// <param name="failures">The failures to add to.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The integer.</param>
    /// <param name="presence">Whether the field must be sent and filled.</param>
    /// <param name="min">The lowest value.</param>
    /// <param name="max">The highest value.</param>
    public static void IntegerBetween(ICollection<ValidationFailure> failures, string field, Optional<int?> value, Presence presence, int min, int max)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (ContractRules.Filled(failures, field, value, presence) && (value.Value!.Value < min || value.Value.Value > max))
        {
            var culture = System.Globalization.CultureInfo.InvariantCulture;
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be between {min.ToString(culture)} and {max.ToString(culture)}.");
        }
    }

    /// <summary>
    /// Checks an amount of a movement: required, greater than zero, at most <see cref="MaxAmount"/> and two decimals.
    /// </summary>
    /// <param name="failures">The failures to add to.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The amount.</param>
    public static void MovementAmount(ICollection<ValidationFailure> failures, string field, Optional<decimal?> value)
    {
        ContractRules.Amount(failures, field, value, Presence.Required, 0m, MaxAmount, minExclusive: true);
        TwoDecimals(failures, field, value);
    }
}
