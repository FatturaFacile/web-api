// <copyright file="CurrencyRateErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Currencies.Rates;

/// <summary>The refusals of the exchange rates.</summary>
public static class CurrencyRateErrors
{
    /// <summary>The code of a missing rate.</summary>
    public const string MissingCode = "exchange_rate_missing";

    /// <summary>Builds the refusal of a missing rate.</summary>
    /// <param name="from">The source currency.</param>
    /// <param name="to">The target currency.</param>
    /// <param name="date">The day.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException Missing(string from, string to, DateOnly date)
    {
        var day = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        return new(MissingCode, "date", $"No {from}/{to} exchange rate applies on {day}.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["base"] = from, ["quote"] = to, ["date"] = day });
    }
}
