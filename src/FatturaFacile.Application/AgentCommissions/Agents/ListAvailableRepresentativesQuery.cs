// <copyright file="ListAvailableRepresentativesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Agents;

/// <summary>
/// Lists the sales representatives that have no agent profile yet.
/// </summary>
public sealed record ListAvailableRepresentativesQuery : IRequest<IReadOnlyList<AgentRepresentativeDto>>;
