// <copyright file="AddCrmCampaignMembersCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Campaigns;

/// <summary>Adds one contact, one lead or every member of a segment to a campaign.</summary>
public sealed record AddCrmCampaignMembersCommand : ICommand<CrmCampaignMembersAddedDto>, ITransactionalRequest
{
    /// <summary>Gets the campaign.</summary>
    public Guid CampaignId { get; init; }

    /// <summary>Gets the contact.</summary>
    public Guid? ContactId { get; init; }

    /// <summary>Gets the lead.</summary>
    public Guid? LeadId { get; init; }

    /// <summary>Gets the segment.</summary>
    public Guid? SegmentId { get; init; }
}
