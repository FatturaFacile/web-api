// <copyright file="OpenBallotCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Ballots;

/// <summary>Opens a ballot during a held meeting.</summary>
/// <param name="BallotId">The ballot.</param>
public sealed record OpenBallotCommand(Guid BallotId) : IRequest<BallotDto>;
