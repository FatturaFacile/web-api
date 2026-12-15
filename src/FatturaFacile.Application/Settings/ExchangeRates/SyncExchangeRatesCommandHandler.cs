// <copyright file="SyncExchangeRatesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Settings;
using MediatR;

namespace FatturaFacile.Application.Settings.ExchangeRates;

/// <summary>
/// Handles <see cref="SyncExchangeRatesCommand"/>: one rate per pair and day (update or create), stored for today.
/// </summary>
/// <param name="rates">The exchange rate repository.</param>
/// <param name="provider">The rate feed.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SyncExchangeRatesCommandHandler(
    IRepository<ExchangeRate> rates,
    IExchangeRateProvider provider,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<SyncExchangeRatesCommand, SyncExchangeRatesResult>
{
    /// <inheritdoc/>
    public Task<SyncExchangeRatesResult> Handle(SyncExchangeRatesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<SyncExchangeRatesResult> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var quotes = await provider.GetRatesAsync(cancellationToken).ConfigureAwait(false);
        var existing = (await rates.ListAsync(r => r.EffectiveDate == today, cancellationToken).ConfigureAwait(false)).Where(r => r.IsReferenceRate).ToList();
        var byPair = existing.ToDictionary(r => (r.Source, r.Target));

        foreach (var quote in quotes)
        {
            if (byPair.TryGetValue((quote.Source, quote.Target), out var rate))
            {
                rate.ChangeRate(quote.Rate);

                // Only a stored rate needs it: one created by this run is already tracked as new.
                if (existing.Contains(rate))
                {
                    rates.Update(rate);
                }

                continue;
            }

            var created = new ExchangeRate(quote.Source, quote.Target, today, quote.Rate);
            await rates.AddAsync(created, cancellationToken).ConfigureAwait(false);
            byPair[(created.Source, created.Target)] = created;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new SyncExchangeRatesResult(today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), quotes.Count);
    }
}
