// <copyright file="ReconcileVanRouteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.BoundedContext.VanRoutes;

/// <summary>
/// Validates <see cref="ReconcileVanRouteCommand"/> with the rules of the Laravel form request.
/// </summary>
public sealed class ReconcileVanRouteCommandValidator : AbstractValidator<ReconcileVanRouteCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ReconcileVanRouteCommandValidator"/> class.
    /// </summary>
    public ReconcileVanRouteCommandValidator()
    {
        this.OptionalText(c => c.RouteCode.Value, "route_code", 40);
        this.RequiredText(c => c.DriverAgentName.Value, "driver_agent_name", 120);
        this.RequiredText(c => c.VehiclePlate.Value, "vehicle_plate", 32);
        this.OptionalText(c => c.TravelingWarehouseCode.Value, "traveling_warehouse_code", 40);
        this.OptionalText(c => c.DocumentSeriesSezionale.Value, "document_series_sezionale", 24);
        this.RequiredNumber(c => c.LoadedStockQty.Value, "loaded_stock_qty", min: 0m, max: null);
        this.RequiredNumber(c => c.SoldStockQty.Value, "sold_stock_qty", min: 0m, max: null);
        this.RequiredNumber(c => c.ReturnedUnsoldQty.Value, "returned_unsold_qty", min: 0m, max: null);
        this.RequiredNumber(c => c.ExpectedCashAmount.Value, "expected_cash_amount", min: 0m, max: null);
        this.RequiredNumber(c => c.CollectedCashAmount.Value, "collected_cash_amount", min: 0m, max: null);
        this.OptionalNumber(c => c.ElectronicPaymentAmount.Value, "electronic_payment_amount", min: 0m, max: null);
        this.OptionalExactText(c => c.Currency.Value, "currency", 3);
        this.OptionalText(c => c.OfflineSyncBatchId.Value, "offline_sync_batch_id", 64);
    }
}
