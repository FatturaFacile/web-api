// <copyright file="ReturnGradingInspectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Returns.Grading;

/// <summary>
/// The inspection and grading of a returned unit (Laravel "ReturnGradingInspectionResource").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="InspectionNumber">The inspection number.</param>
/// <param name="CustomerReturnId">The customer return the unit came back with.</param>
/// <param name="CustomerReturnLineId">The line of the customer return.</param>
/// <param name="RmaId">The return authorisation the unit came back with.</param>
/// <param name="RmaLineId">The line of the return authorisation.</param>
/// <param name="ProductId">The product inspected.</param>
/// <param name="ProductName">The name of the product.</param>
/// <param name="ProductSku">The SKU of the product.</param>
/// <param name="SerialNumber">The serial number.</param>
/// <param name="LotNumber">The lot number.</param>
/// <param name="QuantityInspected">The quantity inspected.</param>
/// <param name="Grade">The grade.</param>
/// <param name="Disposition">The disposition.</param>
/// <param name="Checklist">The checklist of the bench.</param>
/// <param name="PhotoUrls">The addresses of the photos.</param>
/// <param name="OriginalUnitCost">The unit cost before the devaluation.</param>
/// <param name="DevaluationPercent">The devaluation, in percent.</param>
/// <param name="RevaluedUnitCost">The unit cost after the devaluation.</param>
/// <param name="TargetWarehouseId">The warehouse the unit went to.</param>
/// <param name="SupplierId">The supplier the unit goes back to.</param>
/// <param name="SupplierReturnId">The return to the supplier drafted for the unit.</param>
/// <param name="RefurbishedItemId">The refurbished item created for the unit.</param>
/// <param name="RefurbishedSku">The SKU of the refurbished item.</param>
/// <param name="StockMovementId">The stock movement of the unit.</param>
/// <param name="InspectorNotes">The notes of the inspector.</param>
/// <param name="InspectedAt">When the unit was inspected.</param>
/// <param name="CreatedAt">When the record was created.</param>
/// <param name="UpdatedAt">When the record was last changed.</param>
public sealed record ReturnGradingInspectionDto(
    Guid Id,
    string InspectionNumber,
    Guid? CustomerReturnId,
    Guid? CustomerReturnLineId,
    Guid? RmaId,
    Guid? RmaLineId,
    Guid ProductId,
    string? ProductName,
    string? ProductSku,
    string? SerialNumber,
    string? LotNumber,
    decimal QuantityInspected,
    string Grade,
    string Disposition,
    JsonElement Checklist,
    IReadOnlyList<string> PhotoUrls,
    decimal OriginalUnitCost,
    decimal DevaluationPercent,
    decimal RevaluedUnitCost,
    Guid? TargetWarehouseId,
    Guid? SupplierId,
    Guid? SupplierReturnId,
    Guid? RefurbishedItemId,
    string? RefurbishedSku,
    Guid? StockMovementId,
    string? InspectorNotes,
    DateTime InspectedAt,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
