// <copyright file="RecordSdiNotificationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sdi.Documents;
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

    private static bool Is(string? code, string expected) => string.Equals(code, expected, StringComparison.Ordinal);

    private static bool IsDelivery(string? code) => Is(code, SdiNotificationTypes.Rc) || Is(code, SdiNotificationTypes.Dt);

    private static string? IgnoredReason(SelfInvoice invoice, RecordSdiNotificationCommand request)
    {
        if (!string.IsNullOrWhiteSpace(request.SdiIdentificativo)
            && !string.IsNullOrEmpty(invoice.SdiIdentificativo)
            && !string.Equals(request.SdiIdentificativo, invoice.SdiIdentificativo, StringComparison.Ordinal))
        {
            return "RECEIPT_STALE_IGNORED";
        }

        var rejected = string.Equals(invoice.Status, SelfInvoiceStatuses.RejectedNs, StringComparison.Ordinal);
        var delivered = string.Equals(invoice.Status, SelfInvoiceStatuses.DeliveredRc, StringComparison.Ordinal);
        var outOfOrder = (rejected && IsDelivery(request.NotificationType)) || (delivered && Is(request.NotificationType, SdiNotificationTypes.Ns));
        return outOfOrder ? "RECEIPT_OUT_OF_ORDER" : null;
    }

    private static void Apply(SelfInvoice invoice, RecordSdiNotificationCommand request, DateTime now)
    {
        invoice.SdiIdentificativo = string.IsNullOrWhiteSpace(request.SdiIdentificativo) ? invoice.SdiIdentificativo : request.SdiIdentificativo;
        if (IsDelivery(request.NotificationType) && !string.Equals(invoice.Status, SelfInvoiceStatuses.DeliveredRc, StringComparison.Ordinal))
        {
            invoice.Status = SelfInvoiceStatuses.DeliveredRc;
            invoice.SdiStatus = SdiTransmissionStatuses.DeliveredRc;
            invoice.DeliveredAt = now;
        }
        else if (Is(request.NotificationType, SdiNotificationTypes.Ns) && !string.Equals(invoice.Status, SelfInvoiceStatuses.RejectedNs, StringComparison.Ordinal))
        {
            invoice.Status = SelfInvoiceStatuses.RejectedNs;
            invoice.SdiStatus = SdiTransmissionStatuses.RejectedNs;
            invoice.RejectedAt = now;
            invoice.RejectionCode = request.ErrorCode ?? SdiNotificationTypes.Ns;
            invoice.RejectionDescription = request.ErrorDescription;
        }
    }

    private async Task<SelfInvoiceDto> HandleCoreAsync(RecordSdiNotificationCommand request, CancellationToken cancellationToken)
    {
        var invoice = await finder.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!SelfInvoiceStateRules.CanReceiveNotification(invoice.Status))
        {
            throw EsterometroErrors.InvalidStateTransition(invoice.Status, "NOTIFICATION_" + request.NotificationType);
        }

        var previous = invoice.Status;
        var eventType = IgnoredReason(invoice, request);
        if (eventType is null)
        {
            var now = clock.UtcNow;
            Apply(invoice, request, now);
            await FollowEnvelopeAsync(invoice, request, now, cancellationToken).ConfigureAwait(false);
            eventType = "NOTIFICATION_" + request.NotificationType;
        }

        await logs.AddAsync(
            new SelfInvoiceSdiLog
            {
                SelfInvoiceId = invoice.Id,
                EventType = eventType,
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

        if (IsDelivery(request.NotificationType))
        {
            _ = document.TryTransition(FpaStatuses.Delivered);
        }
        else if (Is(request.NotificationType, SdiNotificationTypes.Mc))
        {
            _ = document.TryTransition(FpaStatuses.Undelivered);
        }
        else if (Is(request.NotificationType, SdiNotificationTypes.Ns))
        {
            var error = new SdiReceiptError(request.ErrorCode ?? "NS", request.ErrorDescription ?? string.Empty);
            document.Reject(now, now + ResubmissionWindow, SdiReceiptError.ToJson([error]));
        }

        documents.Update(document);
    }
}
