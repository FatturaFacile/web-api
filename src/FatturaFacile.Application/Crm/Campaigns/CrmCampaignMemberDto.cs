// <copyright file="CrmCampaignMemberDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Campaigns;

/// <summary>A campaign member.</summary>
/// <param name="Id">The id.</param>
/// <param name="CampaignId">The campaign.</param>
/// <param name="ContactId">The contact.</param>
/// <param name="LeadId">The lead.</param>
/// <param name="Name">The display name.</param>
/// <param name="Email">The address.</param>
/// <param name="Status">The delivery status.</param>
/// <param name="SuppressionReason">Why the member was not written to.</param>
/// <param name="SentAt">When the message was sent.</param>
/// <param name="FirstAssociatedAt">When the member was added.</param>
public sealed record CrmCampaignMemberDto(
    Guid Id,
    Guid CampaignId,
    Guid? ContactId,
    Guid? LeadId,
    string? Name,
    string? Email,
    string Status,
    string? SuppressionReason,
    DateTime? SentAt,
    DateTime FirstAssociatedAt);
