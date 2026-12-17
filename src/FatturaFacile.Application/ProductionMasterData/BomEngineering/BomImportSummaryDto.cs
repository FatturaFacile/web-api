// <copyright file="BomImportSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>The counts of an import.</summary>
/// <param name="Total">The rows.</param>
/// <param name="Valid">The valid rows.</param>
/// <param name="Invalid">The invalid rows.</param>
public sealed record BomImportSummaryDto(int Total, int Valid, int Invalid);
