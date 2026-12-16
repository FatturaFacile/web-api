// <copyright file="RateSyncRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Settings.ExchangeRates;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Settings;

namespace FatturaFacile.Application.Currencies.Sync;

/// <summary>
/// Reads the feed of a provider for a queued run and stores its rates. A feed that fails marks its run failed with the error and
/// stores no rate at all: no rate is ever invented. Only the ECB feed is connected; the other providers fail their run.
/// </summary>
/// <param name="feed">The ECB feed.</param>
/// <param name="rates">The exchange rates.</param>
/// <param name="clock">The clock.</param>
public sealed class RateSyncRunner(IExchangeRateProvider feed, IRepository<ExchangeRate> rates, IDateTimeProvider clock)
{
    /// <summary>Runs a queued run; the caller saves the changes.</summary>
    /// <param name="run">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the run ended, succeeded or failed.</returns>
    public Task RunAsync(ExchangeRateSyncRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return RunCoreAsync(run, cancellationToken);
    }

    private static string Truncate(string text) =>
        text.Length <= ExchangeRateSyncRun.ErrorMaxLength ? text : text[..ExchangeRateSyncRun.ErrorMaxLength];

    private async Task RunCoreAsync(ExchangeRateSyncRun run, CancellationToken cancellationToken)
    {
        run.Status = ExchangeRateSyncStatuses.Running;
        run.StartedAt = clock.UtcNow;
        run.ErrorMessage = null;
        try
        {
            if (!string.Equals(run.Provider, ExchangeRateProviders.Ecb, StringComparison.Ordinal))
            {
                throw new UpstreamFailureException($"The {run.Provider.ToUpperInvariant()} feed is not connected.");
            }

            var quotes = await feed.GetRatesAsync(cancellationToken).ConfigureAwait(false);
            if (quotes.Count == 0)
            {
                throw new UpstreamFailureException("The ECB feed delivered no rate.");
            }

            var day = DateOnly.FromDateTime(clock.UtcNow);
            run.RatesCount = await ExchangeRateUpsert.ApplyAsync(rates, quotes, day, cancellationToken).ConfigureAwait(false);
            run.LatestRateDate = day;
            run.Status = ExchangeRateSyncStatuses.Succeeded;
        }
        catch (UpstreamFailureException exception)
        {
            run.Status = ExchangeRateSyncStatuses.Failed;
            run.ErrorMessage = Truncate(exception.Message);
        }

        run.FinishedAt = clock.UtcNow;
    }
}
