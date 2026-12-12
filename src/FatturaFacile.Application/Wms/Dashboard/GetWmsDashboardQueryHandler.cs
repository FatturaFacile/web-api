// <copyright file="GetWmsDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// Handles <see cref="GetWmsDashboardQuery"/> (Laravel "WmsDashboardService::summary"). The dock bays and the dock utilization read the dock
/// appointments; the sections that depend on the WMS tasks, waves, cross dock orders and slotting recommendations, which later slices
/// add, report zero.
/// </summary>
/// <param name="stockAlerts">The stock alerts reader.</param>
/// <param name="inbound">The inbound queue reader.</param>
/// <param name="outbound">The outbound queue reader.</param>
/// <param name="dockBays">The dock doors reader.</param>
/// <param name="clock">The clock.</param>
public sealed class GetWmsDashboardQueryHandler(StockAlertsReader stockAlerts, InboundQueueReader inbound, OutboundQueueReader outbound, DockBaysReader dockBays, IDateTimeProvider clock)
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
            new OpenTasksDto(TaskStatusCountsDto.Empty, TaskCountsDto.Empty, Total: 0),
            PickShortRatePercent: null,
            DockBaysReader.PresentUtilization(doors, booked, dockPeriod, operatingHours),
            PendingRecommendations: 0,
            OpenWaves: 0,
            OpenCrossDocks: 0);
    }
}
