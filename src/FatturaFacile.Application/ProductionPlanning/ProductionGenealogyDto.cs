// <copyright file="ProductionGenealogyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>The genealogy of a production order.</summary>
/// <param name="ProductionOrderId">The order.</param>
/// <param name="OrderNumber">The order number.</param>
/// <param name="OutputLots">The received lots.</param>
/// <param name="Operations">The confirmations.</param>
public sealed record ProductionGenealogyDto(
    Guid ProductionOrderId,
    string OrderNumber,
    IReadOnlyList<GenealogyLotDto> OutputLots,
    IReadOnlyList<GenealogyOperationDto> Operations);
