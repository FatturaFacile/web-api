// <copyright file="SelfBillingHostedService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.SupplierPortals;

/// <summary>Bills the due self-billing agreements once a day (04:40 UTC), unless configuration turns it off.</summary>
/// <param name="runner">The daily pass.</param>
/// <param name="configuration">The settings.</param>
public sealed class SelfBillingHostedService(SelfBillingRunner runner, IConfiguration configuration) : BackgroundService
{
    private static readonly TimeSpan RunAt = new(4, 40, 0);

    /// <summary>The wait until the next pass.</summary>
    /// <param name="now">The current time in UTC.</param>
    /// <returns>The delay.</returns>
    public static TimeSpan DelayUntilNextRun(DateTime now)
    {
        var next = now.Date + RunAt;
        return (next > now ? next : next.AddDays(1)) - now;
    }

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!configuration.GetValue("SupplierPortal:SelfBilling:Enabled", defaultValue: true))
        {
            return;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(DelayUntilNextRun(TimeProvider.System.GetUtcNow().UtcDateTime), stoppingToken).ConfigureAwait(false);
            _ = await runner.RunAsync(stoppingToken).ConfigureAwait(false);
        }
    }
}
