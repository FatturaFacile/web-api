// <copyright file="DockBaysReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// Reads the dock doors of the dashboard (Laravel "WmsDashboardService::dockBays" and "dockUtilization"): an inactive door is blocked,
/// one with a checked-in carrier is occupied and any other is free, and the utilization is the booked time of the dock appointments over
/// the operating time of the period.
/// </summary>
/// <param name="doors">The dock doors.</param>
/// <param name="appointments">The dock appointments.</param>
public sealed class DockBaysReader(IRepository<DockDoor> doors, IRepository<DockAppointment> appointments)
{
    private const string FreeStatus = "free";
    private const string OccupiedStatus = "occupied";
    private const string BlockedStatus = "blocked";
    private const decimal Hundred = 100m;

    /// <summary>Presents the state of the doors.</summary>
    /// <param name="rows">The doors.</param>
    /// <param name="live">The scheduled and checked-in appointments of the doors, by start.</param>
    /// <param name="now">The current instant.</param>
    /// <returns>The state and the totals.</returns>
    public static DockBaysDto Present(IReadOnlyList<DockDoor> rows, IReadOnlyList<DockAppointment> live, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentNullException.ThrowIfNull(live);
        var bays = new List<DockBayDto>(rows.Count);
        foreach (var door in rows)
        {
            var mine = live.Where(a => a.DockDoorId == door.Id).OrderBy(a => a.StartsAt).ToList();
            var current = mine.FirstOrDefault(a => string.Equals(a.Status, WmsDockAppointmentStatuses.CheckedIn, StringComparison.Ordinal));
            var next = mine.FirstOrDefault(a => string.Equals(a.Status, WmsDockAppointmentStatuses.Scheduled, StringComparison.Ordinal) && a.EndsAt > now);
            bays.Add(new DockBayDto(
                door.Id,
                door.Code,
                door.Name,
                door.WarehouseId,
                door.Direction,
                StatusOf(door, current),
                current is null ? null : new DockBayCurrentDto(current.CarrierName, current.Reference, current.Direction, current.CheckedInAt ?? current.StartsAt),
                next is null ? null : new DockBayNextDto(next.CarrierName, next.Reference, next.Direction, next.StartsAt)));
        }

        var free = bays.Count(b => string.Equals(b.Status, FreeStatus, StringComparison.Ordinal));
        var occupied = bays.Count(b => string.Equals(b.Status, OccupiedStatus, StringComparison.Ordinal));
        return new DockBaysDto(new DockBayTotalsDto(free, occupied, bays.Count - free - occupied, bays.Count), bays);
    }

    /// <summary>Presents the utilization of the active doors: booked minutes (clipped to the period) over the operating minutes.</summary>
    /// <param name="rows">The doors.</param>
    /// <param name="booked">The scheduled, checked-in and completed appointments that overlap the period.</param>
    /// <param name="period">The period.</param>
    /// <param name="operatingHours">The operating hours of a day.</param>
    /// <returns>The utilization.</returns>
    public static DockUtilizationDto PresentUtilization(IReadOnlyList<DockDoor> rows, IReadOnlyList<DockAppointment> booked, DockPeriod period, int operatingHours)
    {
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentNullException.ThrowIfNull(booked);
        ArgumentNullException.ThrowIfNull(period);
        var active = rows.Where(d => d.IsActive).ToList();
        var available = period.Days * operatingHours * 60;
        var lines = new List<DockUtilizationRowDto>(active.Count);
        long total = 0;
        foreach (var door in active)
        {
            long minutes = 0;
            foreach (var appointment in booked.Where(a => a.DockDoorId == door.Id))
            {
                var start = appointment.StartsAt > period.From ? appointment.StartsAt : period.From;
                var end = appointment.EndsAt < period.To ? appointment.EndsAt : period.To;
                minutes += Math.Max(0, (long)(end - start).TotalMinutes);
            }

            total += minutes;
            lines.Add(new DockUtilizationRowDto(door.Id, door.Code, door.Name, DashboardFormat.TwoDecimals(Math.Truncate(minutes / 60m * Hundred) / Hundred), Percent(minutes, available)));
        }

        return new DockUtilizationDto(Percent(total, (long)available * Math.Max(1, active.Count)), lines);
    }

