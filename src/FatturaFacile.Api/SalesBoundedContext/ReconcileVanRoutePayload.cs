// <copyright file="ReconcileVanRoutePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.BoundedContext.VanRoutes;
using FluentValidation;

namespace FatturaFacile.Api.SalesBoundedContext;

/// <summary>
/// The body of the "POST /api/v1/sales-bounded-context/van-routes" request, read field by field so that every type error is reported at once.
/// </summary>
public sealed class ReconcileVanRoutePayload
{
    private readonly JsonFieldReader _reader;
    private readonly ReconcileVanRouteCommand _command;

    private ReconcileVanRoutePayload(JsonFieldReader reader, ReconcileVanRouteCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static ReconcileVanRoutePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new ReconcileVanRouteCommand
        {
            RouteCode = reader.ReadString(body, "route_code"),
            DriverAgentName = reader.ReadString(body, "driver_agent_name"),
            VehiclePlate = reader.ReadString(body, "vehicle_plate"),
            TravelingWarehouseCode = reader.ReadString(body, "traveling_warehouse_code"),
            DocumentSeriesSezionale = reader.ReadString(body, "document_series_sezionale"),
            LoadedStockQty = reader.ReadDecimal(body, "loaded_stock_qty"),
            SoldStockQty = reader.ReadDecimal(body, "sold_stock_qty"),
            ReturnedUnsoldQty = reader.ReadDecimal(body, "returned_unsold_qty"),
            ExpectedCashAmount = reader.ReadDecimal(body, "expected_cash_amount"),
            CollectedCashAmount = reader.ReadDecimal(body, "collected_cash_amount"),
            ElectronicPaymentAmount = reader.ReadDecimal(body, "electronic_payment_amount"),
            Currency = reader.ReadString(body, "currency"),
            OfflineSyncBatchId = reader.ReadString(body, "offline_sync_batch_id"),
        };
        return new ReconcileVanRoutePayload(reader, command);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<ReconcileVanRouteCommand> EnsureTypesAsync(IValidator<ReconcileVanRouteCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
