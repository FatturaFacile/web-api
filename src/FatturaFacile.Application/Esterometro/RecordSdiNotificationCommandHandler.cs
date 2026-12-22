// <copyright file="RecordSdiNotificationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Esterometro;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sdi;
using MediatR;

namespace FatturaFacile.Application.Esterometro;

/// <summary>
/// Handles <see cref="RecordSdiNotificationCommand"/>: a delivery receipt (RC) delivers the self-invoice, a rejection (NS) rejects it
/// and the other receipts are kept in the history. The envelope of the transmission follows.
/// </summary>
/// <param name="finder">The finder.</param>
/// <param name="logs">The history.</param>
/// <param name="documents">The envelopes.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordSdiNotificationCommandHandler(
    SelfInvoiceFinder finder,
    IRepository<SelfInvoiceSdiLog> logs,
    IRepository<FpaDocument> documents,
    SelfInvoicePresenter presenter,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<RecordSdiNotificationCommand, SelfInvoiceDto>
{
    private static readonly TimeSpan ResubmissionWindow = TimeSpan.FromDays(5);

    /// <inheritdoc/>
    public Task<SelfInvoiceDto> Handle(RecordSdiNotificationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SelfInvoiceDto> HandleCoreAsync(RecordSdiNotificationCommand request, CancellationToken cancellationToken)
    {
        var invoice = await finder.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!SelfInvoiceStateRules.CanReceiveNotification(invoice.Status))
        {
            throw EsterometroErrors.InvalidStateTransition(invoice.Status, "NOTIFICATION_" + request.NotificationType);
        }

        var previous = invoice.Status;
        var now = clock.UtcNow;
        invoice.SdiIdentificativo = string.IsNullOrWhiteSpace(request.SdiIdentificativo) ? invoice.SdiIdentificativo : request.SdiIdentificativo;
        switch (request.NotificationType)
        {
            case SdiNotificationTypes.Rc:
                invoice.Status = SelfInvoiceStatuses.DeliveredRc;
                invoice.SdiStatus = SdiTransmissionStatuses.DeliveredRc;
                invoice.DeliveredAt = now;
                break;
            case SdiNotificationTypes.Ns:
                invoice.Status = SelfInvoiceStatuses.RejectedNs;
                invoice.SdiStatus = SdiTransmissionStatuses.RejectedNs;
                invoice.RejectedAt = now;
                invoice.RejectionCode = request.ErrorCode;
                invoice.RejectionDescription = request.ErrorDescription;
                break;
            default:
                break;
        }

        await FollowEnvelopeAsync(invoice, request, now, cancellationToken).ConfigureAwait(false);
        await logs.AddAsync(
            new SelfInvoiceSdiLog
            {
                SelfInvoiceId = invoice.Id,
                EventType = "NOTIFICATION_" + request.NotificationType,
                FromStatus = previous,
                ToStatus = invoice.Status,
                SdiIdentificativo = request.SdiIdentificativo,
                SdiFilename = invoice.SdiFilename,
                ErrorCode = request.ErrorCode,
                ErrorDescription = request.ErrorDescription,
                RawPayload = request.RawPayload ?? JsonSerializer.Serialize(new Dictionary<string, string?>(StringComparer.Ordinal) { ["notification_type"] = request.NotificationType }),
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentDetailAsync(invoice, request.IncludeXml, cancellationToken).ConfigureAwait(false);
    }

    private async Task FollowEnvelopeAsync(SelfInvoice invoice, RecordSdiNotificationCommand request, DateTime now, CancellationToken cancellationToken)
    {
        if (invoice.LinkedFpaDocumentId is not { } id || await documents.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is not { } document)
        {
            return;
        }

        switch (request.NotificationType)
        {
            case SdiNotificationTypes.Rc:
                _ = document.TryTransition(FpaStatuses.Delivered);
                break;
            case SdiNotificationTypes.Mc:
                _ = document.TryTransition(FpaStatuses.Undelivered);
                break;
            case SdiNotificationTypes.Ns:
                var error = new SdiReceiptError(request.ErrorCode ?? "NS", request.ErrorDescription ?? string.Empty);
                document.Reject(now, now + ResubmissionWindow, SdiReceiptError.ToJson([error]));
                break;
            default:
                break;
        }

        documents.Update(document);
    }
}
