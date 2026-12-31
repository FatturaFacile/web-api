// <copyright file="SendCampaignTestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Sends the message of one recipient of a list campaign to the signed-in user, never to the recipient.</summary>
/// <param name="Id">The campaign.</param>
/// <param name="Position">The position of the recipient, from zero.</param>
public sealed record SendCampaignTestCommand(Guid Id, int Position) : IRequest<DeliveryLogDto>;
