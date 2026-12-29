// <copyright file="SaveCampaignListCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Gives a draft or scheduled e-mail campaign its own recipient list in place of a segment.</summary>
/// <param name="Id">The campaign.</param>
/// <param name="Input">The list.</param>
public sealed record SaveCampaignListCommand(Guid Id, CampaignListInput Input) : IRequest<CampaignListDto>;
