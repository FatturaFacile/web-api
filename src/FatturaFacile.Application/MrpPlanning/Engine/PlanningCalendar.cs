// <copyright file="PlanningCalendar.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MrpPlanning.Engine;

/// <summary>Counts lead times around weekends and supplier shutdowns.</summary>
/// <param name="shutdowns">The closures.</param>
/// <param name="apply">Whether the closures apply.</param>
public sealed class PlanningCalendar(IReadOnlyList<ShutdownRange> shutdowns, bool apply)
{
    private const int GuardDays = 3650;

    /// <summary>Counts a lead time back from a day and lands on a working day.</summary>
    /// <param name="due">The day.</param>
    /// <param name="days">The lead time.</param>
    /// <param name="supplier">The supplier calendar.</param>
    /// <returns>The day and whether a closure moved it.</returns>
    public (DateOnly Date, bool Shifted) Subtract(DateOnly due, int days, string? supplier)
    {
        var day = due;
        var shifted = false;
        for (var (remaining, guard) = (Math.Max(0, days), 0); remaining > 0 && guard < GuardDays; guard++)
        {
            day = day.AddDays(-1);
            if (IsShutdown(day, supplier))
            {
                shifted = true;
                continue;
            }

            remaining--;
        }

        for (var guard = 0; !IsWorkingDay(day, supplier) && guard < GuardDays; guard++)
        {
            shifted = shifted || IsShutdown(day, supplier);
            day = day.AddDays(-1);
        }

        return (day, shifted);
    }

    /// <summary>Counts a lead time forward, skipping closures.</summary>
    /// <param name="start">The day.</param>
    /// <param name="days">The lead time.</param>
    /// <param name="supplier">The supplier calendar.</param>
    /// <returns>The day and whether a closure moved it.</returns>
    public (DateOnly Date, bool Shifted) Add(DateOnly start, int days, string? supplier)
    {
        var day = start;
        var shifted = false;
        for (var (remaining, guard) = (Math.Max(0, days), 0); remaining > 0 && guard < GuardDays; guard++)
        {
            day = day.AddDays(1);
            if (IsShutdown(day, supplier))
            {
                shifted = true;
                continue;
            }

            remaining--;
        }

        return (day, shifted);
    }

    /// <summary>The first working day from a day.</summary>
    /// <param name="date">The day.</param>
    /// <param name="supplier">The supplier calendar.</param>
    /// <returns>The working day.</returns>
    public DateOnly NextWorkingDay(DateOnly date, string? supplier)
    {
        var day = date;
        for (var guard = 0; !IsWorkingDay(day, supplier) && guard < GuardDays; guard++)
        {
            day = day.AddDays(1);
        }

        return day;
    }

    private bool IsShutdown(DateOnly day, string? supplier) =>
        apply && shutdowns.Any(p => (p.SupplierKey is null || string.Equals(p.SupplierKey, supplier, StringComparison.Ordinal)) && day >= p.Start && day <= p.End);

    private bool IsWorkingDay(DateOnly day, string? supplier) =>
        day.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday) && !IsShutdown(day, supplier);
}
