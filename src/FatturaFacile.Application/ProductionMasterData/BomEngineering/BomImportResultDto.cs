// <copyright file="BomImportResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Boms;

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>The report and, on a committed import, the draft.</summary>
/// <param name="Report">The report.</param>
/// <param name="Bom">The draft.</param>
public sealed record BomImportResultDto(BomImportReportDto Report, BomDto? Bom);
