// <copyright file="BomCostAllocationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Boms;

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>The split of the production cost between the outputs.</summary>
/// <param name="BomId">The revision.</param>
/// <param name="PrimaryItemId">The produced item.</param>
/// <param name="PrimaryPercentage">The share left to the produced item.</param>
/// <param name="CoProducts">The secondary outputs.</param>
/// <param name="TotalPercentage">Always one hundred.</param>
public sealed record BomCostAllocationDto(Guid BomId, Guid PrimaryItemId, decimal PrimaryPercentage, IReadOnlyList<BomCoProductDto> CoProducts, decimal TotalPercentage);
