// <copyright file="NotificationHostedService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Api.PlatformNotifications;

/// <summary>Every minute sends the held messages, every 15 minutes evaluates the alert rules; "PlatformNotifications:Worker:Enabled" turns it off.</summary>
/// <param name="worker">The work.</param>
/// <param name="configuration">The configuration.</param>
/// <param name="logger">The log.</param>
public sealed partial class NotificationHostedService(NotificationWorker worker, IConfiguration configuration, ILogger<NotificationHostedService> logger) : BackgroundService
{
    private const int AlertEveryTicks = 15;

    /// <inheritdoc/>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "A failed run is retried at the next tick; the failure is logged.")]
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!configuration.GetValue("PlatformNotifications:Worker:Enabled", defaultValue: true))
        {
            return;
        }

        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(1));
        var tick = 0;
        while (await timer.WaitForNextTickAsync(stoppingToken).ConfigureAwait(false))
        {
            try
            {
                await worker.FlushAsync(stoppingToken).ConfigureAwait(false);
                if (++tick % AlertEveryTicks == 0)
                {
                    await worker.EvaluateAlertsAsync(stoppingToken).ConfigureAwait(false);
                }
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                Failed(logger, exception);
            }
        }
    }

    [LoggerMessage(EventId = 2601, Level = LogLevel.Error, Message = "The notification round failed")]
    private static partial void Failed(ILogger logger, Exception exception);
}
