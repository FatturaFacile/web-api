// <copyright file="ComparisonCurrencies.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Settings;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Finds the latest reference rate, direct or inverse; no rate is reported instead of assuming one.</summary>
public static class ComparisonCurrencies
{
    /// <summary>Runs the rate async operation.</summary>
    /// <param name="rates">The rates.</param>
    /// <param name="from">The from.</param>
    /// <param name="to">The to.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result of the rate async operation.</returns>
    public static Task<decimal?> RateAsync(IRepository<ExchangeRate> rates, string from, string to, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rates);
        return RateCoreAsync(rates, from, to, cancellationToken);
    }

    private static async Task<decimal?> RateCoreAsync(IRepository<ExchangeRate> rates, string from, string to, CancellationToken cancellationToken)
    {
        if (string.Equals(from, to, StringComparison.OrdinalIgnoreCase))
        {
            return 1m;
        }

        var pair = new[] { from, to };
        var rows = (await rates.ListAsync(r => pair.Contains(r.Source) && pair.Contains(r.Target) && r.Rate > 0m, cancellationToken).ConfigureAwait(false))
            .Where(r => r.IsReferenceRate)
            .OrderByDescending(r => r.EffectiveDate)
            .ToList();
        var direct = rows.Find(r => string.Equals(r.Source, from, StringComparison.Ordinal));
        var rate = direct?.Rate ?? (rows.Count > 0 ? 1m / rows[0].Rate : (decimal?)null);
        return rate is { } value ? Math.Round(value, 6, MidpointRounding.AwayFromZero) : null;
    }
}
