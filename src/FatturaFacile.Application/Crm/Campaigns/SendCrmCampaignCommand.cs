// <copyright file="SendCrmCampaignCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Campaigns;

/// <summary>E-mails a campaign to the members who opted in and were not written to yet.</summary>
public sealed record SendCrmCampaignCommand : ICommand<CrmCampaignSendDto>
{
    /// <summary>Gets the campaign.</summary>
    public Guid CampaignId { get; init; }

    /// <summary>Gets the subject.</summary>
    public string? Subject { get; init; }

    /// <summary>Gets the body.</summary>
    public string? Body { get; init; }
}
