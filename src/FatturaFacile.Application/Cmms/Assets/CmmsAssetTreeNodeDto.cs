// <copyright file="CmmsAssetTreeNodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.Assets;

/// <summary>A node of the asset hierarchy.</summary>
public sealed record CmmsAssetTreeNodeDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the parent asset.</summary>
    public Guid? ParentId { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the hierarchy level.</summary>
    public string AssetLevel { get; init; } = string.Empty;

    /// <summary>Gets the operational status.</summary>
    public string OperationalStatus { get; init; } = string.Empty;

    /// <summary>Gets the criticality.</summary>
    public string Criticality { get; init; } = string.Empty;

    /// <summary>Gets the depth, from 1.</summary>
    public int Depth { get; init; }

    /// <summary>Gets the number of open work orders.</summary>
    public int OpenWorkOrders { get; init; }

    /// <summary>Gets the children.</summary>
    public IReadOnlyList<CmmsAssetTreeNodeDto> Children { get; init; } = [];
}
