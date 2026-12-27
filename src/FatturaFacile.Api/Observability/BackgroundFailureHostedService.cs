// <copyright file="BackgroundFailureHostedService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Siem;
using FatturaFacile.Domain.Siem;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Api.Observability;

/// <summary>Stores the failures of background work collected by <see cref="BackgroundFailureSink"/>.</summary>
/// <param name="sink">The collected failures.</param>
/// <param name="ledger">The ledger.</param>
/// <param name="options">The SIEM settings.</param>
/// <param name="logger">The logger.</param>
public sealed partial class BackgroundFailureHostedService(
    BackgroundFailureSink sink,
    ISiemLedger ledger,
    IOptions<SiemOptions> options,
    ILogger<BackgroundFailureHostedService> logger) : BackgroundService
{
    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (await sink.Pending.WaitToReadAsync(stoppingToken).ConfigureAwait(false))
        {
            var batch = new List<TechnicalErrorLog>();
            while (batch.Count < 100 && sink.Pending.TryRead(out var error))
            {
                batch.Add(error);
            }

            if (options.Value.Enabled)
            {
                await StoreAsync(batch, stoppingToken).ConfigureAwait(false);
            }
        }
    }

    // Below the error level and not from a runner: a failure here cannot feed the sink again.
    [LoggerMessage(EventId = 3202, Level = LogLevel.Warning, Message = "Background failures could not be stored")]
    private static partial void NotStored(ILogger logger, Exception exception);

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Recording a failure must not stop the host.")]
    private async Task StoreAsync(List<TechnicalErrorLog> batch, CancellationToken cancellationToken)
    {
        try
        {
            await ledger.AddErrorsAsync(batch, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            NotStored(logger, exception);
        }
    }
}
