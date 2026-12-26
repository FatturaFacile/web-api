// <copyright file="WorkflowClockHostedService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Workflows;

/// <summary>Runs the workflow clock every few minutes; "Workflows:Timeouts:Enabled" turns it off.</summary>
/// <param name="runner">The runner.</param>
/// <param name="configuration">The configuration.</param>
public sealed class WorkflowClockHostedService(WorkflowClockRunner runner, IConfiguration configuration) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(5);

    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!configuration.GetValue("Workflows:Timeouts:Enabled", defaultValue: true))
        {
            return;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(Interval, stoppingToken).ConfigureAwait(false);
            _ = await runner.RunAsync(stoppingToken).ConfigureAwait(false);
        }
    }
}
