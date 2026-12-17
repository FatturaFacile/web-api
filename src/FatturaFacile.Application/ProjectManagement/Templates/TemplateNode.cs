// <copyright file="TemplateNode.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Templates;

/// <summary>A node of a template.</summary>
public sealed record TemplateNode
{
    /// <summary>Gets the key the links use.</summary>
    public string? Ref { get; init; }

    /// <summary>Gets the title.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the kind.</summary>
    public string? NodeType { get; init; }

    /// <summary>Gets the required role.</summary>
    public string? RequiredRole { get; init; }

    /// <summary>Gets the days after the project start.</summary>
    public int? StartOffsetDays { get; init; }

    /// <summary>Gets the duration in days.</summary>
    public int? DurationDays { get; init; }

    /// <summary>Gets the planned hours.</summary>
    public decimal? PlannedHours { get; init; }

    /// <summary>Gets the planned cost.</summary>
    public decimal? PlannedCost { get; init; }

    /// <summary>Gets the planned revenue.</summary>
    public decimal? PlannedRevenue { get; init; }

    /// <summary>Gets the child nodes.</summary>
    public IReadOnlyList<TemplateNode>? Children { get; init; }
}
