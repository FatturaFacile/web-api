// <copyright file="KpiSnapshotHostedService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Analytics;

/// <summary>Refreshes the KPI snapshots daily at 02:15 UTC unless "Analytics:KpiSnapshots:Enabled" is false.</summary>
/// <param name="runner">The runner.</param>
/// <param name="configuration">The configuration.</param>
public sealed class KpiSnapshotHostedService(KpiSnapshotRunner runner, IConfiguration configuration) : BackgroundService
{
    private static readonly TimeSpan RunAt = new(2, 15, 0);

    /// <summary>The wait until the next daily run.</summary>
    /// <param name="now">The current UTC time.</param>
    /// <returns>A positive delay of at most one day.</returns>
    public static TimeSpan DelayUntilNextRun(DateTime now)
    {
        var next = now.Date + RunAt;
        return (next > now ? next : next.AddDays(1)) - now;
    }

    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!configuration.GetValue("Analytics:KpiSnapshots:Enabled", defaultValue: true))
        {
            return;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(DelayUntilNextRun(TimeProvider.System.GetUtcNow().UtcDateTime), stoppingToken).ConfigureAwait(false);
            _ = await runner.RunAsync(day: null, stoppingToken).ConfigureAwait(false);
        }
    }
}
