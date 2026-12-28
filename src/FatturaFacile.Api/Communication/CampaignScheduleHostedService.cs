// <copyright file="CampaignScheduleHostedService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Api.Communication;

/// <summary>Sends the due campaigns every minute unless "Communication:CampaignWorker:Enabled" is false.</summary>
/// <param name="runner">The runner.</param>
/// <param name="configuration">The configuration.</param>
/// <param name="logger">The log.</param>
public sealed partial class CampaignScheduleHostedService(CampaignScheduleRunner runner, IConfiguration configuration, ILogger<CampaignScheduleHostedService> logger) : BackgroundService
{
    private static readonly TimeSpan Period = TimeSpan.FromMinutes(1);

    /// <inheritdoc/>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "A failed run is retried at the next tick; the failure is logged.")]
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!configuration.GetValue("Communication:CampaignWorker:Enabled", defaultValue: true))
        {
            return;
        }

        using var timer = new PeriodicTimer(Period);
        while (await timer.WaitForNextTickAsync(stoppingToken).ConfigureAwait(false))
        {
            try
            {
                _ = await runner.RunAsync(stoppingToken).ConfigureAwait(false);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                LogFailed(logger, exception);
            }
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Campaign schedule run failed")]
    private static partial void LogFailed(ILogger logger, Exception exception);
}
