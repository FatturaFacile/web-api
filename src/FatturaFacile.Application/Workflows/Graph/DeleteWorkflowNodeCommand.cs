// <copyright file="DeleteWorkflowNodeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Graph;

/// <summary>Removes a node and the transitions that touch it from a draft definition.</summary>
/// <param name="DefinitionId">The definition.</param>
/// <param name="NodeId">The node.</param>
public sealed record DeleteWorkflowNodeCommand(Guid DefinitionId, Guid NodeId) : ICommand<bool>, ITransactionalRequest;
