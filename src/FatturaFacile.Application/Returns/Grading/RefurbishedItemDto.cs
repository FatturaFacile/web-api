// <copyright file="RefurbishedItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Returns.Grading;

/// <summary>
/// A refurbished or B-stock unit (Laravel "RefurbishedItemResource").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="RefurbishedSku">The SKU of the unit.</param>
/// <param name="OriginalProductId">The product the unit was made of.</param>
/// <param name="OriginalProductName">The name of the original product.</param>
/// <param name="OriginalProductSku">The SKU of the original product.</param>
/// <param name="RefurbishedProductId">The B-stock product the unit sells as.</param>
/// <param name="ReturnGradingInspectionId">The inspection that graded the unit.</param>
/// <param name="CustomerReturnId">The customer return the unit came back with.</param>
/// <param name="RmaId">The return authorisation the unit came back with.</param>
/// <param name="Grade">The grade.</param>
/// <param name="SerialNumber">The serial number.</param>
/// <param name="LotNumber">The lot number.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="OriginalCost">The unit cost before the devaluation.</param>
/// <param name="DevaluationPercent">The devaluation, in percent.</param>
/// <param name="RefurbishmentCost">The cost of the reconditioning.</param>
/// <param name="NewUnitCost">The unit cost after the devaluation and the reconditioning.</param>
/// <param name="SuggestedSalePrice">The suggested sale price.</param>
/// <param name="WarehouseId">The warehouse the unit is in.</param>
/// <param name="WorkOrderStatus">The status of the reconditioning work order.</param>
/// <param name="WorkOrderSteps">The steps of the reconditioning work order.</param>
/// <param name="StockMovementId">The stock movement that brought the unit in.</param>
/// <param name="IsAvailable">Whether the unit can be sold or shipped.</param>
/// <param name="Notes">The notes.</param>
/// <param name="CreatedAt">When the record was created.</param>
/// <param name="UpdatedAt">When the record was last changed.</param>
public sealed record RefurbishedItemDto(
    Guid Id,
    string RefurbishedSku,
    Guid OriginalProductId,
    string? OriginalProductName,
    string? OriginalProductSku,
    Guid? RefurbishedProductId,
    Guid? ReturnGradingInspectionId,
    Guid? CustomerReturnId,
    Guid? RmaId,
    string Grade,
    string? SerialNumber,
    string? LotNumber,
    decimal Quantity,
    decimal OriginalCost,
    decimal DevaluationPercent,
    decimal RefurbishmentCost,
    decimal NewUnitCost,
    decimal SuggestedSalePrice,
    Guid? WarehouseId,
    string WorkOrderStatus,
    JsonElement WorkOrderSteps,
    Guid? StockMovementId,
    bool IsAvailable,
    string? Notes,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
