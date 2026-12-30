// <copyright file="GetCampaignQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Shows a campaign.</summary>
/// <param name="Id">The campaign.</param>
public sealed record GetCampaignQuery(Guid Id) : IRequest<CampaignDto>;
