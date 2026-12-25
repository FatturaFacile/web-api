// <copyright file="IntercompanyRunWorkflowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The workflow state and history of a consolidation run.
/// </summary>
public sealed record IntercompanyRunWorkflowDto
{
    /// <summary>Gets the consolidation run.</summary>
    public Guid RunId { get; init; }

    /// <summary>Gets the status: draft, calculating, review, locked or posted.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the version the next change must quote.</summary>
    public int Version { get; init; }

    /// <summary>Gets the statuses the run can move to.</summary>
    public IReadOnlyList<string> AllowedTransitions { get; init; } = [];

    /// <summary>Gets the number of active manual adjustments.</summary>
    public int ManualAdjustments { get; init; }

    /// <summary>Gets the transitions, the oldest first.</summary>
    public IReadOnlyList<IntercompanyWorkflowEventDto> History { get; init; } = [];
}
