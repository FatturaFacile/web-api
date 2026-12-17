// <copyright file="CostingOrderLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>A component line of a production order.</summary>
/// <param name="Id">The line.</param>
/// <param name="ItemId">The component.</param>
/// <param name="RequiredQuantity">The required quantity.</param>
/// <param name="QuantityPerUnit">The quantity per produced unit, scrap excluded.</param>
/// <param name="UnitCost">The standard price.</param>
/// <param name="ConsumedQuantity">The consumed quantity.</param>
/// <param name="IssuedCost">The cost of the issues.</param>
/// <param name="ScrappedQuantity">The scrapped quantity.</param>
public sealed record CostingOrderLine(
    Guid Id,
    Guid ItemId,
    decimal RequiredQuantity,
    decimal QuantityPerUnit,
    decimal UnitCost,
    decimal ConsumedQuantity,
    decimal IssuedCost,
    decimal ScrappedQuantity);
