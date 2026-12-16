// <copyright file="CostCenterTreeNodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.CostCenters;

/// <summary>A cost center of the tree with its own figures, the figures rolled up from its subtree and its children.</summary>
public sealed record CostCenterTreeNodeDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the type.</summary>
    public string CenterType { get; init; } = string.Empty;

    /// <summary>Gets the parent cost center.</summary>
    public Guid? ParentId { get; init; }

    /// <summary>Gets the figures of the postings on this cost center only.</summary>
    public CostCenterFiguresDto Own { get; init; } = new();

    /// <summary>Gets the figures of this cost center and of everything below it.</summary>
    public CostCenterFiguresDto Rollup { get; init; } = new();

    /// <summary>Gets the child cost centers, by code.</summary>
    public IReadOnlyList<CostCenterTreeNodeDto> Children { get; init; } = [];
}
