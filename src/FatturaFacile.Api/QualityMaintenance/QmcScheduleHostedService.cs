// <copyright file="QmcScheduleHostedService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.QualityMaintenance;

/// <summary>Runs the maintenance schedules daily at 04:10 UTC unless "QualityMaintenance:ScheduleProcessor:Enabled" is false.</summary>
/// <param name="runner">The runner.</param>
/// <param name="configuration">The configuration.</param>
public sealed class QmcScheduleHostedService(QmcScheduleRunner runner, IConfiguration configuration) : BackgroundService
{
    private static readonly TimeSpan RunAt = new(4, 10, 0);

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
        if (!configuration.GetValue("QualityMaintenance:ScheduleProcessor:Enabled", defaultValue: true))
        {
            return;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(DelayUntilNextRun(TimeProvider.System.GetUtcNow().UtcDateTime), stoppingToken).ConfigureAwait(false);
            _ = await runner.RunAsync(dryRun: false, stoppingToken).ConfigureAwait(false);
        }
    }
}
