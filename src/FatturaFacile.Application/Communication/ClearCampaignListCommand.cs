// <copyright file="ClearCampaignListCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Removes the recipient list of a draft or scheduled campaign, which goes back to a segment audience.</summary>
/// <param name="Id">The campaign.</param>
public sealed record ClearCampaignListCommand(Guid Id) : IRequest<CampaignDto>;
