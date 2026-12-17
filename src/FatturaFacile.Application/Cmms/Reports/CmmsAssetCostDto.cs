// <copyright file="CmmsAssetCostDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.Reports;

/// <summary>The maintenance costs of an asset.</summary>
/// <param name="AssetId">The asset.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Labor">The labour.</param>
/// <param name="Parts">The spare parts.</param>
/// <param name="Total">The total.</param>
public sealed record CmmsAssetCostDto(Guid AssetId, string? Code, string? Name, decimal Labor, decimal Parts, decimal Total);
