// <copyright file="RpLoadGrid.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.ObjectModel;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>
/// Turns resources, leave, holidays and bookings into the capacity grid every view reads: one cell per employee and period (a day
/// or a Monday to Sunday week) with the net hours, the booked hours and the load. Nothing is stored here.
/// </summary>
public static class RpLoadGrid
{
    /// <summary>The Monday of the week of a day.</summary>
    /// <param name="day">The day.</param>
    /// <returns>The Monday.</returns>
    public static DateOnly WeekStart(DateOnly day) => day.AddDays(1 - RpCapacityCalculator.IsoDay(day));

    /// <summary>Builds the grid.</summary>
    /// <param name="calculator">The capacity calculator.</param>
    /// <param name="resources">The resources.</param>
    /// <param name="bookings">The bookings of any employee; those of employees without a resource are ignored.</param>
    /// <param name="leave">The approved leave by employee.</param>
    /// <param name="from">The first day of the window.</param>
    /// <param name="to">The last day of the window.</param>
    /// <param name="weekly">Whether the periods are weeks, else days.</param>
    /// <returns>The cells by employee, then by the first day of the period.</returns>
    public static IReadOnlyDictionary<Guid, IReadOnlyDictionary<DateOnly, RpLoadCell>> Build(
        RpCapacityCalculator calculator,
        IReadOnlyList<RpResource> resources,
        IReadOnlyList<RpPlannedBooking> bookings,
        IReadOnlyDictionary<Guid, IReadOnlyList<RpLeaveSpan>> leave,
        DateOnly from,
        DateOnly to,
        bool weekly)
    {
        ArgumentNullException.ThrowIfNull(calculator);
        ArgumentNullException.ThrowIfNull(resources);
        ArgumentNullException.ThrowIfNull(bookings);
        ArgumentNullException.ThrowIfNull(leave);
        var start = weekly ? WeekStart(from) : from;
        var end = weekly ? WeekStart(to).AddDays(6) : to;
        var byEmployee = bookings.GroupBy(b => b.EmployeeId).ToDictionary(g => g.Key, g => g.ToList());
        var grid = new Dictionary<Guid, IReadOnlyDictionary<DateOnly, RpLoadCell>>();
        foreach (var resource in resources)
        {
            grid[resource.EmployeeId] = EmployeeCells(
                calculator,
                resource,
                byEmployee.GetValueOrDefault(resource.EmployeeId) ?? [],
                leave.GetValueOrDefault(resource.EmployeeId) ?? [],
                start,
                end,
                weekly);
        }

        return grid;
    }

    /// <summary>The hours a booking really adds: its hours per day on every day the employee would work, holidays excluded.</summary>
    /// <param name="calculator">The capacity calculator.</param>
    /// <param name="resource">The resource.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="hoursPerDay">The hours per day.</param>
    /// <param name="leave">The approved leave of the resource.</param>
    /// <returns>The hours.</returns>
    public static decimal TotalHours(RpCapacityCalculator calculator, RpResource resource, DateOnly from, DateOnly to, decimal hoursPerDay, IReadOnlyList<RpLeaveSpan> leave)
    {
        ArgumentNullException.ThrowIfNull(calculator);
        var bookable = calculator.Daily(resource, from, to, leave).Values.Count(c => c.IsBookable);
        return RpSaturation.Round(bookable * hoursPerDay);
    }

    private static ReadOnlyDictionary<DateOnly, RpLoadCell> EmployeeCells(
        RpCapacityCalculator calculator,
        RpResource resource,
        IReadOnlyList<RpPlannedBooking> bookings,
        IReadOnlyList<RpLeaveSpan> leave,
        DateOnly start,
        DateOnly end,
        bool weekly)
    {
        var capacities = calculator.Daily(resource, start, end, leave);
        var buckets = new SortedDictionary<DateOnly, Bucket>();
        foreach (var (date, capacity) in capacities)
        {
            var key = weekly ? WeekStart(date) : date;
            var bucket = buckets.GetValueOrDefault(key) ?? new Bucket();
            bucket.Contractual += capacity.ContractualHours;
            bucket.Off += capacity.HolidayHours + capacity.LeaveHours;
            bucket.Net += capacity.NetHours;
            buckets[key] = bucket;
        }

        foreach (var booking in bookings)
        {
            for (var day = booking.Start > start ? booking.Start : start; day <= (booking.End < end ? booking.End : end); day = day.AddDays(1))
            {
                if (!capacities.TryGetValue(day, out var capacity) || !capacity.IsBookable)
                {
                    continue;
                }

                var bucket = buckets[weekly ? WeekStart(day) : day];
                bucket.Add(booking);
            }
        }

        return buckets.ToDictionary(p => p.Key, p => p.Value.ToCell(p.Key)).AsReadOnly();
    }

    private sealed class Bucket
    {
        public decimal Contractual { get; set; }

        public decimal Off { get; set; }

        public decimal Net { get; set; }

        private decimal Hard { get; set; }

        private decimal Soft { get; set; }

        private decimal Billable { get; set; }

        private decimal Committed { get; set; }

        private decimal Internal { get; set; }

        public void Add(RpPlannedBooking booking)
        {
            if (booking.Committed)
            {
                Hard += booking.HoursPerDay;
            }
            else
            {
                Soft += booking.HoursPerDay;
            }

            if (booking.Billable)
            {
                Billable += booking.HoursPerDay;
            }
            else
            {
                Internal += booking.HoursPerDay;
            }

            if (booking.Billable && booking.Committed)
            {
                Committed += booking.HoursPerDay;
            }
        }

        public RpLoadCell ToCell(DateOnly start) => new(start, Contractual, Off, Net, Hard, Soft, Billable, Committed, Internal);
    }
}
