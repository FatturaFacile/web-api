// <copyright file="SdsDeliveryNoteDispatchObserver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Sales.DeliveryNotes;
using FatturaFacile.Domain.Sales;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Queues the safety data sheets of an issued delivery note. A failure never stops the delivery note.</summary>
/// <param name="dispatch">The first supply rules.</param>
/// <param name="logger">The logger.</param>
public sealed partial class SdsDeliveryNoteDispatchObserver(SdsDocumentDispatch dispatch, ILogger<SdsDeliveryNoteDispatchObserver> logger)
    : IDeliveryNoteDispatchObserver
{
    /// <inheritdoc/>
    public Task DispatchedAsync(DeliveryNote note, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(note);
        return DispatchedCoreAsync(note, cancellationToken);
    }

    [LoggerMessage(EventId = 6002, Level = LogLevel.Error, Message = "Safety data sheet dispatch of delivery note {DeliveryNoteId} failed")]
    private static partial void LogFailure(ILogger logger, Exception exception, Guid deliveryNoteId);

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "A safety data sheet must not break the delivery note; the failure is logged.")]
    private async Task DispatchedCoreAsync(DeliveryNote note, CancellationToken cancellationToken)
    {
        try
        {
            _ = await dispatch.ForDeliveryNoteAsync(note, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            LogFailure(logger, exception, note.Id);
        }
    }
}
