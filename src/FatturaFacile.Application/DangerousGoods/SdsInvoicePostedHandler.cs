// <copyright file="SdsInvoicePostedHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using FatturaFacile.Application.Academy.Missions;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Queues the safety data sheets of a posted invoice. A failure never stops the invoice.</summary>
/// <param name="dispatch">The first supply rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="logger">The logger.</param>
public sealed partial class SdsInvoicePostedHandler(SdsDocumentDispatch dispatch, IUnitOfWork unitOfWork, ILogger<SdsInvoicePostedHandler> logger)
    : INotificationHandler<AcademyErpEventNotification>
{
    /// <inheritdoc/>
    public Task Handle(AcademyErpEventNotification notification, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notification);
        return HandleCoreAsync(notification, cancellationToken);
    }

    [LoggerMessage(EventId = 6001, Level = LogLevel.Error, Message = "Safety data sheet dispatch of invoice {InvoiceId} failed")]
    private static partial void LogFailure(ILogger logger, Exception exception, Guid invoiceId);

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "A safety data sheet must not break the invoice; the failure is logged.")]
    private async Task HandleCoreAsync(AcademyErpEventNotification notification, CancellationToken cancellationToken)
    {
        if (!string.Equals(notification.EventName, AcademyErpEvents.InvoicePosted, StringComparison.Ordinal)
            || !notification.Payload.TryGetProperty("invoice_id", out var value)
            || value.ValueKind != JsonValueKind.String
            || !value.TryGetGuid(out var invoiceId))
        {
            return;
        }

        try
        {
            if (await dispatch.ForInvoiceAsync(invoiceId, cancellationToken).ConfigureAwait(false) > 0)
            {
                _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            }
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            LogFailure(logger, exception, invoiceId);
        }
    }
}
