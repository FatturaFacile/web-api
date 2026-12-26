// <copyright file="WorkflowDefinitionStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Workflows;

/// <summary>The states of a workflow definition.</summary>
public static class WorkflowDefinitionStatuses
{
    /// <summary>The graph can be changed.</summary>
    public const string Draft = "draft";

    /// <summary>The graph is frozen and the engine can run it.</summary>
    public const string Published = "published";

    /// <summary>The definition was deleted.</summary>
    public const string Archived = "archived";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Published, Archived];
}
