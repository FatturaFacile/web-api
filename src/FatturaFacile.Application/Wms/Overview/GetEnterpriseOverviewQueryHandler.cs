// <copyright file="GetEnterpriseOverviewQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Application.Wms.Dashboard;
using FatturaFacile.Application.Wms.Map;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Overview;

/// <summary>
/// Handles <see cref="GetEnterpriseOverviewQuery"/> (Laravel "EnterpriseOverviewService::summary"). The load units and the open tasks read
/// their tables; the WMS shipments are a later slice, so their counts are zero for now.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="services">The carrier services.</param>
/// <param name="carriers">The shipping carriers.</param>
/// <param name="builder">The map builder.</param>
/// <param name="loadUnits">The load unit counts reader.</param>
/// <param name="openTasks">The open tasks reader.</param>
/// <param name="clock">The clock.</param>
public sealed class GetEnterpriseOverviewQueryHandler(
    IRepository<Warehouse> warehouses,
    IRepository<CarrierService> services,
    IRepository<ShippingCarrier> carriers,
    WarehouseMapBuilder builder,
    LoadUnitCountsReader loadUnits,
    OpenTasksReader openTasks,
    IDateTimeProvider clock)
    : IRequestHandler<GetEnterpriseOverviewQuery, EnterpriseOverviewDto>
{
    /// <summary>The days of the trend when none are asked for.</summary>
    public const int DefaultDays = 7;

    /// <inheritdoc/>
    public Task<EnterpriseOverviewDto> Handle(GetEnterpriseOverviewQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EnterpriseOverviewDto> HandleCoreAsync(GetEnterpriseOverviewQuery query, CancellationToken cancellationToken)
    {
        var days = int.TryParse(query.Days, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsedDays) ? parsedDays : DefaultDays;
        var warehouse = await FindWarehouseAsync(query.WarehouseId, cancellationToken).ConfigureAwait(false);
        OverviewSpaceDto? space = null;
        if (warehouse is not null)
        {
            var map = await builder.BuildAsync(warehouse.Id, WarehouseMapMetrics.Occupancy, cancellationToken).ConfigureAwait(false);
            space = new OverviewSpaceDto(map.Summary.Bins, map.Summary.OccupiedBins, map.Summary.BlockedBins, map.Summary.AverageOccupancyPct, map.Buckets);
        }

        var now = clock.UtcNow;
        var today = DateOnly.FromDateTime(now);
        return new EnterpriseOverviewDto(
            warehouse is null ? null : new WmsRefDto(warehouse.Id, warehouse.Code, warehouse.Name),
            space,
            await loadUnits.ReadAsync(warehouse?.Id, cancellationToken).ConfigureAwait(false),
            await openTasks.ReadByTypeAsync(warehouse?.Id, cancellationToken).ConfigureAwait(false),
            ShipmentCountsDto.Empty,
            await loadUnits.CountStagedAsync(warehouse?.Id, cancellationToken).ConfigureAwait(false),
            await CutoffsAsync(now, cancellationToken).ConfigureAwait(false),
            Enumerable.Range(0, days).Select(offset => new OverviewTrendDto(DashboardFormat.Day(today.AddDays(offset + 1 - days)), Shipments: 0)).ToList());
    }

    private async Task<Warehouse?> FindWarehouseAsync(string? warehouseId, CancellationToken cancellationToken)
    {
        if (Guid.TryParse(warehouseId, out var id))
        {
            return await warehouses.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        }

        var active = await warehouses.ListAsync(w => w.IsActive, cancellationToken).ConfigureAwait(false);
        return active.OrderByDescending(w => w.IsPrimary).ThenBy(w => w.Code, StringComparer.Ordinal).FirstOrDefault();
    }

    private async Task<IReadOnlyList<OverviewCutoffDto>> CutoffsAsync(DateTime now, CancellationToken cancellationToken)
    {
        var rows = (await services.ListAsync(s => s.IsActive && s.CutoffTime != null, cancellationToken).ConfigureAwait(false))
            .OrderBy(s => s.CutoffTime)
            .ToList();
        var carrierIds = rows.Select(s => s.ShippingCarrierId).Distinct().ToArray();
        var names = carrierIds.Length == 0
            ? []
            : (await carriers.ListAsync(c => carrierIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, c => c.Name);
        var cutoffs = new List<OverviewCutoffDto>(rows.Count);
        foreach (var service in rows)
        {
            var time = service.CutoffTime!.Value;
            var cutoff = now.Date + time.ToTimeSpan();
            int? seconds = cutoff > now ? (int)(cutoff - now).TotalSeconds : null;
            cutoffs.Add(new OverviewCutoffDto(service.Id, service.Code, service.Name, names.GetValueOrDefault(service.ShippingCarrierId), time.ToString("HH:mm", CultureInfo.InvariantCulture), seconds, OpenShipments: 0));
        }

        return cutoffs;
    }
}
