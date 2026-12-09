// <copyright file="CreateAgentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AgentCommissions.Agents;

/// <summary>
/// Creates the agent profile of a sales representative.
/// </summary>
public sealed record CreateAgentCommand : AgentFields, ICommand<AgentDto>, ITransactionalRequest;
