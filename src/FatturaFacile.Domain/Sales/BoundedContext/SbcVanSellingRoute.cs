// <copyright file="SbcVanSellingRoute.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales.BoundedContext;

/// <summary>
/// A van selling route of the sales bounded context (table "sbc_van_selling_routes").
/// </summary>
public sealed class SbcVanSellingRoute : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the route code.
    /// </summary>
    public string RouteCode { get; init; } = string.Empty;

    /// <summary>
    /// Gets the driver agent name.
    /// </summary>
    public string DriverAgentName { get; init; } = string.Empty;

    /// <summary>
    /// Gets the vehicle plate.
    /// </summary>
    public string VehiclePlate { get; init; } = string.Empty;

    /// <summary>
    /// Gets the traveling warehouse code.
    /// </summary>
    public string TravelingWarehouseCode { get; init; } = string.Empty;

    /// <summary>
    /// Gets the document series sezionale.
    /// </summary>
    public string DocumentSeriesSezionale { get; init; } = string.Empty;

    /// <summary>
    /// Gets the loaded stock quantity.
    /// </summary>
    public decimal LoadedStockQty { get; init; }

    /// <summary>
    /// Gets the sold stock quantity.
    /// </summary>
    public decimal SoldStockQty { get; init; }

    /// <summary>
    /// Gets the returned unsold quantity.
    /// </summary>
    public decimal ReturnedUnsoldQty { get; init; }

    /// <summary>
    /// Gets the stock variance quantity.
    /// </summary>
    public decimal StockVarianceQty { get; init; }

    /// <summary>
    /// Gets the expected cash amount.
    /// </summary>
    public decimal ExpectedCashAmount { get; init; }

    /// <summary>
    /// Gets the collected cash amount.
    /// </summary>
    public decimal CollectedCashAmount { get; init; }

    /// <summary>
    /// Gets the electronic payment amount.
    /// </summary>
    public decimal ElectronicPaymentAmount { get; init; }

    /// <summary>
    /// Gets the cash discrepancy amount.
    /// </summary>
    public decimal CashDiscrepancyAmount { get; init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>
    /// Gets the bluetooth ESC/POS payload.
    /// </summary>
    public string? BluetoothEscposPayload { get; init; }

    /// <summary>
    /// Gets the offline sync batch identifier.
    /// </summary>
    public string? OfflineSyncBatchId { get; init; }

    /// <summary>
    /// Gets the reconciliation status.
    /// </summary>
    public string ReconciliationStatus { get; init; } = string.Empty;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
