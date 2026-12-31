// <copyright file="GetCampaignListQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Shows the recipient list of a campaign.</summary>
/// <param name="Id">The campaign.</param>
public sealed record GetCampaignListQuery(Guid Id) : IRequest<CampaignListDto>;
