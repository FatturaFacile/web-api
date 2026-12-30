// <copyright file="ListFeeCampaignItemsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>The fee of every member of a campaign.</summary>
/// <param name="CampaignId">The campaign.</param>
public sealed record ListFeeCampaignItemsQuery(Guid CampaignId) : IRequest<FeeCampaignItemsDto>;