    /// <summary>Reads the doors.</summary>
    /// <param name="warehouseId">The warehouse to keep, or null for all of them.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The doors of the warehouse, by code.</returns>
    public Task<IReadOnlyList<DockDoor>> ReadAsync(Guid? warehouseId, CancellationToken cancellationToken) =>
        ReadCoreAsync(warehouseId, cancellationToken);

    /// <summary>Reads the appointments that keep the given doors busy: scheduled and checked in.</summary>
    /// <param name="rows">The doors.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The appointments.</returns>
    public Task<IReadOnlyList<DockAppointment>> ReadLiveAsync(IReadOnlyList<DockDoor> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return ReadLiveCoreAsync(rows, cancellationToken);
    }

    /// <summary>Reads the appointments that count as booked time in a period: scheduled, checked in and completed ones that overlap it.</summary>
    /// <param name="rows">The doors.</param>
    /// <param name="period">The period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The appointments.</returns>
    public Task<IReadOnlyList<DockAppointment>> ReadBookedAsync(IReadOnlyList<DockDoor> rows, DockPeriod period, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentNullException.ThrowIfNull(period);
        return ReadBookedCoreAsync(rows, period, cancellationToken);
    }

    private static string StatusOf(DockDoor door, DockAppointment? current)
    {
        var live = current is null ? FreeStatus : OccupiedStatus;
        return door.IsActive ? live : BlockedStatus;
    }

    private static string Percent(long booked, long available)
    {
        if (available <= 0)
        {
            return DashboardFormat.TwoDecimals(0m);
        }

        var percent = Math.Round(booked * Hundred / available, 2, MidpointRounding.AwayFromZero);
        return DashboardFormat.TwoDecimals(Math.Min(percent, Hundred));
    }

    private async Task<IReadOnlyList<DockDoor>> ReadCoreAsync(Guid? warehouseId, CancellationToken cancellationToken) =>
        [.. (await doors.ListAsync(d => warehouseId == null || d.WarehouseId == warehouseId, cancellationToken).ConfigureAwait(false)).OrderBy(d => d.Code, StringComparer.Ordinal)];

    private async Task<IReadOnlyList<DockAppointment>> ReadLiveCoreAsync(IReadOnlyList<DockDoor> rows, CancellationToken cancellationToken)
    {
        var ids = rows.Select(d => d.Id).ToArray();
        if (ids.Length == 0)
        {
            return [];
        }

        var busy = WmsDockAppointmentStatuses.Busy.ToArray();
        var live = await appointments.ListAsync(a => ids.Contains(a.DockDoorId) && busy.Contains(a.Status), cancellationToken).ConfigureAwait(false);
        return live.OrderBy(a => a.StartsAt).ToList();
    }

    private async Task<IReadOnlyList<DockAppointment>> ReadBookedCoreAsync(IReadOnlyList<DockDoor> rows, DockPeriod period, CancellationToken cancellationToken)
    {
        var ids = rows.Where(d => d.IsActive).Select(d => d.Id).ToArray();
        if (ids.Length == 0)
        {
            return [];
        }

        var from = period.From;
        var to = period.To;
        var counted = new[] { WmsDockAppointmentStatuses.Scheduled, WmsDockAppointmentStatuses.CheckedIn, WmsDockAppointmentStatuses.Completed };
        return await appointments.ListAsync(
            a => ids.Contains(a.DockDoorId) && counted.Contains(a.Status) && a.StartsAt < to && a.EndsAt > from,
            cancellationToken).ConfigureAwait(false);
    }
}
