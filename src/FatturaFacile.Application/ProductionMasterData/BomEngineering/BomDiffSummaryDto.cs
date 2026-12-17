// <copyright file="BomDiffSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>The counts of a comparison.</summary>
/// <param name="Added">The added components.</param>
/// <param name="Removed">The removed components.</param>
/// <param name="Modified">The modified components.</param>
/// <param name="Unchanged">The unchanged components.</param>
public sealed record BomDiffSummaryDto(int Added, int Removed, int Modified, int Unchanged);
