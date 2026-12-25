// <copyright file="DssWorkspace.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>What every view of a request starts from.</summary>
/// <param name="Filter">The filter.</param>
/// <param name="Directory">The legal entities.</param>
/// <param name="Fx">The exchange rates.</param>
/// <param name="Facts">The ledger lines of the whole history up to the last day, narrowed to the filter.</param>
public sealed record DssWorkspace(DssFilter Filter, DssDirectory Directory, DssFxRates Fx, IReadOnlyList<DssFact> Facts)
{
    /// <summary>Converts an amount to the reporting currency.</summary>
    /// <param name="amount">The amount.</param>
    /// <param name="currency">Its currency.</param>
    /// <param name="date">The day of the rate.</param>
    /// <returns>The amount, zero when no rate is known.</returns>
    public decimal Convert(decimal amount, string currency, DateOnly date) =>
        Fx.Rate(currency, Filter.Currency, date) is { } rate ? Math.Round(amount * rate, 4, MidpointRounding.AwayFromZero) : 0m;
}
