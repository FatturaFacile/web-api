// <copyright file="CastAreaVoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Ballots;

/// <summary>
/// Casts an online vote in an open ballot for the caller or on behalf of a represented participant.
/// </summary>
/// <param name="AreaToken">The X-Area-Token header value.</param>
/// <param name="BallotId">The ballot identifier.</param>
/// <param name="Choice">The selected option.</param>
/// <param name="OnBehalfOf">Optional represented participant identifier.</param>
/// <param name="ParticipantId">Optional participant identifier.</param>
public sealed record CastAreaVoteCommand(
    string? AreaToken,
    Guid BallotId,
    string Choice,
    Guid? OnBehalfOf,
    Guid? ParticipantId) : IRequest<CastAreaVoteResultDto>;
