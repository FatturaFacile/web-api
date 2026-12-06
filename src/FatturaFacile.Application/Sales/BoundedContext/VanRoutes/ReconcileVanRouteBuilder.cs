// <copyright file="ReconcileVanRouteBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.VanRoutes;

/// <summary>
/// Builds a reconciled van selling route (Laravel "ReconcileVanSellingRouteHandler"): compares the loaded stock with the sold and
/// returned stock and the expected cash with the collected cash, and prepares the ESC/POS receipt of the route.
/// </summary>
/// <param name="clock">The clock.</param>
public sealed class ReconcileVanRouteBuilder(IDateTimeProvider clock) : ISbcRecordBuilder<ReconcileVanRouteCommand, SbcVanSellingRoute>
{
    /// <summary>
    /// The status of a route whose stock and cash balance.
    /// </summary>
    public const string Balanced = "reconciled_balanced";

    /// <summary>
    /// The status of a route with a stock or cash discrepancy.
    /// </summary>
    public const string Discrepancy = "reconciled_discrepancy";

    private const decimal StockTolerance = 0.001m;
    private const decimal CashTolerance = 0.01m;
    private const string DefaultSeries = "VAN-TI-01";

    /// <inheritdoc/>
    public Task<SbcVanSellingRoute> BuildAsync(ReconcileVanRouteCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        var currency = (command.Currency.Value ?? "CHF").ToUpperInvariant();
        var loaded = SbcMoney.Round(command.LoadedStockQty.Value ?? 100m, 3);
        var sold = SbcMoney.Round(command.SoldStockQty.Value ?? 78m, 3);
        var returned = SbcMoney.Round(command.ReturnedUnsoldQty.Value ?? 22m, 3);
        var variance = SbcMoney.Round(loaded - (sold + returned), 3);
        var expected = SbcMoney.ToCents(SbcMoney.Normalize(command.ExpectedCashAmount.Value ?? 2450m));
        var collected = SbcMoney.ToCents(SbcMoney.Normalize(command.CollectedCashAmount.Value ?? 2450m));
        var electronic = SbcMoney.ToCents(SbcMoney.Normalize(command.ElectronicPaymentAmount.Value ?? 1890m));
        var discrepancy = SbcMoney.ToCents(collected - expected);
        var status = Math.Abs(variance) < StockTolerance && Math.Abs(discrepancy) < CashTolerance ? Balanced : Discrepancy;
        var routeCode = command.RouteCode.Value ?? SbcCodes.Next("VAN-", 6);
        var series = command.DocumentSeriesSezionale.Value ?? DefaultSeries;
        var receipt = string.Join(
            '\n',
            "*** FATTURAFACILE VAN SELLING RECEIPT ***",
            $"ROUTE: {routeCode} | SERIES: {series}",
            $"AGENT: {command.DriverAgentName.Value}",
            string.Create(CultureInfo.InvariantCulture, $"SOLD QTY: {sold:0.###} | RETURNED: {returned:0.###}"),
            string.Create(CultureInfo.InvariantCulture, $"CASH: {collected:0.00} {currency} | CARD/TWINT: {electronic:0.00} {currency}"),
            $"STATUS: {status}");
        var route = new SbcVanSellingRoute
        {
            RouteCode = routeCode,
            DriverAgentName = command.DriverAgentName.Value!,
            VehiclePlate = command.VehiclePlate.Value!,
            TravelingWarehouseCode = command.TravelingWarehouseCode.Value ?? "WH-VAN-01",
            DocumentSeriesSezionale = series,
            LoadedStockQty = loaded,
            SoldStockQty = sold,
            ReturnedUnsoldQty = returned,
            StockVarianceQty = variance,
            ExpectedCashAmount = expected,
            CollectedCashAmount = collected,
            ElectronicPaymentAmount = electronic,
            CashDiscrepancyAmount = discrepancy,
            Currency = currency,
            BluetoothEscposPayload = receipt,
            OfflineSyncBatchId = command.OfflineSyncBatchId.Value ?? ("SYNC-" + clock.UtcNow.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture)),
            ReconciliationStatus = status,
        };
        return Task.FromResult(route);
    }
}
