// <copyright file="RpLoadCellDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>A cell of the capacity heatmap.</summary>
/// <param name="PeriodStart">The first day of the period.</param>
/// <param name="ContractualHours">The contractual hours.</param>
/// <param name="LeaveAndHolidayHours">The hours lost to holidays and leave.</param>
/// <param name="NetAvailableHours">The net hours.</param>
/// <param name="HardBookedHours">The hours of committed bookings.</param>
/// <param name="SoftBookedHours">The hours of tentative bookings.</param>
/// <param name="BillableBookedHours">The billable hours.</param>
/// <param name="InternalBookedHours">The non billable hours.</param>
/// <param name="LoadPercent">The booked share of the net hours, in percent.</param>
/// <param name="Band">The colour band: none, green, yellow or red.</param>
/// <param name="IsOverloaded">Whether the bookings exceed the net hours.</param>
public sealed record RpLoadCellDto(
    DateOnly PeriodStart,
    decimal ContractualHours,
    decimal LeaveAndHolidayHours,
    decimal NetAvailableHours,
    decimal HardBookedHours,
    decimal SoftBookedHours,
    decimal BillableBookedHours,
    decimal InternalBookedHours,
    decimal LoadPercent,
    string Band,
    bool IsOverloaded)
{
    /// <summary>Builds the view of a cell.</summary>
    /// <param name="cell">The cell.</param>
    /// <returns>The view.</returns>
    public static RpLoadCellDto From(RpLoadCell cell)
    {
        ArgumentNullException.ThrowIfNull(cell);
        return new RpLoadCellDto(
            cell.PeriodStart,
            RpSaturation.Round(cell.ContractualHours),
            RpSaturation.Round(cell.LeaveAndHolidayHours),
            RpSaturation.Round(cell.NetHours),
            RpSaturation.Round(cell.HardHours),
            RpSaturation.Round(cell.SoftHours),
            RpSaturation.Round(cell.BillableHours),
            RpSaturation.Round(cell.InternalHours),
            cell.LoadPercent,
            cell.Band,
            cell.IsOverloaded);
    }
}
