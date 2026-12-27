// <copyright file="OaiTransmissionHostedService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Hosting;

namespace FatturaFacile.Api.OpenApiInvoice;

/// <summary>Transmits the queued invoices and applies the callbacks every few seconds unless "OpenApiInvoice:Worker:Enabled" is false.</summary>
/// <param name="runner">The runner.</param>
/// <param name="configuration">The configuration.</param>
public sealed class OaiTransmissionHostedService(OaiTransmissionRunner runner, IConfiguration configuration) : BackgroundService
{
    private static readonly TimeSpan Period = TimeSpan.FromSeconds(10);

    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (BuildTimeHost.IsDocumentGeneration || !configuration.GetValue("OpenApiInvoice:Worker:Enabled", defaultValue: true))
        {
            return;
        }

        using var timer = new PeriodicTimer(Period);
        while (await timer.WaitForNextTickAsync(stoppingToken).ConfigureAwait(false))
        {
            _ = await runner.RunAsync(stoppingToken).ConfigureAwait(false);
            _ = await runner.ApplyCallbacksAsync(stoppingToken).ConfigureAwait(false);
        }
    }
}
