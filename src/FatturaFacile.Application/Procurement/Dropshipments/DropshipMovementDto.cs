// <copyright file="DropshipMovementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// A booking of the virtual warehouse of a dropshipment as the API returns it ("virtual_stock_movements").
/// </summary>
/// <param name="PurchaseOrderLineId">The order line the goods belong to.</param>
/// <param name="Direction">The direction: "in" or "out".</param>
/// <param name="QuantityBase">The quantity in the base unit, with four decimals.</param>
/// <param name="BaseUom">The base unit of measure.</param>
/// <param name="UnitCostBase">The cost of a base unit, with six decimals.</param>
/// <param name="ValuedAmount">The value of the movement, with two decimals.</param>
/// <param name="MovedAt">The moment of the movement.</param>
public sealed record DropshipMovementDto(
    Guid PurchaseOrderLineId,
    string Direction,
    string QuantityBase,
    string? BaseUom,
    string UnitCostBase,
    string ValuedAmount,
    DateTime MovedAt);
