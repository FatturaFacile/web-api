// <copyright file="ConsignmentDeadlineHostedService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Hosting;

namespace FatturaFacile.Api.ConsignmentStock;

/// <summary>
/// Checks the consignment deadlines several times a day; alerts and invoices are sent once per lot.
/// </summary>
/// <param name="runner">The runner.</param>
/// <param name="configuration">The configuration.</param>
public sealed class ConsignmentDeadlineHostedService(ConsignmentDeadlineRunner runner, IConfiguration configuration) : BackgroundService
{
    private static readonly TimeSpan Period = TimeSpan.FromHours(6);

    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (BuildTimeHost.IsDocumentGeneration || !configuration.GetValue("ConsignmentStock:Deadlines:Worker:Enabled", defaultValue: true))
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
