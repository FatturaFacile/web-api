// <copyright file="CostSheetOrder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>The order of a cost sheet.</summary>
/// <param name="Id">The order.</param>
/// <param name="OrderNumber">The number.</param>
/// <param name="Status">The status.</param>
/// <param name="ItemId">The item.</param>
/// <param name="ItemCode">The item code.</param>
/// <param name="ItemName">The item name.</param>
/// <param name="TargetQuantity">The target.</param>
/// <param name="CompletedQuantity">The completed quantity.</param>
/// <param name="ScrappedQuantity">The scrapped quantity.</param>
/// <param name="Uom">The unit of measure.</param>
public sealed record CostSheetOrder(
    Guid Id,
    string OrderNumber,
    string Status,
    Guid ItemId,
    string ItemCode,
    string ItemName,
    decimal TargetQuantity,
    decimal CompletedQuantity,
    decimal ScrappedQuantity,
    string Uom);
