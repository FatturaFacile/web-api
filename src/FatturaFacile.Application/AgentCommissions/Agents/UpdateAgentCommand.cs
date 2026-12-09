// <copyright file="UpdateAgentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AgentCommissions.Agents;

/// <summary>
/// Changes the contract conditions of an agent.
/// </summary>
public sealed record UpdateAgentCommand : AgentFields, ICommand<AgentDto>, ITransactionalRequest
{
    /// <summary>Gets the profile.</summary>
    public Guid Id { get; init; }
}
