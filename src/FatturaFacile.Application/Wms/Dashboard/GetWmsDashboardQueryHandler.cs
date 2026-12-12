// <copyright file="GetWmsDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// Handles <see cref="GetWmsDashboardQuery"/> (Laravel "WmsDashboardService::summary"). The dock bays and the dock utilization read the dock
/// appointments, the open tasks, the open waves, the pending slotting recommendations and the open cross-dock orders read their tables; the
/// sections that depend on the task throughput, which later slices add, report zero.
/// </summary>
/// <param name="stockAlerts">The stock alerts reader.</param>
/// <param name="inbound">The inbound queue reader.</param>
/// <param name="outbound">The outbound queue reader.</param>
/// <param name="dockBays">The dock doors reader.</param>
/// <param name="openTasks">The open tasks reader.</param>
/// <param name="waves">The WMS waves.</param>
/// <param name="recommendations">The slotting recommendations.</param>
/// <param name="clock">The clock.</param>
/// <param name="crossDocks">The cross-dock orders.</param>
public sealed class GetWmsDashboardQueryHandler(
    StockAlertsReader stockAlerts,
    InboundQueueReader inbound,
    OutboundQueueReader outbound,
    DockBaysReader dockBays,
    OpenTasksReader openTasks,
    IRepository<WmsWave> waves,
    IRepository<SlottingRecommendation> recommendations,
    IDateTimeProvider clock,
    IRepository<CrossDockOrder> crossDocks)
    : IRequestHandler<GetWmsDashboardQuery, WmsDashboardDto>
{
    /// <summary>The days measured when none are asked for.</summary>
    public const int DefaultDays = 14;

    /// <summary>The operating hours of a day when none are given.</summary>
    public const int DefaultOperatingHours = 16;

    /// <summary>How many days ahead a lot counts as expiring.</summary>
    public const int ExpiryHorizonDays = 30;

    /// <summary>The most rows of each list.</summary>
    public const int ListLimit = 10;

    /// <inheritdoc/>
    public Task<WmsDashboardDto> Handle(GetWmsDashboardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static int Read(string? value, int fallback) =>
        int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) ? number : fallback;

    private Task<int> CountRecommendationsAsync(Guid? warehouseId, CancellationToken cancellationToken) =>
        warehouseId is { } id
            ? recommendations.CountAsync(r => r.Status == WmsSlottingStatuses.Pending && r.WarehouseId == id, cancellationToken)
            : recommendations.CountAsync(r => r.Status == WmsSlottingStatuses.Pending, cancellationToken);

    private Task<int> CountWavesAsync(Guid? warehouseId, CancellationToken cancellationToken)
    {
        var open = WmsWaveStatuses.Open.ToArray();
        return warehouseId is { } id
            ? waves.CountAsync(w => open.Contains(w.Status) && w.WarehouseId == id, cancellationToken)
            : waves.CountAsync(w => open.Contains(w.Status), cancellationToken);
    }

    private Task<int> CountCrossDocksAsync(Guid? warehouseId, CancellationToken cancellationToken) =>
        warehouseId is { } id
            ? crossDocks.CountAsync(o => (o.Status == WmsCrossDockStatuses.Planned || o.Status == WmsCrossDockStatuses.Received) && o.WarehouseId == id, cancellationToken)
            : crossDocks.CountAsync(o => o.Status == WmsCrossDockStatuses.Planned || o.Status == WmsCrossDockStatuses.Received, cancellationToken);

    private async Task<WmsDashboardDto> HandleCoreAsync(GetWmsDashboardQuery query, CancellationToken cancellationToken)
    {
        var days = Read(query.Days, DefaultDays);
        Guid? warehouseId = Guid.TryParse(query.WarehouseId, out var parsed) ? parsed : null;
        var operatingHours = Read(query.OperatingHours, DefaultOperatingHours);
        var now = clock.UtcNow;
        var today = DateOnly.FromDateTime(now);
        var doors = await dockBays.ReadAsync(warehouseId, cancellationToken).ConfigureAwait(false);
        var live = await dockBays.ReadLiveAsync(doors, cancellationToken).ConfigureAwait(false);
        var dockPeriod = new DockPeriod(DateTime.SpecifyKind(today.AddDays(1 - days).ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc), now, days);
        var booked = await dockBays.ReadBookedAsync(doors, dockPeriod, cancellationToken).ConfigureAwait(false);
        var period = new DashboardPeriodDto(DashboardFormat.Day(today.AddDays(1 - days)), DashboardFormat.Day(today), days);
        var perDay = Enumerable.Range(0, days)
            .Select(offset => ThroughputDayDto.Quiet(DashboardFormat.Day(today.AddDays(offset + 1 - days))))
            .ToList();
        return new WmsDashboardDto(
            await stockAlerts.ReadAsync(warehouseId, today, ExpiryHorizonDays, ListLimit, cancellationToken).ConfigureAwait(false),
            await inbound.ReadAsync(warehouseId, ListLimit, cancellationToken).ConfigureAwait(false),
            await outbound.ReadAsync(warehouseId, cancellationToken).ConfigureAwait(false),
            DockBaysReader.Present(doors, live, now),
            period,
            new ThroughputDto(Total: 0, TaskCountsDto.Empty, perDay),
            await openTasks.ReadAsync(warehouseId, cancellationToken).ConfigureAwait(false),
            PickShortRatePercent: null,
            DockBaysReader.PresentUtilization(doors, booked, dockPeriod, operatingHours),
            await CountRecommendationsAsync(warehouseId, cancellationToken).ConfigureAwait(false),
            await CountWavesAsync(warehouseId, cancellationToken).ConfigureAwait(false),
            OpenCrossDocks: await CountCrossDocksAsync(warehouseId, cancellationToken).ConfigureAwait(false));
    }
}
