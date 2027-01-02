// <copyright file="SurveyHostedService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Hosting;

namespace FatturaFacile.Api.CustomerSatisfaction;

/// <summary>
/// Sends the due survey invitations every five minutes and schedules the semi-annual surveys once a day.
/// </summary>
/// <param name="runner">The runner.</param>
/// <param name="configuration">The configuration.</param>
public sealed class SurveyHostedService(SurveyWorkerRunner runner, IConfiguration configuration) : BackgroundService
{
    private const int TicksPerDay = 288;

    private static readonly TimeSpan Period = TimeSpan.FromMinutes(5);

    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (BuildTimeHost.IsDocumentGeneration || !configuration.GetValue("CustomerSatisfaction:Worker:Enabled", defaultValue: true))
        {
            return;
        }

        using var timer = new PeriodicTimer(Period);
        var tick = 0;
        while (await timer.WaitForNextTickAsync(stoppingToken).ConfigureAwait(false))
        {
            if (tick == 0)
            {
                _ = await runner.EnqueueSemiAnnualAsync(stoppingToken).ConfigureAwait(false);
            }

            tick = (tick + 1) % TicksPerDay;
            _ = await runner.SendDueAsync(stoppingToken).ConfigureAwait(false);
        }
    }
}
