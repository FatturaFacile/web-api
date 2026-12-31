// <copyright file="UpdateWorkflowNodeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Graph;

/// <summary>Changes a node of a draft definition. Only the fields sent change.</summary>
public sealed record UpdateWorkflowNodeCommand : WorkflowNodeFields, ICommand<WorkflowNodeDto>, ITransactionalRequest
{
    /// <summary>Gets the definition.</summary>
    public Guid DefinitionId { get; init; }

    /// <summary>Gets the node.</summary>
    public Guid NodeId { get; init; }
}
