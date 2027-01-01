// <copyright file="SmtpCrmCampaignMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Campaigns;
using FatturaFacile.Infrastructure.Mail;

namespace FatturaFacile.Infrastructure.Crm;

/// <summary>Mails the message of a CRM campaign.</summary>
/// <param name="transport">The mail server.</param>
public sealed class SmtpCrmCampaignMailer(IMailTransport transport) : ICrmCampaignMailer
{
    /// <inheritdoc/>
    public Task SendAsync(string recipient, string subject, string body, CancellationToken cancellationToken) =>
        transport.SendAsync(new OutgoingMail(recipient, subject, body), cancellationToken);
}
