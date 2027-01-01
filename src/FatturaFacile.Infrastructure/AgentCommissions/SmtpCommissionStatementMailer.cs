// <copyright file="SmtpCommissionStatementMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Statements;
using FatturaFacile.Infrastructure.Mail;

namespace FatturaFacile.Infrastructure.AgentCommissions;

/// <summary>Mails a commission statement to the agent; a failure is reported so the dispatch is not noted.</summary>
/// <param name="transport">The mail server.</param>
public sealed class SmtpCommissionStatementMailer(IMailTransport transport) : ICommissionStatementMailer
{
    /// <inheritdoc/>
    public Task SendAsync(CommissionStatementMail mail, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(mail);
        var type = mail.AttachmentName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) ? "application/pdf" : "application/octet-stream";
        return transport.SendAsync(
            new OutgoingMail(mail.Recipient, mail.Subject, mail.Body) { Attachments = [new MailAttachment(mail.AttachmentName, type, mail.Attachment)] },
            cancellationToken);
    }
}
