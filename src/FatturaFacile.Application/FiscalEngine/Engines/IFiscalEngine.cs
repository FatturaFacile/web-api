// <copyright file="IFiscalEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalEngine.Engines;

/// <summary>
/// The country strategy of the fiscal engine (Laravel "FiscalEngineInterface"; the tax resolution of a supply is not ported).
/// </summary>
public interface IFiscalEngine
{
    /// <summary>Gets the ISO 3166-1 alpha-2 code of the country.</summary>
    public string Country { get; }

    /// <summary>Gets the VAT rates in force on a supply date, as percentages with two decimals keyed by rate code.</summary>
    /// <param name="on">The supply date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rates.</returns>
    public Task<IReadOnlyDictionary<string, string>> VatRatesAsync(DateOnly on, CancellationToken cancellationToken);

    /// <summary>Gets the stamp duty of a document whose amount is not subject to VAT.</summary>
    /// <param name="exemptAmount">The amount without VAT.</param>
    /// <param name="on">The supply date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether it is due, how much and above which threshold.</returns>
    public Task<(bool Due, decimal Amount, string? Threshold)> StampDutyAsync(decimal exemptAmount, DateOnly on, CancellationToken cancellationToken);
}
