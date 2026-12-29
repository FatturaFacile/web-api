// <copyright file="GetCampaignMessageQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Shows the message one recipient of a list campaign would receive; nothing is sent.</summary>
/// <param name="Id">The campaign.</param>
/// <param name="Position">The position of the recipient, from zero.</param>
public sealed record GetCampaignMessageQuery(Guid Id, int Position) : IRequest<CampaignMessageDto>;
