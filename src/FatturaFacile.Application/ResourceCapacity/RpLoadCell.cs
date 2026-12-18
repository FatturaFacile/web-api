// <copyright file="RpLoadCell.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>The capacity and the bookings of one employee over one period (a day or a Monday to Sunday week).</summary>
/// <param name="PeriodStart">The first day of the period.</param>
/// <param name="ContractualHours">The contractual hours.</param>
/// <param name="LeaveAndHolidayHours">The hours lost to holidays and leave.</param>
/// <param name="NetHours">The net hours.</param>
/// <param name="HardHours">The hours of committed bookings.</param>
/// <param name="SoftHours">The hours of tentative bookings.</param>
/// <param name="BillableHours">The billable hours, tentative ones included.</param>
/// <param name="BillableCommittedHours">The billable hours of committed bookings.</param>
/// <param name="InternalHours">The non billable hours.</param>
public sealed record RpLoadCell(
    DateOnly PeriodStart,
    decimal ContractualHours,
    decimal LeaveAndHolidayHours,
    decimal NetHours,
    decimal HardHours,
    decimal SoftHours,
    decimal BillableHours,
    decimal BillableCommittedHours,
    decimal InternalHours)
{
    /// <summary>Gets the committed and tentative hours.</summary>
    public decimal BookedHours => HardHours + SoftHours;

    /// <summary>Gets the booked share of the net hours, in percent.</summary>
    public decimal LoadPercent => RpSaturation.LoadPercent(NetHours, BookedHours);

    /// <summary>Gets the colour band.</summary>
    public string Band => RpSaturation.Band(NetHours, BookedHours, LoadPercent);

    /// <summary>Gets a value indicating whether the bookings exceed the net capacity.</summary>
    public bool IsOverloaded => LoadPercent > RpSaturation.RedAbove;

    /// <summary>Gets an empty cell.</summary>
    /// <param name="periodStart">The first day of the period.</param>
    /// <returns>The cell.</returns>
    public static RpLoadCell Blank(DateOnly periodStart) => new(periodStart, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m);
}
