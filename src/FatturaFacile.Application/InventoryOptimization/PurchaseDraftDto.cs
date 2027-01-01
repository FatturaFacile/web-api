// <copyright file="PurchaseDraftDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The purchase draft dto.</summary>
/// <param name="Id">The id.</param>
/// <param name="SafetyStockCalculationId">The safety stock calculation id.</param>
/// <param name="StockItemId">The stock item id.</param>
/// <param name="Sku">The sku.</param>
/// <param name="Name">The name.</param>
/// <param name="WarehouseId">The warehouse id.</param>
/// <param name="WarehouseName">The warehouse name.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="EstimatedUnitPrice">The estimated unit price.</param>
/// <param name="PurchaseRequisitionId">The purchase requisition id.</param>
/// <param name="PurchaseRequisitionNumber">The purchase requisition number.</param>
/// <param name="CreatedAt">The created at.</param>
public sealed record PurchaseDraftDto(
    Guid Id,
    Guid SafetyStockCalculationId,
    Guid StockItemId,
    string Sku,
    string Name,
    Guid WarehouseId,
    string? WarehouseName,
    decimal Quantity,
    decimal EstimatedUnitPrice,
    Guid PurchaseRequisitionId,
    string PurchaseRequisitionNumber,
    DateTime CreatedAt);
