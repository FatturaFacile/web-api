// <copyright file="UpdateWorkflowDefinitionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Definitions;

/// <summary>Changes the metadata of a definition, or activates and deactivates it. Only the fields sent change.</summary>
public sealed record UpdateWorkflowDefinitionCommand : ICommand<WorkflowDefinitionDto>, ITransactionalRequest
{
    /// <summary>Gets the definition.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the lock version the caller read, from "If-Match".</summary>
    public int? ExpectedLockVersion { get; init; }

    /// <summary>Gets the code; only accepted when it is the current one.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the kind of document.</summary>
    public Optional<string?> TargetEntityType { get; init; }

    /// <summary>Gets the configuration, as JSON.</summary>
    public Optional<string?> ConfigurationJson { get; init; }

    /// <summary>Gets a value indicating whether the engine starts this version.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Gets the fields sent that an existing definition does not accept.</summary>
    public IReadOnlyList<string> ProhibitedFields { get; init; } = [];
}
