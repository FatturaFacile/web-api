// <copyright file="SmtpSddPreNotificationMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.SddCollections;
using FatturaFacile.Infrastructure.Mail;

namespace FatturaFacile.Infrastructure.Treasury;

/// <summary>Mails the advance notice of a direct debit; a failure is reported so the notice is recorded as failed.</summary>
/// <param name="transport">The mail server.</param>
public sealed class SmtpSddPreNotificationMailer(IMailTransport transport) : ISddPreNotificationMailer
{
    /// <inheritdoc/>
    public Task SendAsync(string recipient, string subject, string body, CancellationToken cancellationToken) =>
        transport.SendAsync(new OutgoingMail(recipient, subject, body), cancellationToken);
}
