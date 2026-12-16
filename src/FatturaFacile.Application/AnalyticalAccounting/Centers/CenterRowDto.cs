// <copyright file="CenterRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Centers;

/// <summary>A center as the flat, ancestor and descendant lists return it (Laravel "CenterService::rows").</summary>
public record CenterRowDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the parent, or null for a root.</summary>
    public Guid? ParentId { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the type, COST_CENTER or PROFIT_CENTER.</summary>
    public string CenterType { get; init; } = string.Empty;

    /// <summary>Gets the category.</summary>
    public string Category { get; init; } = string.Empty;

    /// <summary>Gets the depth in the tree, 0 for a root.</summary>
    public int Depth { get; init; }

    /// <summary>Gets the materialized path.</summary>
    public string Path { get; init; } = string.Empty;

    /// <summary>Gets the user who manages the center.</summary>
    public Guid? ManagerUserId { get; init; }

    /// <summary>Gets the name of the manager.</summary>
    public string? ManagerName { get; init; }

    /// <summary>Gets a value indicating whether the center accepts postings.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the first day the center is valid.</summary>
    public DateOnly? ValidFrom { get; init; }

    /// <summary>Gets the last day the center is valid.</summary>
    public DateOnly? ValidTo { get; init; }
}
