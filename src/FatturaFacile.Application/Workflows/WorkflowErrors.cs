// <copyright file="WorkflowErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Workflows;

/// <summary>The refusals of the workflow endpoints.</summary>
public static class WorkflowErrors
{
    /// <summary>The definition does not exist in the company.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException DefinitionNotFound() => new("workflow_definition_not_found", "The workflow definition does not exist.", parameters: null);

    /// <summary>The node does not belong to the definition.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException NodeNotFound() => new("workflow_node_not_found", "The workflow node does not exist.", parameters: null);

    /// <summary>The transition does not belong to the definition.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException TransitionNotFound() => new("workflow_transition_not_found", "The workflow transition does not exist.", parameters: null);

    /// <summary>The definition changed since the caller read it.</summary>
    /// <returns>The exception (409).</returns>
    public static ConflictException StaleDefinition() => new("workflow_definition_stale", "The workflow definition was changed by someone else. Reload it and try again.");

    /// <summary>The graph of a definition that is not a draft cannot change.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException GraphLocked() =>
        new("workflow_definition_graph_locked", "definition", "Only a draft definition can change its nodes and transitions. Create a new version.");

    /// <summary>Only a published definition can be activated.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException PublishToActivate() =>
        new("workflow_definition_publish_to_activate", "is_active", "Publish the definition to activate it.");

    /// <summary>The code of a definition is fixed.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException CodeImmutable() =>
        new("workflow_definition_code_immutable", "code", "The code of a definition cannot be changed.");
}
