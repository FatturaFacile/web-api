// <copyright file="ListAreaBallotsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Ballots;

/// <summary>
/// Lists open ballots the member-area caller can vote on (for themselves or by proxy).
/// </summary>
/// <param name="AreaToken">The X-Area-Token header value.</param>
public sealed record ListAreaBallotsQuery(string? AreaToken) : IRequest<IReadOnlyList<AreaBallotDto>>;
