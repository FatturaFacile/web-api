// <copyright file="SmtpDunningNoticeTransport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Dispatch;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Infrastructure.Mail;

namespace FatturaFacile.Infrastructure.DebtCollection;

/// <summary>
/// Delivers the dunning notices by email through the installation mail server. The other channels (SMS, WhatsApp, PEC) have
/// no connected transport and stay reported as failed, so nothing is recorded as sent when nothing went out.
/// </summary>
/// <param name="transport">The mail server.</param>
public sealed class SmtpDunningNoticeTransport(IMailTransport transport) : IDunningNoticeTransport
{
    /// <summary>The error stored on a notice the mail server did not accept.</summary>
    public const string NotAccepted = "The mail server did not accept the message.";

    /// <inheritdoc/>
    public Task<DunningDeliveryResult> DeliverAsync(DunningDelivery delivery, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(delivery);
        return string.Equals(delivery.Channel, DunningChannels.Email, StringComparison.Ordinal)
            ? MailAsync(delivery, cancellationToken)
            : Task.FromResult(DunningDeliveryResult.Failed(LoggingDunningNoticeTransport.NotConfigured));
    }

    private async Task<DunningDeliveryResult> MailAsync(DunningDelivery delivery, CancellationToken cancellationToken)
    {
        var mail = new OutgoingMail(delivery.Recipient, delivery.Subject, delivery.Body)
        {
            Attachments = delivery.AttachmentName is { } name && !delivery.Attachment.IsEmpty
                ? [new MailAttachment(name, "application/pdf", delivery.Attachment)]
                : [],
        };
        return await transport.TrySendAsync(mail, cancellationToken).ConfigureAwait(false)
            ? DunningDeliveryResult.Delivered()
            : DunningDeliveryResult.Failed(NotAccepted);
    }
}
