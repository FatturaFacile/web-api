// <copyright file="BStockRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;

namespace FatturaFacile.Application.Returns.Grading;

/// <summary>
/// What the conversion of a graded unit into a B-stock item needs.
/// </summary>
/// <param name="Original">The product of the unit.</param>
/// <param name="Grade">The grade.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="OriginalCost">The unit cost before the devaluation.</param>
/// <param name="DevaluationPercent">The devaluation, in percent.</param>
/// <param name="RevaluedCost">The unit cost after the devaluation.</param>
/// <param name="WarehouseId">The warehouse the unit goes to.</param>
/// <param name="InspectionId">The inspection that graded the unit.</param>
/// <param name="CustomerReturnId">The customer return the unit came back with.</param>
/// <param name="RmaId">The return authorisation the unit came back with.</param>
/// <param name="SerialNumber">The serial number.</param>
/// <param name="LotNumber">The lot number.</param>
/// <param name="RefurbishmentCost">The cost of the reconditioning, when stated.</param>
/// <param name="SuggestedSalePrice">The sale price suggested, when stated.</param>
/// <param name="WorkOrderStatus">The status of the work order, when stated.</param>
/// <param name="WorkOrderStepsJson">The steps of the work order, when stated.</param>
/// <param name="Notes">The notes of the item.</param>
public sealed record BStockRequest(
    CatalogProduct Original,
    string Grade,
    decimal Quantity,
    decimal OriginalCost,
    decimal DevaluationPercent,
    decimal RevaluedCost,
    Guid WarehouseId,
    Guid InspectionId,
    Guid? CustomerReturnId,
    Guid? RmaId,
    string? SerialNumber,
    string? LotNumber,
    decimal? RefurbishmentCost,
    decimal? SuggestedSalePrice,
    string? WorkOrderStatus,
    string? WorkOrderStepsJson,
    string? Notes);
