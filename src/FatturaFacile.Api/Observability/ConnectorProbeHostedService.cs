// <copyright file="ConnectorProbeHostedService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Observability;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Api.Observability;

/// <summary>Probes the connectors and prunes old diagnostics; "Observability:ProbesEnabled" turns it off.</summary>
/// <param name="scopes">The scope factory.</param>
/// <param name="options">The settings.</param>
/// <param name="logger">The logger.</param>
public sealed partial class ConnectorProbeHostedService(
    IServiceScopeFactory scopes,
    IOptions<ObservabilityOptions> options,
    ILogger<ConnectorProbeHostedService> logger) : BackgroundService
{
    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!options.Value.ProbesEnabled)
        {
            return;
        }

        var interval = TimeSpan.FromMinutes(Math.Max(1, options.Value.ProbeIntervalMinutes));
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(interval, stoppingToken).ConfigureAwait(false);
            await RunAsync(stoppingToken).ConfigureAwait(false);
        }
    }

    [LoggerMessage(EventId = 3203, Level = LogLevel.Error, Message = "The connector probe round failed")]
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
                _ = await scope.ServiceProvider.GetRequiredService<ISender>().Send(new ProbeConnectorsCommand(Key: null), cancellationToken).ConfigureAwait(false);
                _ = await scope.ServiceProvider.GetRequiredService<RetentionPruner>().PruneAsync(cancellationToken).ConfigureAwait(false);
            }
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            RoundFailed(logger, exception);
        }
    }
}
