// <copyright file="FiscalClosureCompleter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>
/// The steps after a closure is committed: the transmission and the ledger entry. Each can fail without losing the closure, and the retry
/// completes what is missing.
/// </summary>
/// <param name="closures">The closures.</param>
/// <param name="transmitter">The transmitter.</param>
/// <param name="ledger">The ledger poster.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="logger">The logger.</param>
public sealed partial class FiscalClosureCompleter(
    IRepository<DailyCorrispettiviClosure> closures,
    FiscalClosureTransmitter transmitter,
    FiscalClosureLedgerPoster ledger,
    IUnitOfWork unitOfWork,
    ILogger<FiscalClosureCompleter> logger)
{
    /// <summary>Posts the ledger entry of a closure that has none; a refusal of the ledger is logged and leaves the closure unposted.</summary>
    /// <param name="closureId">The closure.</param>
    /// <param name="currency">The currency of the device.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task PostAsync(Guid closureId, string currency, CancellationToken cancellationToken)
    {
        try
        {
            var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
            await using (transaction.ConfigureAwait(false))
            {
                var closure = await LoadAsync(closureId, cancellationToken).ConfigureAwait(false);
                if (closure.JournalEntryId is null)
                {
                    closure.JournalEntryId = await ledger.PostAsync(closure, currency, cancellationToken).ConfigureAwait(false);
                    _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                }

                await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            }
        }
        catch (Exception exception) when (exception is DomainException or UniqueConstraintViolationException)
        {
            unitOfWork.DiscardChanges();
            LogNotPosted(logger, closureId, exception);
        }
    }

    /// <summary>Sends the closure and saves the answer.</summary>
    /// <param name="closureId">The closure.</param>
    /// <param name="device">The device.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task TransmitAsync(Guid closureId, FiscalPrinterDevice device, CancellationToken cancellationToken)
    {
        var closure = await LoadAsync(closureId, cancellationToken).ConfigureAwait(false);
        await transmitter.TransmitAsync(closure, device, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "The Z closure {ClosureId} was not posted to the ledger.")]
    private static partial void LogNotPosted(ILogger logger, Guid closureId, Exception exception);

    private async Task<DailyCorrispettiviClosure> LoadAsync(Guid id, CancellationToken cancellationToken) =>
        await closures.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(DailyCorrispettiviClosure), id);
}
