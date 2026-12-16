// <copyright file="AssetRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.AssetManagement.Common;

/// <summary>The field rules shared by the asset management forms, worded like the Laravel form requests.</summary>
public static partial class AssetRules
{
    [GeneratedRegex("^[A-Za-z0-9._-]+$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 250)]
    private static partial Regex AccountCodePattern { get; }

    /// <summary>Checks a ledger account code.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The value.</param>
    public static void AccountCode(ICollection<ValidationFailure> failures, string field, Optional<string?> value)
    {
        ContractRules.Text(failures, field, value, Presence.Optional, 50);
        if (value.Value is { Length: > 0 } text && text.Length <= 50 && !AccountCodePattern.IsMatch(text))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field format is invalid.");
        }
    }

    /// <summary>Checks a decimal field with a number of decimal places and a range.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The value.</param>
    /// <param name="decimals">The most decimal places.</param>
    /// <param name="min">The lowest value.</param>
    /// <param name="max">The highest value.</param>
    /// <param name="minExclusive">Whether the lowest value itself is refused.</param>
    public static void DecimalPlaces(ICollection<ValidationFailure> failures, string field, Optional<decimal?> value, int decimals, decimal min, decimal max, bool minExclusive = false)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (value.Value is not { } number)
        {
            return;
        }

        if (Math.Round(number, decimals, MidpointRounding.AwayFromZero) != number)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must have 0-{decimals.ToString(CultureInfo.InvariantCulture)} decimal places.");
            return;
        }

        ContractRules.Amount(failures, field, value, Presence.Optional, min, max, minExclusive);
    }

    /// <summary>Checks a decimal field that must be sent, with a number of decimal places and a range.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The value.</param>
    /// <param name="decimals">The most decimal places.</param>
    /// <param name="min">The lowest value.</param>
    /// <param name="max">The highest value.</param>
    /// <param name="minExclusive">Whether the lowest value itself is refused.</param>
    public static void RequiredDecimalPlaces(ICollection<ValidationFailure> failures, string field, Optional<decimal?> value, int decimals, decimal min, decimal max, bool minExclusive = false)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (ContractRules.Filled(failures, field, value, Presence.Required))
        {
            DecimalPlaces(failures, field, value, decimals, min, max, minExclusive);
        }
    }

    /// <summary>Checks an optional text that must have an exact length.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The value.</param>
    /// <param name="length">The length.</param>
    public static void Size(ICollection<ValidationFailure> failures, string field, Optional<string?> value, int length)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (value.Value is { } text && text.Length != length)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be {length.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }
}
