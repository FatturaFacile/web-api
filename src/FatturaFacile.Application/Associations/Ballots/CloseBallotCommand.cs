// <copyright file="CloseBallotCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Ballots;

/// <summary>Closes a ballot and stores its result.</summary>
/// <param name="BallotId">The ballot.</param>
public sealed record CloseBallotCommand(Guid BallotId) : IRequest<BallotDto>;
