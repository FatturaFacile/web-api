// <copyright file="GetCampaignReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Campaigns;

/// <summary>Reads the separate account of a campaign.</summary>
/// <param name="CampaignId">The campaign.</param>
public sealed record GetCampaignReportQuery(Guid CampaignId) : IRequest<CampaignReportDto>;
