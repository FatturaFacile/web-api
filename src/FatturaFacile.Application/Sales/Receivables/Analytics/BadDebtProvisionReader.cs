// <copyright file="BadDebtProvisionReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Calculates the bad debt provision (Laravel "BadDebtProvisionService"): the open amount of every aging bucket times the
/// rate of the tenant for that bucket, or the default rate when the tenant did not set one.
/// </summary>
/// <param name="aging">The aging reader.</param>
/// <param name="rates">The rates of the tenant.</param>
public sealed class BadDebtProvisionReader(ReceivableAgingReader aging, IRepository<ReceivableProvisionRate> rates)
{
    /// <summary>
    /// Calculates the provision on a day.
    /// </summary>
    /// <param name="today">The reference day.</param>
    /// <param name="customerId">Restricts the calculation to a customer.</param>
    /// <param name="currency">The currency; the default currency of the tenant when <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The provision.</returns>
    public async Task<ProvisionDto> CalculateAsync(DateOnly today, Guid? customerId, string? currency, CancellationToken cancellationToken)
    {
        var snapshot = await aging.AgingAsync(today, customerId, currency, cancellationToken).ConfigureAwait(false);
        return await FromAgingAsync(snapshot, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Calculates the provision on an aging that was already built.
    /// </summary>
    /// <param name="snapshot">The aging.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The provision.</returns>
    public Task<ProvisionDto> FromAgingAsync(ReceivablesAgingDto snapshot, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        return FromAgingCoreAsync(snapshot, cancellationToken);
    }

    /// <summary>
    /// Reads the rates the tenant stored.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rate in percent by bucket key.</returns>
    public async Task<IReadOnlyDictionary<string, decimal>> StoredRatesAsync(CancellationToken cancellationToken)
    {
        var rows = await rates.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return rows.GroupBy(r => r.BucketKey, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.First().RatePercent, StringComparer.Ordinal);
    }

    private async Task<ProvisionDto> FromAgingCoreAsync(ReceivablesAgingDto snapshot, CancellationToken cancellationToken)
    {
        var configured = await StoredRatesAsync(cancellationToken).ConfigureAwait(false);
        var buckets = snapshot.Buckets.Select(b => new AgingBucket(b.Key, b.From, b.To)).ToList();
        var totals = snapshot.Totals.ToDictionary(
            t => t.Key,
            t => decimal.Parse(t.Value, NumberStyles.Number, CultureInfo.InvariantCulture),
            StringComparer.Ordinal);
        var summary = BadDebtProvisionCalculator.Calculate(buckets, totals, configured);
        return new ProvisionDto(
            snapshot.AsOf,
            snapshot.Currency,
            [.. summary.Lines.Select(l => new ProvisionLineDto(l.Key, l.From, l.To, l.OpenAmount, l.RatePercent, l.Provision, l.IsDefaultRate))],
            ReceivablesMath.Round(summary.TotalOpen),
            ReceivablesMath.Round(summary.TotalProvision),
            ReceivablesMath.Round(summary.NetRealizableValue));
    }
}
