// <copyright file="CollaborationWorkspaceHostedService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Api.CollaborationWorkspace;

/// <summary>Every minute the approval cards, every quarter of an hour the calendars.</summary>
/// <param name="runner">The work.</param>
/// <param name="configuration">The settings; "CollaborationWorkspace:Worker:Enabled" switches it off.</param>
/// <param name="logger">The log.</param>
public sealed partial class CollaborationWorkspaceHostedService(
    CollaborationWorkspaceRunner runner,
    IConfiguration configuration,
    ILogger<CollaborationWorkspaceHostedService> logger) : BackgroundService
{
    private const int CalendarEveryTicks = 15;

    private static readonly TimeSpan Period = TimeSpan.FromMinutes(1);

    /// <inheritdoc/>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "A failed run is retried at the next tick; the failure is logged.")]
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!configuration.GetValue("CollaborationWorkspace:Worker:Enabled", defaultValue: true))
        {
            return;
        }

        var tick = 0;
        using var timer = new PeriodicTimer(Period);
        while (await timer.WaitForNextTickAsync(stoppingToken).ConfigureAwait(false))
        {
            tick = (tick + 1) % CalendarEveryTicks;
            try
            {
                await runner.RunAsync(tick == 0, stoppingToken).ConfigureAwait(false);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                LogFailed(logger, exception);
            }
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Collaboration workspace run failed")]
    private static partial void LogFailed(ILogger logger, Exception exception);
}
