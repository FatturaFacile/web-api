// <copyright file="CenterDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.AnalyticalAccounting.Centers;

/// <summary>A cost or profit center with every field (Laravel "CenterResource").</summary>
public sealed record CenterDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the parent, or null for a root.</summary>
    public Guid? ParentId { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the names by locale.</summary>
    public IReadOnlyDictionary<string, string>? NameTranslations { get; init; }

    /// <summary>Gets the type, COST_CENTER or PROFIT_CENTER.</summary>
    public string CenterType { get; init; } = string.Empty;

    /// <summary>Gets the category.</summary>
    public string Category { get; init; } = string.Empty;

    /// <summary>Gets the materialized path.</summary>
    public string Path { get; init; } = string.Empty;

    /// <summary>Gets the depth in the tree, 0 for a root.</summary>
    public int Depth { get; init; }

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

    /// <summary>Gets the profit center that postings default to.</summary>
    public Guid? DefaultProfitCenterId { get; init; }

    /// <summary>Gets the project that postings default to.</summary>
    public Guid? DefaultProjectId { get; init; }

    /// <summary>Gets the product line that postings default to.</summary>
    public Guid? DefaultProductLineId { get; init; }

    /// <summary>Gets the cost element type that postings default to.</summary>
    public string? DefaultCostElementType { get; init; }

    /// <summary>Gets the free metadata.</summary>
    public JsonElement? Metadata { get; init; }
}
