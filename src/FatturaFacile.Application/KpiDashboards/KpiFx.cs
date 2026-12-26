// <copyright file="KpiFx.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AnalyticsDss;
using FatturaFacile.Domain.Settings;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>
/// Conversion with the reference rates: flow indicators at the average of the period, positions at the closing rate.
/// </summary>
public sealed class KpiFx
{
    private readonly IReadOnlyList<ExchangeRate> _rates;
    private readonly DssFxRates _closing;

    /// <summary>Initializes a new instance of the <see cref="KpiFx"/> class.</summary>
    /// <param name="accounting">The accounting currency.</param>
    /// <param name="rates">The stored rates.</param>
    public KpiFx(string accounting, IReadOnlyList<ExchangeRate> rates)
    {
        ArgumentNullException.ThrowIfNull(accounting);
        ArgumentNullException.ThrowIfNull(rates);
        Accounting = accounting;
        _rates = rates;
        _closing = new DssFxRates(rates);
    }

    /// <summary>Gets the accounting currency.</summary>
    public string Accounting { get; }

    /// <summary>An amount of a document currency in the accounting currency, at the rate of the day.</summary>
    /// <param name="currency">The document currency.</param>
    /// <param name="amount">The amount.</param>
    /// <param name="date">The day.</param>
    /// <returns>The amount; unchanged without a rate.</returns>
    public decimal ToAccounting(string currency, decimal amount, DateOnly date) =>
        string.IsNullOrEmpty(currency) ? amount : amount * (_closing.Rate(currency, Accounting, date) ?? 1m);

    /// <summary>The rate from the accounting currency into the display currency.</summary>
    /// <param name="display">The display currency.</param>
    /// <param name="from">The first day of the period.</param>
    /// <param name="to">The last day of the period.</param>
    /// <param name="closing">Whether the closing rate applies.</param>
    /// <returns>The rate.</returns>
    public KpiFxRate Rate(string display, DateOnly from, DateOnly to, bool closing)
    {
        var kind = closing ? "closing" : "average";
        if (string.Equals(display, Accounting, StringComparison.OrdinalIgnoreCase))
        {
            return new KpiFxRate(1m, kind, Accounting, display, AsOf: null, Available: true);
        }

        var rate = (closing ? null : Average(display, from, to)) ?? _closing.Rate(Accounting, display, to);
        return rate is { } value
            ? new KpiFxRate(Math.Round(value, 8, MidpointRounding.AwayFromZero), kind, Accounting, display, to, Available: true)
            : new KpiFxRate(1m, kind, Accounting, display, AsOf: null, Available: false);
    }

    private static bool IsUsable(ExchangeRate rate, DateOnly from, DateOnly to) =>
        rate.IsReferenceRate && rate.Rate > 0m && KpiFilter.Between(rate.EffectiveDate, from, to);

    private decimal? Average(string display, DateOnly from, DateOnly to)
    {
        var direct = InPeriod(Accounting, display, from, to);
        if (direct.Count > 0)
        {
            return direct.Average();
        }

        var inverse = InPeriod(display, Accounting, from, to);
        return inverse.Count > 0 ? inverse.Average(r => 1m / r) : null;
    }

    private List<decimal> InPeriod(string source, string target, DateOnly from, DateOnly to) =>
    [
        .. _rates
            .Where(r => IsUsable(r, from, to)
                && string.Equals(r.Source, source, StringComparison.OrdinalIgnoreCase)
                && string.Equals(r.Target, target, StringComparison.OrdinalIgnoreCase))
            .Select(r => r.Rate),
    ];
}
