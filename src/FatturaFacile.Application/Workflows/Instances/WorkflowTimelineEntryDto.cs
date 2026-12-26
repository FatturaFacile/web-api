// <copyright file="WorkflowTimelineEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>One line of the timeline of an instance.</summary>
public sealed record WorkflowTimelineEntryDto
{
    /// <summary>Gets the entry id.</summary>
    public string Id { get; init; } = string.Empty;

    /// <summary>Gets the node type or event.</summary>
    public string Type { get; init; } = string.Empty;

    /// <summary>Gets the node name.</summary>
    public string? NodeName { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets who acted or has to act.</summary>
    public string? Actor { get; init; }

    /// <summary>Gets the decision time.</summary>
    public DateTime? DecidedAt { get; init; }

    /// <summary>Gets the due time.</summary>
    public DateTime? DueAt { get; init; }

    /// <summary>Gets the comment.</summary>
    public string? Comment { get; init; }

    /// <summary>Gets the channel of the decision.</summary>
    public string? Channel { get; init; }
}
