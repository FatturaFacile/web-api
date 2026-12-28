// <copyright file="ExportScheduleHostedService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Analytics;

/// <summary>Runs the due export schedules every minute unless "Analytics:ExportSchedules:Enabled" is false.</summary>
/// <param name="runner">The runner.</param>
/// <param name="configuration">The configuration.</param>
public sealed class ExportScheduleHostedService(ExportScheduleRunner runner, IConfiguration configuration) : BackgroundService
{
    private static readonly TimeSpan Period = TimeSpan.FromMinutes(1);

    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!configuration.GetValue("Analytics:ExportSchedules:Enabled", defaultValue: true))
        {
            return;
        }

        using var timer = new PeriodicTimer(Period);
        while (await timer.WaitForNextTickAsync(stoppingToken).ConfigureAwait(false))
        {
            _ = await runner.RunAsync(stoppingToken).ConfigureAwait(false);
        }
    }
}
