// <copyright file="SbcVanSellingRouteDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.BoundedContext.VanRoutes;

/// <summary>
/// A van selling route, as the sales bounded context API returns it.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant that owns the record.</param>
/// <param name="RouteCode">The route code.</param>
/// <param name="DriverAgentName">The driver agent name.</param>
/// <param name="VehiclePlate">The vehicle plate.</param>
/// <param name="TravelingWarehouseCode">The traveling warehouse code.</param>
/// <param name="DocumentSeriesSezionale">The document series sezionale.</param>
/// <param name="LoadedStockQty">The loaded stock quantity.</param>
/// <param name="SoldStockQty">The sold stock quantity.</param>
/// <param name="ReturnedUnsoldQty">The returned unsold quantity.</param>
/// <param name="StockVarianceQty">The stock variance quantity.</param>
/// <param name="ExpectedCashAmount">The expected cash amount.</param>
/// <param name="CollectedCashAmount">The collected cash amount.</param>
/// <param name="ElectronicPaymentAmount">The electronic payment amount.</param>
/// <param name="CashDiscrepancyAmount">The cash discrepancy amount.</param>
/// <param name="Currency">The currency.</param>
/// <param name="BluetoothEscposPayload">The bluetooth ESC/POS payload.</param>
/// <param name="OfflineSyncBatchId">The offline sync batch identifier.</param>
/// <param name="ReconciliationStatus">The reconciliation status.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The time of the last change.</param>
public sealed record SbcVanSellingRouteDto(
    Guid Id,
    Guid? TenantId,
    string RouteCode,
    string DriverAgentName,
    string VehiclePlate,
    string TravelingWarehouseCode,
    string DocumentSeriesSezionale,
    [property: FixedScaleDecimal(3)] decimal LoadedStockQty,
    [property: FixedScaleDecimal(3)] decimal SoldStockQty,
    [property: FixedScaleDecimal(3)] decimal ReturnedUnsoldQty,
    [property: FixedScaleDecimal(3)] decimal StockVarianceQty,
    [property: FixedScaleDecimal(2)] decimal ExpectedCashAmount,
    [property: FixedScaleDecimal(2)] decimal CollectedCashAmount,
    [property: FixedScaleDecimal(2)] decimal ElectronicPaymentAmount,
    [property: FixedScaleDecimal(2)] decimal CashDiscrepancyAmount,
    string Currency,
    string? BluetoothEscposPayload,
    string? OfflineSyncBatchId,
    string ReconciliationStatus,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
