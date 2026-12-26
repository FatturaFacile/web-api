// <copyright file="BiSnapshotHostedService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.BusinessIntelligence;

/// <summary>Takes the scheduled snapshots daily at 03:15 UTC unless "BusinessIntelligence:Snapshots:Enabled" is false.</summary>
/// <param name="runner">The runner.</param>
/// <param name="configuration">The configuration.</param>
public sealed class BiSnapshotHostedService(BiSnapshotRunner runner, IConfiguration configuration) : BackgroundService
{
    private static readonly TimeSpan RunAt = new(3, 15, 0);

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
        if (!configuration.GetValue("BusinessIntelligence:Snapshots:Enabled", defaultValue: true))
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
