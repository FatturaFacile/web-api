// <copyright file="UnavailableCrmCampaignMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Campaigns;
using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.Infrastructure.Crm;

/// <summary>Refuses to send a campaign with a 503 problem when no mail transport is configured.</summary>
public sealed class UnavailableCrmCampaignMailer : ICrmCampaignMailer
{
    /// <inheritdoc/>
    public Task SendAsync(string recipient, string subject, string body, CancellationToken cancellationToken) =>
        Task.FromException(new ServiceUnavailableException("crm_campaign_mail_unavailable", "No mail transport is configured to send campaigns."));
}
