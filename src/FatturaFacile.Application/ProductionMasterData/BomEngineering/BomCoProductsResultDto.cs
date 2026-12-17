// <copyright file="BomCoProductsResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Boms;

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>A revision with the allocation of its outputs.</summary>
/// <param name="Bom">The revision.</param>
/// <param name="Allocation">The allocation.</param>
public sealed record BomCoProductsResultDto(BomDto Bom, BomCostAllocationDto Allocation);
