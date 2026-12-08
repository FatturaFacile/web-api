// <copyright file="SwissFiscalEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FiscalEngine.Rules;
using FatturaFacile.Domain.FiscalEngine;

namespace FatturaFacile.Application.FiscalEngine.Engines;

/// <summary>
/// The Swiss strategy: rates from the rule table (statutory constants when it has no standard rate for the date); Switzerland
/// has no stamp duty on invoices.
/// </summary>
/// <param name="rules">The rule lookup.</param>
public sealed class SwissFiscalEngine(FiscalRuleLookup rules) : IFiscalEngine
{
    private const string Standard = "standard";
    private const string Reduced = "reduced";
    private const string Accommodation = "accommodation";

    private static readonly DateOnly CurrentEpochStart = new(2024, 1, 1);

    /// <inheritdoc/>
    public string Country => "CH";

    /// <inheritdoc/>
    public async Task<IReadOnlyDictionary<string, string>> VatRatesAsync(DateOnly on, CancellationToken cancellationToken)
    {
        var current = on >= CurrentEpochStart;
        var rates = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [Standard] = current ? "8.10" : "7.70",
            [Reduced] = current ? "2.60" : "2.50",
            [Accommodation] = current ? "3.80" : "3.70",
            ["zero"] = "0.00",
        };
        var stored = await rules.ForTypeAsync(Country, FiscalRuleTypes.VatRate, on, cancellationToken).ConfigureAwait(false);
        if (!stored.ContainsKey(Standard))
        {
            return rates;
        }

        foreach (var code in new[] { Standard, Reduced, Accommodation })
        {
            if (stored.TryGetValue(code, out var rule) && rule.ValueDecimal is { } value)
            {
                rates[code] = FiscalAmounts.Format(value);
            }
        }

        return rates;
    }

    /// <inheritdoc/>
    public Task<(bool Due, decimal Amount, string? Threshold)> StampDutyAsync(decimal exemptAmount, DateOnly on, CancellationToken cancellationToken) =>
        Task.FromResult<(bool Due, decimal Amount, string? Threshold)>((false, 0m, null));
}
