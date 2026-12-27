// <copyright file="WebhookDeliveryHostedService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Hosting;

namespace FatturaFacile.Api.Integrations;

/// <summary>Sends the due webhooks every few seconds unless "Integrations:Webhooks:Worker:Enabled" is false.</summary>
/// <param name="runner">The runner.</param>
/// <param name="configuration">The configuration.</param>
public sealed class WebhookDeliveryHostedService(WebhookDeliveryRunner runner, IConfiguration configuration) : BackgroundService
{
    private static readonly TimeSpan Period = TimeSpan.FromSeconds(15);

    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (BuildTimeHost.IsDocumentGeneration || !configuration.GetValue("Integrations:Webhooks:Worker:Enabled", defaultValue: true))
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
