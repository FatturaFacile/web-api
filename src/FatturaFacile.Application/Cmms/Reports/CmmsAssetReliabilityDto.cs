// <copyright file="CmmsAssetReliabilityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Cmms;

namespace FatturaFacile.Application.Cmms.Reports;

/// <summary>The reliability of an asset, the failures of the assets below it included.</summary>
public sealed record CmmsAssetReliabilityDto : CmmsReliabilityDto
{
    /// <summary>Initializes a new instance of the <see cref="CmmsAssetReliabilityDto"/> class.</summary>
    /// <param name="metrics">The figures.</param>
    public CmmsAssetReliabilityDto(CmmsReliabilityMetrics metrics)
        : base(metrics)
    {
    }

    /// <summary>Gets the asset.</summary>
    public Guid AssetId { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the hierarchy level.</summary>
    public string AssetLevel { get; init; } = string.Empty;

    /// <summary>Gets the parent.</summary>
    public Guid? ParentId { get; init; }

    /// <summary>Gets the failures of the asset itself.</summary>
    public int DirectFailures { get; init; }
}
