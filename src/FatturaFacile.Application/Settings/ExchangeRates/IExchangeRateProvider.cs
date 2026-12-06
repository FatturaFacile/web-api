// <copyright file="IExchangeRateProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Settings.ExchangeRates;

/// <summary>
/// A central bank rate feed. No built-in rates stand in for a feed that failed.
/// </summary>
public interface IExchangeRateProvider
{
    /// <summary>
    /// Gets the latest rates the feed publishes.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rates of the latest day of the feed.</returns>
    /// <exception cref="Exceptions.UpstreamFailureException">The feed is unreachable or has no usable rate.</exception>
    public Task<IReadOnlyList<ExchangeRateQuote>> GetRatesAsync(CancellationToken cancellationToken);
}
