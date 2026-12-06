// <copyright file="ReconcileVanRouteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BoundedContext.VanRoutes;

/// <summary>
/// Reconciles a van selling route ("POST /api/v1/sales-bounded-context/van-routes").
/// </summary>
public sealed record ReconcileVanRouteCommand : ICommand<SbcVanSellingRouteDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the route code.
    /// </summary>
    public Optional<string?> RouteCode { get; init; }

    /// <summary>
    /// Gets the driver agent name (required).
    /// </summary>
    public Optional<string?> DriverAgentName { get; init; }

    /// <summary>
    /// Gets the vehicle plate (required).
    /// </summary>
    public Optional<string?> VehiclePlate { get; init; }

    /// <summary>
    /// Gets the traveling warehouse code.
    /// </summary>
    public Optional<string?> TravelingWarehouseCode { get; init; }

    /// <summary>
    /// Gets the document series sezionale.
    /// </summary>
    public Optional<string?> DocumentSeriesSezionale { get; init; }

    /// <summary>
    /// Gets the loaded stock quantity (required).
    /// </summary>
    public Optional<decimal?> LoadedStockQty { get; init; }

    /// <summary>
    /// Gets the sold stock quantity (required).
    /// </summary>
    public Optional<decimal?> SoldStockQty { get; init; }

    /// <summary>
    /// Gets the returned unsold quantity (required).
    /// </summary>
    public Optional<decimal?> ReturnedUnsoldQty { get; init; }

    /// <summary>
    /// Gets the expected cash amount (required).
    /// </summary>
    public Optional<decimal?> ExpectedCashAmount { get; init; }

    /// <summary>
    /// Gets the collected cash amount (required).
    /// </summary>
    public Optional<decimal?> CollectedCashAmount { get; init; }

    /// <summary>
    /// Gets the electronic payment amount.
    /// </summary>
    public Optional<decimal?> ElectronicPaymentAmount { get; init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>
    /// Gets the offline sync batch identifier.
    /// </summary>
    public Optional<string?> OfflineSyncBatchId { get; init; }
}
