// <copyright file="WorkflowDefinitionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Workflows;

/// <summary>A workflow definition.</summary>
public sealed record WorkflowDefinitionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the kind of document.</summary>
    public string TargetEntityType { get; init; } = string.Empty;

    /// <summary>Gets the version.</summary>
    public int Version { get; init; }

    /// <summary>Gets the version of the record, to send back as "If-Match".</summary>
    public int LockVersion { get; init; }

    /// <summary>Gets the state.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the engine starts this version.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the configuration.</summary>
    public JsonElement Configuration { get; init; }

    /// <summary>Gets when the definition was published.</summary>
    public DateTime? PublishedAt { get; init; }

    /// <summary>Gets when the definition was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets when the definition changed last.</summary>
    public DateTime? UpdatedAt { get; init; }

    /// <summary>Gets the nodes; left out of the list.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<WorkflowNodeDto>? Nodes { get; init; }

    /// <summary>Gets the transitions; left out of the list.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<WorkflowTransitionDto>? Transitions { get; init; }
}
