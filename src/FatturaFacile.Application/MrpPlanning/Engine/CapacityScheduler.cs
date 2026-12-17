// <copyright file="CapacityScheduler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MrpPlanning;

namespace FatturaFacile.Application.MrpPlanning.Engine;

/// <summary>Capacity planning on daily buckets, earliest need date first.</summary>
public static class CapacityScheduler
{
    private const int GuardDays = 1500;

    /// <summary>Places the operations of the orders; fixed blocks load the days first.</summary>
    /// <param name="orders">The orders.</param>
    /// <param name="snapshot">The calendars, alternatives and fixed blocks.</param>
    /// <returns>The new blocks.</returns>
    public static IReadOnlyList<ScheduleBlockPlan> Schedule(IReadOnlyList<SchedulableOrder> orders, MrpSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(orders);
        ArgumentNullException.ThrowIfNull(snapshot);
        var parameters = snapshot.Parameters;
        var loaded = Loads(snapshot.FixedBlocks);
        var blocks = new List<ScheduleBlockPlan>();
        foreach (var order in orders.OrderBy(o => o.NeedBy))
        {
            var placed = parameters.Backward ? PlaceOrder(order, snapshot, loaded, backward: true, order.NeedBy) : null;
            if (placed is not null && parameters.Finite && placed.Exists(b => b.StartDate < parameters.Today))
            {
                placed = null;
            }

            placed ??= PlaceOrder(order, snapshot, loaded, backward: false, parameters.Today);
            foreach (var block in placed)
            {
                Load(loaded, block);
                blocks.Add(block);
            }
        }

        return blocks;
    }

    /// <summary>The daily load of a set of blocks.</summary>
    /// <param name="blocks">The blocks.</param>
    /// <param name="calendars">The calendars.</param>
    /// <returns>One row per work center and day.</returns>
    public static IReadOnlyList<CapacityLoad> Buckets(IEnumerable<ScheduleBlockPlan> blocks, IReadOnlyDictionary<Guid, WorkCenterCalendar> calendars)
    {
        ArgumentNullException.ThrowIfNull(blocks);
        ArgumentNullException.ThrowIfNull(calendars);
        var rows = Loads(blocks)
            .Select(p => new CapacityLoad(p.Key.Center, p.Key.Date, calendars.TryGetValue(p.Key.Center, out var c) ? c.AvailableMinutes(p.Key.Date) : 0, p.Value))
            .OrderBy(r => r.WorkCenterId).ThenBy(r => r.Date);
        return [.. rows];
    }

    /// <summary>Fills minutes day by day from an anchor.</summary>
    /// <param name="calendar">The calendar.</param>
    /// <param name="minutes">The minutes.</param>
    /// <param name="anchor">The first day tried.</param>
    /// <param name="backward">Whether to fill towards the past.</param>
    /// <param name="booked">The minutes already booked on a day, or null for infinite capacity.</param>
    /// <returns>The segments in date order.</returns>
    public static IReadOnlyList<MrpSegment> Place(WorkCenterCalendar calendar, int minutes, DateOnly anchor, bool backward, Func<DateOnly, int>? booked)
    {
        ArgumentNullException.ThrowIfNull(calendar);
        if (!calendar.HasAnyCapacity)
        {
            return [new MrpSegment(anchor, minutes)];
        }

        var segments = new List<MrpSegment>();
        var remaining = minutes;
        var day = anchor;
        for (var guard = 0; remaining > 0 && guard < GuardDays; guard++)
        {
            var available = calendar.AvailableMinutes(day);
            var take = available <= 0 ? 0 : Math.Min(remaining, Math.Max(0, available - (booked?.Invoke(day) ?? 0)));
            if (take > 0)
            {
                segments.Add(new MrpSegment(day, take));
                remaining -= take;
            }

            day = day.AddDays(backward ? -1 : 1);
        }

        if (remaining > 0)
        {
            segments.Add(new MrpSegment(day, remaining));
        }

        return [.. segments.OrderBy(s => s.Date)];
    }

    private static List<ScheduleBlockPlan> PlaceOrder(SchedulableOrder order, MrpSnapshot snapshot, Dictionary<(Guid Center, DateOnly Date), int> shared, bool backward, DateOnly anchor)
    {
        var finite = snapshot.Parameters.Finite;
        var loaded = new Dictionary<(Guid Center, DateOnly Date), int>(shared);
        var operations = backward ? order.Operations.OrderByDescending(o => o.Sequence) : order.Operations.OrderBy(o => o.Sequence);
        var cursor = anchor;
        var blocks = new List<ScheduleBlockPlan>();
        foreach (var operation in operations)
        {
            var minutes = operation.MinutesFor(order.Quantity);
            if (minutes <= 0)
            {
                continue;
            }

            var alternatives = finite && snapshot.Alternatives.TryGetValue(operation.WorkCenterId, out var others) ? others : [];
            ScheduleBlockPlan? best = null;
            foreach (var center in new[] { operation.WorkCenterId }.Concat(alternatives))
            {
                var calendar = snapshot.Calendars.GetValueOrDefault(center) ?? new WorkCenterCalendar(center, [], new Dictionary<DateOnly, int>());
                var segments = Place(calendar, minutes, cursor, backward, finite ? day => loaded.GetValueOrDefault((center, day)) : null);
                var candidate = new ScheduleBlockPlan(order.ProposalId, center, operation.Sequence, minutes, segments, center == operation.WorkCenterId ? null : operation.WorkCenterId);
                if (best is null || (backward ? candidate.StartDate > best.StartDate : candidate.EndDate < best.EndDate))
                {
                    best = candidate;
                }
            }

            Load(loaded, best!);
            blocks.Add(best!);
            cursor = backward ? best!.StartDate : best!.EndDate;
        }

        return blocks;
    }

    private static Dictionary<(Guid Center, DateOnly Date), int> Loads(IEnumerable<ScheduleBlockPlan> blocks)
    {
        var loaded = new Dictionary<(Guid Center, DateOnly Date), int>();
        foreach (var block in blocks)
        {
            Load(loaded, block);
        }

        return loaded;
    }

    private static void Load(Dictionary<(Guid Center, DateOnly Date), int> loaded, ScheduleBlockPlan block)
    {
        foreach (var segment in block.Segments)
        {
            var key = (block.WorkCenterId, segment.Date);
            loaded[key] = loaded.GetValueOrDefault(key) + segment.Minutes;
        }
    }
}
