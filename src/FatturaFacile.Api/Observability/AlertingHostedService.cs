// <copyright file="AlertingHostedService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Observability;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Api.Observability;

/// <summary>Records a metric snapshot, evaluates the alert rules and updates the daily availability; "Observability:SnapshotsEnabled" turns it off.</summary>
/// <param name="scopes">The scope factory.</param>
/// <param name="options">The settings.</param>
/// <param name="logger">The logger.</param>
public sealed partial class AlertingHostedService(
    IServiceScopeFactory scopes,
    IOptions<ObservabilityOptions> options,
    ILogger<AlertingHostedService> logger) : BackgroundService
{
    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!options.Value.SnapshotsEnabled)
        {
            return;
        }

        var interval = TimeSpan.FromSeconds(Math.Max(10, options.Value.SnapshotIntervalSeconds));
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(interval, stoppingToken).ConfigureAwait(false);
            await RunAsync(stoppingToken).ConfigureAwait(false);
        }
    }

    [LoggerMessage(EventId = 3205, Level = LogLevel.Error, Message = "The alerting round failed")]
    private static partial void RoundFailed(ILogger logger, Exception exception);

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "The next round must still run.")]
    private async Task RunAsync(CancellationToken cancellationToken)
    {
        try
        {
            var scope = scopes.CreateAsyncScope();
            await using (scope.ConfigureAwait(false))
            {
                using var global = scope.ServiceProvider.GetRequiredService<ITenantProvider>().BeginGlobalScope();
                await scope.ServiceProvider.GetRequiredService<SnapshotRecorder>().RecordAsync(cancellationToken).ConfigureAwait(false);
                _ = await scope.ServiceProvider.GetRequiredService<AlertRuleEvaluator>().EvaluateAsync(cancellationToken).ConfigureAwait(false);
                await scope.ServiceProvider.GetRequiredService<StatusDailyRollup>().RecordAsync(cancellationToken).ConfigureAwait(false);
            }
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            RoundFailed(logger, exception);
        }
    }
}
