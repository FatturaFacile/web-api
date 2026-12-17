// <copyright file="PlantAssetFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.Assets;

/// <summary>The filters of the plant assets.</summary>
public sealed record PlantAssetFilters
{
    /// <summary>Gets the criticality.</summary>
    public string? Criticality { get; init; }

    /// <summary>Gets the operational status.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the node type.</summary>
    public string? NodeType { get; init; }

    /// <summary>Gets the parent.</summary>
    public Guid? ParentAssetId { get; init; }

    /// <summary>Gets the text searched.</summary>
    public string? Search { get; init; }

    /// <summary>Gets a value indicating whether disposed assets are listed.</summary>
    public bool IncludeClosed { get; init; }
}
