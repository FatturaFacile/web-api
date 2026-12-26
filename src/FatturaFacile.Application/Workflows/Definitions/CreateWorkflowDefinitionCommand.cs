// <copyright file="CreateWorkflowDefinitionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Definitions;

/// <summary>Creates a draft definition, optionally with its graph and published at once.</summary>
public sealed record CreateWorkflowDefinitionCommand : ICommand<WorkflowDefinitionDto>, ITransactionalRequest
{
    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the kind of document.</summary>
    public Optional<string?> TargetEntityType { get; init; }

    /// <summary>Gets the configuration, as JSON.</summary>
    public Optional<string?> ConfigurationJson { get; init; }

    /// <summary>Gets the nodes.</summary>
    public IReadOnlyList<WorkflowNodeFields> Nodes { get; init; } = [];

    /// <summary>Gets the transitions.</summary>
    public IReadOnlyList<WorkflowInlineTransition> Transitions { get; init; } = [];

    /// <summary>Gets a value indicating whether the definition is published at once.</summary>
    public bool Publish { get; init; }

    /// <summary>Gets the fields sent that a new definition does not accept.</summary>
    public IReadOnlyList<string> ProhibitedFields { get; init; } = [];
}
