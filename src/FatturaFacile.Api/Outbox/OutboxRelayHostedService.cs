// <copyright file="OutboxRelayHostedService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Application.Outbox;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Api.Outbox;

/// <summary>Runs the outbox relay every "Outbox:PollingInterval" unless "Outbox:RelayEnabled" is false.</summary>
/// <param name="relay">The relay.</param>
/// <param name="options">The settings.</param>
/// <param name="logger">The logger.</param>
public sealed partial class OutboxRelayHostedService(OutboxRelay relay, IOptions<OutboxOptions> options, ILogger<OutboxRelayHostedService> logger)
    : BackgroundService
{
    /// <inheritdoc/>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "A failed run is retried at the next tick; it must not stop the host.")]
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var settings = options.Value;
        if (BuildTimeHost.IsDocumentGeneration || !settings.RelayEnabled)
        {
            return;
        }

        using var timer = new PeriodicTimer(settings.PollingInterval);
        while (await timer.WaitForNextTickAsync(stoppingToken).ConfigureAwait(false))
        {
            try
            {
                _ = await relay.RunAsync(stoppingToken).ConfigureAwait(false);
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                LogRunFailed(logger, exception);
            }
        }
    }

    [LoggerMessage(EventId = 3430, Level = LogLevel.Error, Message = "The outbox relay run failed")]
    private static partial void LogRunFailed(ILogger logger, Exception exception);
}
