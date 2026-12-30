// <copyright file="TimeBankValidation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.HumanResources.TimeRules;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.HumanResources.TimeBank;

/// <summary>The rules shared by the validators of the time bank.</summary>
public static class TimeBankValidation
{
    /// <summary>The most minutes a line can move.</summary>
    public const int MaximumMinutes = 100_000;

    /// <summary>The most minutes a cap can hold.</summary>
    public const int MaximumCapMinutes = 1_000_000;

    /// <summary>The most months a credit can stay usable.</summary>
    public const int MaximumExpiryMonths = 120;

    /// <summary>Checks signed minutes.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="minutes">The minutes.</param>
    /// <param name="allowZero">Whether zero is accepted.</param>
    public static void SignedMinutes(ICollection<ValidationFailure> failures, Optional<int?> minutes, bool allowZero)
    {
        ArgumentNullException.ThrowIfNull(failures);
        TimeRulesValidation.Whole(failures, "minutes", minutes, Presence.Required, -MaximumMinutes, MaximumMinutes);
        if (!allowZero && minutes.Or(fallback: null) == 0)
        {
            ContractRules.Add(failures, "minutes", "The selected minutes is invalid.");
        }
    }

    /// <summary>Checks a month written as yyyy-MM.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="value">The month.</param>
    public static void MonthText(ICollection<ValidationFailure> failures, Optional<string?> value)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ContractRules.Period(failures, "month", value, Presence.Required);

        // The shared rule only checks the shape: a month beyond December is refused here
        if (value.Or(fallback: null) is { } text && !failures.Any(x => string.Equals(x.PropertyName, "month", StringComparison.Ordinal)) && !DateOnly.TryParseExact(text, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
        {
            ContractRules.Add(failures, "month", "The month field format is invalid.");
        }
    }

    /// <summary>Checks a limit that has to be sent but may be null.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    /// <param name="min">The lowest value.</param>
    /// <param name="max">The highest value.</param>
    public static void Limit(ICollection<ValidationFailure> failures, string field, Optional<int?> value, int min, int max)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (!value.HasValue)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be present.");
            return;
        }

        if (value.Value is not null)
        {
            TimeRulesValidation.Whole(failures, field, value, Presence.Required, min, max);
        }
    }
}
