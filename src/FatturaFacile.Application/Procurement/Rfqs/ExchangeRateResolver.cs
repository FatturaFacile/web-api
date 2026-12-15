// <copyright file="ExchangeRateResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Settings;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Finds the rate that converts a bid currency into the RFQ currency (Laravel "ExchangeRateResolver"): the latest direct
/// rate, else the inverse of the latest opposite rate, else 1.
/// </summary>
/// <param name="rates">The exchange rate repository.</param>
public sealed class ExchangeRateResolver(IRepository<ExchangeRate> rates)
{
    /// <summary>
    /// Resolves a rate.
    /// </summary>
    /// <param name="from">The bid currency.</param>
    /// <param name="to">The RFQ currency.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rate (six decimals).</returns>
    public Task<decimal> ResolveAsync(string from, string to, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(to);
        return ResolveCoreAsync(from.Trim().ToUpperInvariant(), to.Trim().ToUpperInvariant(), cancellationToken);
    }

    private async Task<decimal> ResolveCoreAsync(string from, string to, CancellationToken cancellationToken)
    {
        if (from.Length == 0 || to.Length == 0 || string.Equals(from, to, StringComparison.Ordinal))
        {
            return 1m;
        }

        var direct = await LatestAsync(from, to, cancellationToken).ConfigureAwait(false);
        if (direct is > 0m)
        {
            return decimal.Round(direct.Value, 6, MidpointRounding.AwayFromZero);
        }

        var inverse = await LatestAsync(to, from, cancellationToken).ConfigureAwait(false);
        return inverse is > 0m ? decimal.Round(1m / inverse.Value, 6, MidpointRounding.AwayFromZero) : 1m;
    }

    private async Task<decimal?> LatestAsync(string source, string target, CancellationToken cancellationToken)
    {
        var rows = (await rates.ListAsync(r => r.Source == source && r.Target == target && r.Rate > 0m, cancellationToken).ConfigureAwait(false)).Where(r => r.IsReferenceRate).ToList();
        return rows.OrderByDescending(r => r.EffectiveDate).Select(r => (decimal?)r.Rate).FirstOrDefault();
    }
}
