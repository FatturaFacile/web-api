// <copyright file="TransferSuggestionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The transfer suggestion dto.</summary>
/// <param name="Id">The id.</param>
/// <param name="StockItemId">The stock item id.</param>
/// <param name="Sku">The sku.</param>
/// <param name="Name">The name.</param>
/// <param name="SourceWarehouseId">The source warehouse id.</param>
/// <param name="SourceWarehouseName">The source warehouse name.</param>
/// <param name="DestinationWarehouseId">The destination warehouse id.</param>
/// <param name="DestinationWarehouseName">The destination warehouse name.</param>
/// <param name="SuggestedQty">The suggested qty.</param>
/// <param name="SourceAvailableQty">The source available qty.</param>
/// <param name="SourceExcessQty">The source excess qty.</param>
/// <param name="DestinationCurrentQty">The destination current qty.</param>
/// <param name="DestinationRop">The destination rop.</param>
/// <param name="EstimatedTransferCost">The estimated transfer cost.</param>
/// <param name="EstimatedPoSavings">The estimated po savings.</param>
/// <param name="Status">The status.</param>
/// <param name="GeneratedTransferOrderId">The generated transfer order id.</param>
/// <param name="GeneratedTransferNumber">The generated transfer number.</param>
/// <param name="RejectionReason">The rejection reason.</param>
/// <param name="ApprovedAt">The approved at.</param>
/// <param name="CreatedAt">The created at.</param>
public sealed record TransferSuggestionDto(
    Guid Id,
    Guid StockItemId,
    string Sku,
    string Name,
    Guid SourceWarehouseId,
    string? SourceWarehouseName,
    Guid DestinationWarehouseId,
    string? DestinationWarehouseName,
    decimal SuggestedQty,
    decimal SourceAvailableQty,
    decimal SourceExcessQty,
    decimal DestinationCurrentQty,
    decimal DestinationRop,
    decimal EstimatedTransferCost,
    decimal EstimatedPoSavings,
    string Status,
    Guid? GeneratedTransferOrderId,
    string? GeneratedTransferNumber,
    string? RejectionReason,
    DateTime? ApprovedAt,
    DateTime CreatedAt);
