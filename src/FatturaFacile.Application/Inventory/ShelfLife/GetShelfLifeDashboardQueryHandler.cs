// <copyright file="GetShelfLifeDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Handles <see cref="GetShelfLifeDashboardQuery"/> (the legacy "ShelfLifeDashboardService::dashboard"): the stock of the lots with a
/// governing date is classed by traffic light on today's date, and the indicators ignore the traffic-light filter.
/// </summary>
/// <param name="reader">The reader of the dated stock.</param>
/// <param name="gridQuery">The grid query executor.</param>
/// <param name="executor">Runs the query of the indicators.</param>
/// <param name="clock">The clock.</param>
public sealed class GetShelfLifeDashboardQueryHandler(ShelfLifeStockReader reader, IGridQuery gridQuery, IQueryExecutor executor, IDateTimeProvider clock)
    : IRequestHandler<GetShelfLifeDashboardQuery, ShelfLifeDashboardResult>
{
    /// <inheritdoc/>
    public Task<ShelfLifeDashboardResult> Handle(GetShelfLifeDashboardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static ShelfLifeDashboardRowDto Present(ShelfLifeStockRow row, DateOnly today)
    {
        var assessment = ShelfLifeCalculator.Assess(row.GoverningDate, row.ProductionDate, row.ShelfLifeDays, today);
        return new ShelfLifeDashboardRowDto(
            row.QuantId,
            row.LotId,
            row.LotNumber,
            row.StockItemId,
            row.Sku,
            row.ItemName,
            row.WarehouseId,
            row.WarehouseName,
            row.BinId,
            row.BinCode,
            row.ZoneType,
            row.QuantityOnHand,
            row.QuantityReserved,
            Value(row),
            row.ProductionDate,
            row.BestBeforeDate,
            row.ExpirationDate,
            row.RemovalAlertDate,
            row.ComplianceStatus,
            ShelfLifeStockReader.SegregatedZones.Contains(row.ZoneType, StringComparer.Ordinal),
            assessment.RemainingDays,
            assessment.TotalDays,
            assessment.ResidualPercent,
            assessment.TrafficLight);
    }

    private static decimal Value(ShelfLifeStockRow row) => Math.Round(row.QuantityOnHand * ShelfLifeStockReader.UnitCost(row), 4, MidpointRounding.AwayFromZero);

    private static ShelfLifeKpisDto Kpis(IReadOnlyList<ShelfLifeStockRow> rows, DateOnly today)
    {
        var buckets = ShelfLifeTrafficLight.All.ToDictionary(light => light, _ => new ShelfLifeBucketDto(Lots: 0, Quantity: 0m, Value: 0m), StringComparer.Ordinal);
        foreach (var group in rows.GroupBy(r => ShelfLifeCalculator.Assess(r.GoverningDate, productionDate: null, fallbackTotalDays: null, today).TrafficLight!, StringComparer.Ordinal))
        {
            buckets[group.Key] = new ShelfLifeBucketDto(group.Select(r => r.LotId).Distinct().Count(), group.Sum(r => r.QuantityOnHand), group.Sum(Value));
        }

        var quarantine = rows.Where(r => ShelfLifeStockReader.SegregatedZones.Contains(r.ZoneType, StringComparer.Ordinal)).Sum(Value);
        return new ShelfLifeKpisDto(buckets, buckets[ShelfLifeTrafficLight.Red].Value, quarantine, buckets.Values.Sum(b => b.Value), today.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture));
    }

    private async Task<ShelfLifeDashboardResult> HandleCoreAsync(GetShelfLifeDashboardQuery request, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var matrix = ShelfLifeStockReader.Apply(reader.Rows(), request.Filter, today, withTrafficLight: true)
            .OrderBy(r => r.GoverningDate)
            .ThenBy(r => r.LotNumber)
            .ThenBy(r => r.QuantId);
        var page = await gridQuery.ExecuteAsync(matrix, ShelfLifeDashboardListing.Columns, request.Grid, found => found, cancellationToken).ConfigureAwait(false);
        var counted = await executor.ToListAsync(ShelfLifeStockReader.Apply(reader.Rows(), request.Filter, today, withTrafficLight: false), cancellationToken).ConfigureAwait(false);
        return new ShelfLifeDashboardResult(page.Map(row => Present(row, today)), Kpis(counted, today));
    }
}
