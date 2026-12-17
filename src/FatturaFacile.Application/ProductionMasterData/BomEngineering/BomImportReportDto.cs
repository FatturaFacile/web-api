// <copyright file="BomImportReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>The dry-run report of an import.</summary>
/// <param name="Valid">Whether a draft can be created.</param>
/// <param name="ProductItemId">The produced item, when known.</param>
/// <param name="Rows">The outcome per row.</param>
/// <param name="Summary">The counts.</param>
public sealed record BomImportReportDto(bool Valid, Guid? ProductItemId, IReadOnlyList<BomImportRowDto> Rows, BomImportSummaryDto Summary);
