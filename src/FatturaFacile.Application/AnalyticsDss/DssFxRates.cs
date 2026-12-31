// <copyright file="DssFxRates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Settings;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>The reference exchange rates of the tenant, resolved in memory: direct, inverse or through the euro.</summary>
public sealed class DssFxRates
{
    private const string Pivot = "EUR";

    private readonly ILookup<(string From, string To), (DateOnly Date, decimal Rate)> _rates;
    private readonly Dictionary<(string From, string To, DateOnly Date), decimal?> _known = [];

    /// <summary>Initializes a new instance of the <see cref="DssFxRates"/> class.</summary>
    /// <param name="rates">The stored rates.</param>
    public DssFxRates(IEnumerable<ExchangeRate> rates)
    {
        ArgumentNullException.ThrowIfNull(rates);
        _rates = rates
            .Where(r => r.IsReferenceRate && r.Rate > 0m)
            .OrderByDescending(r => r.EffectiveDate)
            .ToLookup(r => (r.Source.ToUpperInvariant(), r.Target.ToUpperInvariant()), r => (r.EffectiveDate, r.Rate));
    }

    /// <summary>The rate that turns an amount of one currency into another at a day.</summary>
    /// <param name="from">The currency of the amount.</param>
    /// <param name="to">The currency wanted.</param>
    /// <param name="date">The day.</param>
    /// <returns>The rate, or <see langword="null"/> when none is known.</returns>
    public decimal? Rate(string from, string to, DateOnly date)
    {
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(to);
        var key = (From: from.ToUpperInvariant(), To: to.ToUpperInvariant(), Date: date);
        if (string.Equals(key.From, key.To, StringComparison.Ordinal))
        {
            return 1m;
        }

        if (_known.TryGetValue(key, out var known))
        {
            return known;
        }

        var rate = Direct(key.From, key.To, date);
        if (rate is null && Direct(key.From, Pivot, date) is { } first && Direct(Pivot, key.To, date) is { } second)
        {
            rate = first * second;
        }

        _known[key] = rate;
        return rate;
    }

    private decimal? Direct(string from, string to, DateOnly date) => Latest((from, to), date) ?? (1m / Latest((to, from), date));

    private decimal? Latest((string From, string To) pair, DateOnly date) =>
        _rates[pair].Where(r => r.Date <= date).Select(r => (decimal?)r.Rate).FirstOrDefault();
}
