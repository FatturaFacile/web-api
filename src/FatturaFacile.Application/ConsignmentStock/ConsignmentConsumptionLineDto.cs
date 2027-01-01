// <copyright file="ConsignmentConsumptionLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// The consumption of a product.
/// </summary>
/// <param name="ProductId">The product.</param>
/// <param name="ProductName">The product name.</param>
/// <param name="RemainingOpenQty">The open quantity before.</param>
/// <param name="CountedRemainingQty">The shelf count.</param>
/// <param name="ConsumedQty">The consumed quantity.</param>
/// <param name="Allocations">The allocations to the delivery notes.</param>
public sealed record ConsignmentConsumptionLineDto(
    Guid ProductId,
    string ProductName,
    decimal RemainingOpenQty,
    decimal? CountedRemainingQty,
    decimal ConsumedQty,
    IReadOnlyList<ConsignmentAllocationDto> Allocations);
