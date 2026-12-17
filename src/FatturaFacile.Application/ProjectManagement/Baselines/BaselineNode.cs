// <copyright file="BaselineNode.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Baselines;

/// <summary>A node as frozen by a baseline.</summary>
public sealed record BaselineNode
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the parent.</summary>
    public Guid? ParentNodeId { get; init; }

    /// <summary>Gets the WBS code.</summary>
    public string WbsCode { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the kind.</summary>
    public string NodeType { get; init; } = string.Empty;

    /// <summary>Gets the start.</summary>
    public DateOnly? StartDate { get; init; }

    /// <summary>Gets the end.</summary>
    public DateOnly? EndDate { get; init; }

    /// <summary>Gets the planned hours.</summary>
    public decimal PlannedHours { get; init; }

    /// <summary>Gets the planned cost.</summary>
    public decimal PlannedCost { get; init; }

    /// <summary>Gets the planned revenue.</summary>
    public decimal PlannedRevenue { get; init; }

    /// <summary>Gets the progress.</summary>
    public decimal PercentComplete { get; init; }
}
