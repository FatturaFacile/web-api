// <copyright file="ListAgentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Agents;

/// <summary>
/// Lists the agent profiles with their conditions.
/// </summary>
/// <param name="AgentType">Only this type; a blank value is ignored.</param>
/// <param name="IsActive">Only the active ("true", "1", "on", "yes") or the inactive ones (any other text); a blank value is ignored.</param>
public sealed record ListAgentsQuery(string? AgentType, string? IsActive) : IRequest<IReadOnlyList<AgentDto>>;
