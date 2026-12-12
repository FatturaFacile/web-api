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
