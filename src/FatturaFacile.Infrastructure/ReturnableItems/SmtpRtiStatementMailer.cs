// <copyright file="SmtpRtiStatementMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ReturnableItems;
using FatturaFacile.Infrastructure.Mail;

namespace FatturaFacile.Infrastructure.ReturnableItems;

/// <summary>Mails the statement of returnable items with its PDF; the caller is told whether it left.</summary>
/// <param name="transport">The mail server.</param>
public sealed class SmtpRtiStatementMailer(IMailTransport transport) : IRtiStatementMailer
{
    /// <inheritdoc/>
    public Task<bool> SendAsync(string recipient, string subject, string body, byte[] pdf, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(pdf);
        return transport.TrySendAsync(
            new OutgoingMail(recipient, subject, body) { Attachments = [new MailAttachment("statement.pdf", "application/pdf", pdf)] },
            cancellationToken);
    }
}
