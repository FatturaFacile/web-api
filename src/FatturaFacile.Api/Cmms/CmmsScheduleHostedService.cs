// <copyright file="CmmsScheduleHostedService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Cmms;

/// <summary>Runs the CMMS evaluations daily at 04:30 UTC unless "Cmms:ScheduleProcessor:Enabled" is false.</summary>
/// <param name="runner">The runner.</param>
/// <param name="configuration">The configuration.</param>
public sealed class CmmsScheduleHostedService(CmmsScheduleRunner runner, IConfiguration configuration) : BackgroundService
{
    private static readonly TimeSpan RunAt = new(4, 30, 0);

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
        if (!configuration.GetValue("Cmms:ScheduleProcessor:Enabled", defaultValue: true))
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
