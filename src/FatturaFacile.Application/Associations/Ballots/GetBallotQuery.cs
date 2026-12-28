// <copyright file="GetBallotQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Ballots;

/// <summary>Reads a ballot; a secret ballot never tells who chose what.</summary>
/// <param name="BallotId">The ballot.</param>
public sealed record GetBallotQuery(Guid BallotId) : IRequest<BallotDto>;
