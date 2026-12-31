// <copyright file="GetGovFindingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>One finding with its actions.</summary>
/// <param name="Id">The identifier.</param>
public sealed record GetGovFindingQuery(Guid Id)
    : IRequest<GovFindingDto>;
