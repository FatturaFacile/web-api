// <copyright file="MasterDataRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.ProductionMasterData.Common;

/// <summary>The value rules shared by the production master data forms.</summary>
public static class MasterDataRules
{
    /// <summary>The largest amount or quantity.</summary>
    public const decimal MaxAmount = 99_999_999_999m;

    /// <summary>Rounds an amount or quantity to the four decimals of the stock ledger.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Round(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);

    /// <summary>Checks a required date window of at most 366 days.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    public static void Window(ICollection<ValidationFailure> failures, string? from, string? to)
    {
        if (string.IsNullOrWhiteSpace(from))
        {
            ContractRules.Add(failures, "from", "The from field is required.");
        }

        if (string.IsNullOrWhiteSpace(to))
        {
            ContractRules.Add(failures, "to", "The to field is required.");
        }

        var first = QueryRules.Date(failures, "from", from);
        var last = QueryRules.Date(failures, "to", to);
        if (first is { } start && last is { } end && (end < start || end.DayNumber - start.DayNumber >= 366))
        {
            Invalid(failures, "to");
        }
    }

    /// <summary>Checks a whole number range.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    /// <param name="presence">Whether the value is required.</param>
    /// <param name="min">The minimum.</param>
    /// <param name="max">The maximum.</param>
    public static void Range(ICollection<ValidationFailure> failures, string field, Optional<int?> value, Presence presence, int min, int max)
    {
        ContractRules.WholeNumber(failures, field, value, presence, min);
        if (value.Value > max)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)}.");
        }
    }

    /// <summary>Refuses a field that cannot be changed.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field.</param>
    /// <param name="sent">Whether a value was sent.</param>
    public static void Prohibited(ICollection<ValidationFailure> failures, string field, bool sent)
    {
        if (sent)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field is prohibited.");
        }
    }

    /// <summary>Reports a reference to a record that does not exist.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field.</param>
    public static void Invalid(ICollection<ValidationFailure> failures, string field) =>
        ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");
}
