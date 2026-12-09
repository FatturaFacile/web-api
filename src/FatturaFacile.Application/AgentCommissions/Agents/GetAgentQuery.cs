// <copyright file="GetAgentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Agents;

/// <summary>
/// Gets an agent profile.
/// </summary>
/// <param name="Id">The profile.</param>
public sealed record GetAgentQuery(Guid Id) : IRequest<AgentDto>;
