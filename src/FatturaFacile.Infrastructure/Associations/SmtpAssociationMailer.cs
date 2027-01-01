// <copyright file="SmtpAssociationMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Infrastructure.Mail;

namespace FatturaFacile.Infrastructure.Associations;

/// <summary>Mails the notices of the associations; a failed delivery never fails the operation that asked for it.</summary>
/// <param name="transport">The mail server.</param>
public sealed class SmtpAssociationMailer(IMailTransport transport) : IAssociationMailer
{
    /// <inheritdoc/>
    public Task SendAsync(string recipient, string subject, string line, CancellationToken cancellationToken) =>
        transport.TrySendAsync(new OutgoingMail(recipient, subject, line), cancellationToken);
}
