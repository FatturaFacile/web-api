// <copyright file="CreateWorkflowNodeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Graph;

/// <summary>Adds a node to a draft definition.</summary>
public sealed record CreateWorkflowNodeCommand : WorkflowNodeFields, ICommand<WorkflowNodeDto>, ITransactionalRequest
{
    /// <summary>Gets the definition.</summary>
    public Guid DefinitionId { get; init; }
}
