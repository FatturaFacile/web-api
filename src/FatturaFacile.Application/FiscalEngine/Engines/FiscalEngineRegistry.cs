// <copyright file="FiscalEngineRegistry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.FiscalEngine.Rules;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalEngine;

namespace FatturaFacile.Application.FiscalEngine.Engines;

/// <summary>
/// Resolves the engine of a country and computes the tax withheld at source, which every country shares.
/// </summary>
/// <param name="engines">The registered engines.</param>
/// <param name="rules">The rule lookup.</param>
public sealed class FiscalEngineRegistry(IEnumerable<IFiscalEngine> engines, FiscalRuleLookup rules)
{
    private readonly Dictionary<string, IFiscalEngine> _engines = engines.ToDictionary(e => e.Country, StringComparer.OrdinalIgnoreCase);

    /// <summary>Gets the countries with an engine, sorted.</summary>
    /// <returns>The country codes.</returns>
    public IReadOnlyList<string> Countries() => [.. _engines.Keys.Order(StringComparer.Ordinal)];

    /// <summary>Gets the engine of a country.</summary>
    /// <param name="country">The country code, in any case.</param>
    /// <returns>The engine.</returns>
    /// <exception cref="BusinessRuleViolationException">No engine serves the country.</exception>
    public IFiscalEngine For(string country)
    {
        ArgumentNullException.ThrowIfNull(country);
        var code = country.Trim().ToUpperInvariant();
        return _engines.TryGetValue(code, out var engine) ? engine : throw FiscalEngineErrors.Country(code);
    }

    /// <summary>Computes the tax withheld on a gross amount with the rule of a code valid on the date, rounded to the cent.</summary>
    /// <param name="country">The country code.</param>
    /// <param name="grossAmount">The gross amount.</param>
    /// <param name="code">The rule code.</param>
    /// <param name="on">The supply date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rate, the gross, the withheld and the net amount.</returns>
    /// <exception cref="BusinessRuleViolationException">The country is not supported or no rule is valid.</exception>
    public async Task<(decimal Rate, decimal Gross, decimal Withheld, decimal Net)> WithholdingAsync(string country, decimal grossAmount, string code, DateOnly on, CancellationToken cancellationToken)
    {
        var served = For(country).Country;
        var rule = await rules.FindAsync(served, FiscalRuleTypes.WithholdingTax, code, on, cancellationToken).ConfigureAwait(false);
        if (rule?.ValueDecimal is not { } value)
        {
            var date = on.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            throw new BusinessRuleViolationException(
                FiscalEngineErrors.RuleNotFound,
                $"No {FiscalRuleTypes.WithholdingTax} rule {code} is valid in {served} on {date}.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { [nameof(country)] = served, ["type"] = FiscalRuleTypes.WithholdingTax, [nameof(code)] = code, ["date"] = date });
        }

        var rate = Money(value);
        var gross = Money(grossAmount);
        var withheld = Money(gross * rate / 100m);
        return (rate, gross, withheld, gross - withheld);
    }

    private static decimal Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
