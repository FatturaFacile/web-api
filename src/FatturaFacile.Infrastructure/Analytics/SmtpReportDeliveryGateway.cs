// <copyright file="SmtpReportDeliveryGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Schedules;
using FatturaFacile.Infrastructure.Mail;

namespace FatturaFacile.Infrastructure.Analytics;

/// <summary>
/// Mails scheduled reports through the installation mail server. Telegram, webhook and SFTP have no connected transport and
/// keep failing.
/// </summary>
/// <param name="transport">The mail server.</param>
/// <param name="texts">The texts.</param>
public sealed class SmtpReportDeliveryGateway(IMailTransport transport, MailTexts texts) : IReportDeliveryGateway
{
    private const string EmailChannel = "email";

    /// <inheritdoc/>
    public Task SendAsync(ReportDelivery delivery, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(delivery);
        return string.Equals(delivery.Channel, EmailChannel, StringComparison.OrdinalIgnoreCase)
            ? MailAsync(delivery, cancellationToken)
            : throw new NotSupportedException($"No transport is configured for the {delivery.Channel} channel.");
    }

    private async Task MailAsync(ReportDelivery delivery, CancellationToken cancellationToken)
    {
        var values = new Dictionary<string, object?>(StringComparer.Ordinal) { ["name"] = delivery.ReportName };
        var subject = await texts.GetAsync("report_subject", "Report :name", delivery.Locale, values, cancellationToken).ConfigureAwait(false);
        var body = await texts.GetAsync("report_body", "Attached is the report :name.", delivery.Locale, values, cancellationToken).ConfigureAwait(false);
        foreach (var recipient in delivery.Recipients)
        {
            var mail = new OutgoingMail(recipient, subject, body)
            {
                Attachments = [new MailAttachment(delivery.FileName, "application/octet-stream", delivery.Content)],
            };
            await transport.SendAsync(mail, cancellationToken).ConfigureAwait(false);
        }
    }
}
