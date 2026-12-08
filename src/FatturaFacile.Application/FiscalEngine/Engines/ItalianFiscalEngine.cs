// <copyright file="ItalianFiscalEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FiscalEngine.Rules;
using FatturaFacile.Domain.FiscalEngine;
using FatturaFacile.Domain.Sales.Fiscal;

namespace FatturaFacile.Application.FiscalEngine.Engines;

/// <summary>
/// The Italian strategy: rates and stamp duty from the rule table, with the statutory figures when it has no row for the date.
/// </summary>
/// <param name="rules">The rule lookup.</param>
public sealed class ItalianFiscalEngine(FiscalRuleLookup rules) : IFiscalEngine
{
    /// <summary>The code of the stamp duty threshold rule.</summary>
    public const string ThresholdCode = "invoice_threshold";

    /// <summary>The code of the stamp duty amount rule.</summary>
    public const string AmountCode = "invoice_amount";

    /// <inheritdoc/>
    public string Country => "IT";

    /// <inheritdoc/>
    public async Task<IReadOnlyDictionary<string, string>> VatRatesAsync(DateOnly on, CancellationToken cancellationToken)
    {
        var stored = await rules.ForTypeAsync(Country, FiscalRuleTypes.VatRate, on, cancellationToken).ConfigureAwait(false);
        return stored.Count == 0
            ? new Dictionary<string, string>(StringComparer.Ordinal) { ["standard"] = "22.00", ["reduced"] = "10.00", ["super_reduced"] = "5.00", ["minimum"] = "4.00" }
            : stored.ToDictionary(r => r.Key, r => FiscalAmounts.Format(r.Value.ValueDecimal ?? 0m), StringComparer.Ordinal);
    }

    /// <inheritdoc/>
    public async Task<(bool Due, decimal Amount, string? Threshold)> StampDutyAsync(decimal exemptAmount, DateOnly on, CancellationToken cancellationToken)
    {
        var thresholdRule = await rules.FindAsync(Country, FiscalRuleTypes.StampDuty, ThresholdCode, on, cancellationToken).ConfigureAwait(false);
        var amountRule = await rules.FindAsync(Country, FiscalRuleTypes.StampDuty, AmountCode, on, cancellationToken).ConfigureAwait(false);

        // Both rows or neither: a half configured table falls back to the statutory figures.
        var configured = thresholdRule?.ValueDecimal is not null && amountRule?.ValueDecimal is not null;
        var threshold = configured ? FiscalAmounts.Round(thresholdRule!.ValueDecimal!.Value) : ItalianFiscalCatalog.StampDutyThreshold;
        var amount = configured ? FiscalAmounts.Round(amountRule!.ValueDecimal!.Value) : ItalianFiscalCatalog.StampDutyAmount;

        // Due strictly above the threshold: exactly the threshold is not subject.
        var due = FiscalAmounts.Round(exemptAmount) > threshold;
        return (due, due ? amount : 0m, FiscalAmounts.Format(threshold));
    }
}
