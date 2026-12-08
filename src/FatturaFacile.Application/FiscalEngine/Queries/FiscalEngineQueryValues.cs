// <copyright file="FiscalEngineQueryValues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.FiscalEngine.Queries;

/// <summary>
/// The defaults of the engine query parameters.
/// </summary>
public static class FiscalEngineQueryValues
{
    /// <summary>Gets the supply date, today when absent.</summary>
    /// <param name="query">The validated query.</param>
    /// <param name="clock">The clock.</param>
    /// <returns>The date.</returns>
    public static DateOnly On(IFiscalEngineQuery query, IDateTimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(clock);
        return FiscalEngineFormats.Date(query.On) ?? DateOnly.FromDateTime(clock.UtcNow);
    }

    /// <summary>Gets the amount, zero when absent.</summary>
    /// <param name="query">The validated query.</param>
    /// <returns>The amount.</returns>
    public static decimal Amount(IFiscalEngineQuery query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return string.IsNullOrEmpty(query.Amount) ? 0m : decimal.Parse(query.Amount, NumberStyles.Float, CultureInfo.InvariantCulture);
    }
}
