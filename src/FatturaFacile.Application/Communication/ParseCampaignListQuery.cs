// <copyright file="ParseCampaignListQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Reads a recipient list without storing it.</summary>
/// <param name="Input">The list.</param>
public sealed record ParseCampaignListQuery(CampaignListInput Input) : IRequest<CampaignListDto>;
