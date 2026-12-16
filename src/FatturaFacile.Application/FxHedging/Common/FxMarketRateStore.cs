// <copyright file="FxMarketRateStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FxHedging.Common;

/// <summary>Stores or replaces a market rate of the company (Laravel "MarketRateService::store").</summary>
/// <param name="rates">The market rates.</param>
/// <param name="book">The rate book.</param>
public sealed class FxMarketRateStore(IRepository<FxMarketRate> rates, FxRateBook book)
{
    /// <summary>Adds the rate to the unit of work, or replaces the row of the company that has the same day, pair, tenor and source.</summary>
    /// <param name="input">The rate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored row; the caller saves the unit of work.</returns>
    /// <exception cref="BusinessRuleViolationException">The two currencies are the same, or the rate is not positive.</exception>
    public Task<FxMarketRate> StoreAsync(FxRateInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return StoreCoreAsync(input, cancellationToken);
    }

    private async Task<FxMarketRate> StoreCoreAsync(FxRateInput input, CancellationToken cancellationToken)
    {
        var from = input.BaseCurrency.ToUpperInvariant();
        var to = input.QuoteCurrency.ToUpperInvariant();
        if (string.Equals(from, to, StringComparison.Ordinal))
        {
            throw FxHedgingErrors.RateSameCurrency();
        }

        if (input.Rate <= 0m)
        {
            throw FxHedgingErrors.RateNotPositive();
        }

        var points = input.SwapPoints ?? 0m;
        if (input.TenorDays > 0 && input.SwapPoints is null)
        {
            var spot = await book.SpotAsync(from, to, input.Date, cancellationToken).ConfigureAwait(false);
            points = spot is { } found ? input.Rate - found : 0m;
        }

        var sameDay = await rates.ListAsync(r => r.TenantId != null && r.RateDate == input.Date && r.TenorDays == input.TenorDays, cancellationToken).ConfigureAwait(false);
        var existing = sameDay.FirstOrDefault(r => string.Equals(r.BaseCurrency, from, StringComparison.Ordinal)
            && string.Equals(r.QuoteCurrency, to, StringComparison.Ordinal)
            && string.Equals(r.Source, input.Source, StringComparison.Ordinal));
        var row = existing ?? new FxMarketRate { RateDate = input.Date, BaseCurrency = from, QuoteCurrency = to, TenorDays = input.TenorDays, Source = input.Source };
        row.Rate = FxFormat.Rate(input.Rate);
        row.SwapPoints = FxFormat.Rate(points);
        row.IsManual = string.Equals(input.Source, FxRateSources.Manual, StringComparison.Ordinal);
        if (existing is null)
        {
            await rates.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            rates.Update(row);
        }

        return row;
    }
}
