// <copyright file="UpdateWorkflowTransitionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Graph;

/// <summary>Changes a transition of a draft definition. Only the fields sent change.</summary>
public sealed record UpdateWorkflowTransitionCommand : WorkflowTransitionFields, ICommand<WorkflowTransitionDto>, ITransactionalRequest
{
    /// <summary>Gets the definition.</summary>
    public Guid DefinitionId { get; init; }

    /// <summary>Gets the transition.</summary>
    public Guid TransitionId { get; init; }
}
