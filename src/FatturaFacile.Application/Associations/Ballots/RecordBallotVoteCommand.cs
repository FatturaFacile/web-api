// <copyright file="RecordBallotVoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Ballots;

/// <summary>Records an open vote given in person.</summary>
/// <param name="BallotId">The ballot.</param>
/// <param name="ParticipantId">The participant voting.</param>
/// <param name="OnBehalfOf">The represented participant.</param>
/// <param name="Choice">The choice.</param>
public sealed record RecordBallotVoteCommand(Guid BallotId, Guid? ParticipantId, Guid? OnBehalfOf, string Choice) : IRequest<CastAreaVoteResultDto>;
