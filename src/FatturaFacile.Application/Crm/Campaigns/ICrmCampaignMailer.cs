// <copyright file="ICrmCampaignMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Campaigns;

/// <summary>Delivers the message of a CRM campaign to one address.</summary>
public interface ICrmCampaignMailer
{
    /// <summary>Sends the message.</summary>
    /// <param name="recipient">The address.</param>
    /// <param name="subject">The subject.</param>
    /// <param name="body">The plain text body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the message was handed to the mail transport.</returns>
    public Task SendAsync(string recipient, string subject, string body, CancellationToken cancellationToken);
}
