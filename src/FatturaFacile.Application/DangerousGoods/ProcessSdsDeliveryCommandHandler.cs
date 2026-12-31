// <copyright file="ProcessSdsDeliveryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Security.Cryptography;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Communication;
using FatturaFacile.Application.Inventory.SafetySheets;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>
/// Handles <see cref="ProcessSdsDeliveryCommand"/>: the stored file is checked against the fingerprint of the ledger row before it leaves through the
/// email channel of the company. A row is marked sent only when the channel really handed the message over.
/// </summary>
/// <param name="deliveries">The ledger.</param>
/// <param name="revisions">The revisions.</param>
/// <param name="products">The products.</param>
/// <param name="storage">The files.</param>
/// <param name="texts">The translated texts.</param>
/// <param name="channel">The mail channel.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one dispatch, injected.")]
public sealed class ProcessSdsDeliveryCommandHandler(
    IRepository<CustomerSdsDelivery> deliveries,
    IRepository<SdsDocumentRevision> revisions,
    IRepository<CatalogProduct> products,
    SafetySheetFileStorage storage,
    DangerousGoodsTexts texts,
    CommunicationDispatcher channel,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock)
    : IRequestHandler<ProcessSdsDeliveryCommand, bool>
{
    private const int MaxErrorLength = 500;

    /// <inheritdoc/>
    public Task<bool> Handle(ProcessSdsDeliveryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Any sending failure is recorded on the evidentiary ledger entry.")]
    private async Task<bool> HandleCoreAsync(ProcessSdsDeliveryCommand request, CancellationToken cancellationToken)
    {
        if (await deliveries.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) is not { DeliveryStatus: "queued" } delivery)
        {
            return false;
        }

        try
        {
            delivery.ErrorMessage = await SendAsync(delivery, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            delivery.ErrorMessage = exception.Message;
        }

        var sent = delivery.ErrorMessage is null;
        delivery.DeliveryStatus = sent ? "sent" : "failed";
        delivery.SentAt = sent ? clock.UtcNow : null;
        if (delivery.ErrorMessage is { Length: > MaxErrorLength } error)
        {
            delivery.ErrorMessage = error[..MaxErrorLength];
        }

        // The message may already be out: the outcome is written even when the worker is stopping.
        _ = await unitOfWork.SaveChangesAsync(CancellationToken.None).ConfigureAwait(false);
        return sent;
    }

    /// <summary>Sends the sheet of a ledger row.</summary>
    /// <param name="delivery">The ledger row.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Null when the message left, otherwise why it did not.</returns>
    private async Task<string?> SendAsync(CustomerSdsDelivery delivery, CancellationToken cancellationToken)
    {
        var revision = await revisions.GetByIdAsync(delivery.SdsDocumentRevisionId, cancellationToken).ConfigureAwait(false);
        var recipient = delivery.RecipientPec ?? delivery.RecipientEmail;
        if (revision is null || recipient is null)
        {
            return "SDS_REVISION_OR_RECIPIENT_MISSING";
        }

        SafetySheetFile file;
        try
        {
            file = await storage.LoadAsync(revision.FilePath, revision.FileName, "application/pdf", cancellationToken).ConfigureAwait(false);
        }
        catch (EntityNotFoundException)
        {
            return "SDS_FILE_MISSING";
        }

        if (!string.Equals(Convert.ToHexStringLower(SHA256.HashData(file.Content.Span)), delivery.SdsSha256Snapshot, StringComparison.Ordinal))
        {
            return "SDS_INTEGRITY_MISMATCH";
        }

        var product = await products.GetByIdAsync(delivery.ProductId, cancellationToken).ConfigureAwait(false);
        var values = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["product"] = product?.Name,
            ["version"] = revision.VersionNumber,
            ["date"] = revision.RevisionDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        };
        var subject = await texts.TextAsync(delivery.LanguageSent, "ADR.MAIL.SUBJECT", values, cancellationToken).ConfigureAwait(false);
        var body = await texts.TextAsync(delivery.LanguageSent, "ADR.MAIL.BODY", values, cancellationToken).ConfigureAwait(false);
        var setting = await channel.SettingAsync(CommunicationChannelCodes.Email, cancellationToken).ConfigureAwait(false);
        var message = new OutboundMessage(CommunicationChannelCodes.Email, recipient, subject, body, Locale: delivery.LanguageSent)
        {
            MessageType = DeliveryMessageTypes.Document,
            DocumentType = "sds_revision",
            DocumentId = revision.Id,
            Attachment = new TransportAttachment(file.FileName, file.ContentType, file.Content),
        };
        var log = await channel.DispatchAsync(message, setting, cancellationToken).ConfigureAwait(false);
        if (string.Equals(log.Status, DeliveryStatuses.Sent, StringComparison.Ordinal))
        {
            delivery.ProviderMessageId = log.ProviderReference;
            return null;
        }

        return log.Error ?? "MAIL_CHANNEL_SIMULATED";
    }
}
