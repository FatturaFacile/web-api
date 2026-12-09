// <copyright file="DeleteAgentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AgentCommissions.Agents;

/// <summary>
/// Deletes an agent profile.
/// </summary>
/// <param name="Id">The profile.</param>
public sealed record DeleteAgentCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
