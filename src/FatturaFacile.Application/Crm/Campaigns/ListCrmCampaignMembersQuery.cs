// <copyright file="ListCrmCampaignMembersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Campaigns;

/// <summary>Lists the members of a campaign.</summary>
/// <param name="CampaignId">The campaign.</param>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The delivery status filter.</param>
public sealed record ListCrmCampaignMembersQuery(Guid CampaignId, GridRequest Grid, string? Status) : IQuery<GridResult<CrmCampaignMemberDto>>;
