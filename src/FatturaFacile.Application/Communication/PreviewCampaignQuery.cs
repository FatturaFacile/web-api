// <copyright file="PreviewCampaignQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Counts whom a campaign would reach, sending nothing.</summary>
/// <param name="Id">The campaign.</param>
public sealed record PreviewCampaignQuery(Guid Id) : IRequest<CampaignPreviewDto>;
