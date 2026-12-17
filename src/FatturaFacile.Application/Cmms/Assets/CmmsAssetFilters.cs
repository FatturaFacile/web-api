// <copyright file="CmmsAssetFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.Assets;

/// <summary>The filters of the asset list.</summary>
public sealed record CmmsAssetFilters
{
    /// <summary>Gets the hierarchy level.</summary>
    public string? AssetLevel { get; init; }

    /// <summary>Gets the operational status.</summary>
    public string? OperationalStatus { get; init; }

    /// <summary>Gets the criticality.</summary>
    public string? Criticality { get; init; }

    /// <summary>Gets the parent asset.</summary>
    public Guid? ParentId { get; init; }

    /// <summary>Gets the searched text.</summary>
    public string? Search { get; init; }
}
