// <copyright file="GetFeeCampaignQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>Progress, totals and collection rate of a campaign.</summary>
/// <param name="Id">The campaign.</param>
public sealed record GetFeeCampaignQuery(Guid Id) : IRequest<FeeCampaignSummaryDto>;
