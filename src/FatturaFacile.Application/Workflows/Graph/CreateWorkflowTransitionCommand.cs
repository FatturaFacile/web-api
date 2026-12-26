// <copyright file="CreateWorkflowTransitionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Graph;

/// <summary>Adds a transition to a draft definition.</summary>
public sealed record CreateWorkflowTransitionCommand : WorkflowTransitionFields, ICommand<WorkflowTransitionDto>, ITransactionalRequest
{
    /// <summary>Gets the definition.</summary>
    public Guid DefinitionId { get; init; }
}
