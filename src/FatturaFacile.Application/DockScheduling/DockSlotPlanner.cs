// <copyright file="DockSlotPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DockScheduling;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>Opening windows, busy blocks and free slots. The busy blocks are those of the WMS dock calendar.</summary>
/// <param name="calendar">The calendar.</param>
/// <param name="bookings">The bookings.</param>
/// <param name="clock">The clock.</param>
public sealed class DockSlotPlanner(IRepository<DockAppointment> calendar, IRepository<DockBooking> bookings, IDateTimeProvider clock)
{
    /// <summary>Returns the opening windows of a dock on a day, breaks removed.</summary>
    /// <param name="dock">The dock.</param>
    /// <param name="day">The day.</param>
    /// <returns>The result.</returns>
    public static IReadOnlyList<DockWindowDto> OpenWindows(DockUnit dock, DateOnly day)
    {
        ArgumentNullException.ThrowIfNull(dock);
        var weekday = (((int)day.DayOfWeek + 6) % 7) + 1;
        if (dock.Hours.Weekly.GetValueOrDefault(weekday.ToString(CultureInfo.InvariantCulture)) is not { } hours)
        {
            return [];
        }

        List<DockWindowDto> windows = [new(DockTime.At(day, hours.Open), DockTime.At(day, hours.Close))];
        foreach (var pause in hours.Breaks ?? [])
        {
            var from = DockTime.At(day, pause.Start);
            var to = DockTime.At(day, pause.End);
            windows = [.. windows.SelectMany(w => Cut(w, from, to))];
        }

        return [.. windows.Where(w => w.End > w.Start)];
    }

    /// <summary>Reads the busy blocks of a dock on a day.</summary>
    /// <param name="doorId">The door id.</param>
    /// <param name="day">The day.</param>
    /// <param name="excludedBooking">The excluded booking.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<IReadOnlyList<DockBlockDto>> BlocksAsync(Guid doorId, DateOnly day, Guid? excludedBooking, CancellationToken cancellationToken)
    {
        var from = DockTime.At(day, "00:00");
        var to = from.AddDays(1);
        var rows = await calendar.ListAsync(
            a => a.DockDoorId == doorId && a.StartsAt < to && a.EndsAt > from,
            cancellationToken).ConfigureAwait(false);
        var busy = rows.Where(r => string.Equals(r.Status, WmsDockAppointmentStatuses.Scheduled, StringComparison.Ordinal)
            || string.Equals(r.Status, WmsDockAppointmentStatuses.CheckedIn, StringComparison.Ordinal)).ToList();
        var ids = busy.ConvertAll(r => (Guid?)r.Id);
        var mirrored = (await bookings.ListAsync(b => ids.Contains(b.WmsAppointmentId), cancellationToken).ConfigureAwait(false))
            .ToDictionary(b => b.WmsAppointmentId!.Value);
        DockBlockDto Block(DockAppointment row)
        {
            var booking = mirrored.GetValueOrDefault(row.Id);
            return new DockBlockDto(booking?.Id ?? row.Id, DockTime.Utc(row.StartsAt), DockTime.Utc(row.EndsAt), booking?.Status ?? DockStatuses.Confirmed);
        }

        return [.. busy.Select(Block).Where(b => b.Id != excludedBooking).OrderBy(b => b.Start)];
    }

    /// <summary>Returns the free slots of a dock on a day.</summary>
    /// <param name="dock">The dock.</param>
    /// <param name="day">The day.</param>
    /// <param name="duration">The duration.</param>
    /// <param name="excludedBooking">The excluded booking.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<IReadOnlyList<DockWindowDto>> SlotsAsync(DockUnit dock, DateOnly day, int duration, Guid? excludedBooking, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dock);
        return SlotsCoreAsync(dock, day, duration, excludedBooking, cancellationToken);
    }

    /// <summary>Refuses a slot outside the opening hours or colliding with another one.</summary>
    /// <param name="dock">The dock.</param>
    /// <param name="start">The start.</param>
    /// <param name="end">The end.</param>
    /// <param name="excludedBooking">The excluded booking.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes with the operation.</returns>
    public Task EnsureFreeAsync(DockUnit dock, DateTime start, DateTime end, Guid? excludedBooking, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dock);
        return EnsureFreeCoreAsync(dock, start, end, excludedBooking, cancellationToken);
    }

    private static bool Collides(IReadOnlyList<DockBlockDto> blocks, DateTime start, DateTime end, int buffer) =>
        blocks.Any(b => start < b.End.AddMinutes(buffer) && end > b.Start.AddMinutes(-buffer));

    private static IEnumerable<DockWindowDto> Cut(DockWindowDto window, DateTime from, DateTime to)
    {
        if (to <= window.Start || from >= window.End)
        {
            yield return window;
            yield break;
        }

        if (from > window.Start)
        {
            yield return window with { End = from };
        }

        if (to < window.End)
        {
            yield return window with { Start = to };
        }
    }

    private async Task<IReadOnlyList<DockWindowDto>> SlotsCoreAsync(DockUnit dock, DateOnly day, int duration, Guid? excludedBooking, CancellationToken cancellationToken)
    {
        var grid = Math.Max(1, dock.Rules.GridMinutes!.Value);
        var blocks = await BlocksAsync(dock.Door.Id, day, excludedBooking, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        var slots = new List<DockWindowDto>();
        foreach (var window in OpenWindows(dock, day))
        {
            for (var start = window.Start; start.AddMinutes(duration) <= window.End; start = start.AddMinutes(grid))
            {
                var end = start.AddMinutes(duration);
                if (start >= now && !Collides(blocks, start, end, dock.BufferMinutes))
                {
                    slots.Add(new DockWindowDto(start, end));
                }
            }
        }

        return slots;
    }

    private async Task EnsureFreeCoreAsync(DockUnit dock, DateTime start, DateTime end, Guid? excludedBooking, CancellationToken cancellationToken)
    {
        var day = DockTime.Day(start);
        if (!OpenWindows(dock, day).Any(w => start >= w.Start && end <= w.End))
        {
            throw DockErrors.Rule("outside_operating_hours", "The slot is outside the operating hours of the dock.", (nameof(dock), dock.Door.Code));
        }

        var blocks = await BlocksAsync(dock.Door.Id, day, excludedBooking, cancellationToken).ConfigureAwait(false);
        if (Collides(blocks, start, end, dock.BufferMinutes))
        {
            throw DockErrors.Conflict("slot_unavailable", "The slot has just been taken.", (nameof(dock), dock.Door.Code));
        }
    }
}
