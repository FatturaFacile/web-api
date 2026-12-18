// <copyright file="RpDailyCapacity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>The capacity of one employee on one day: the contractual hours minus holidays and approved leave.</summary>
/// <param name="Date">The day.</param>
/// <param name="ContractualHours">The hours of a regular working day.</param>
/// <param name="HolidayHours">The hours lost to a public holiday.</param>
/// <param name="LeaveHours">The hours lost to approved leave.</param>
/// <param name="IsFullHoliday">Whether the whole day is a public holiday.</param>
public sealed record RpDailyCapacity(DateOnly Date, decimal ContractualHours, decimal HolidayHours, decimal LeaveHours, bool IsFullHoliday)
{
    /// <summary>Gets the net hours, never below zero.</summary>
    public decimal NetHours => Math.Max(0m, ContractualHours - HolidayHours - LeaveHours);

    /// <summary>
    /// Gets a value indicating whether hours booked on the day count: only where the employee would work, so a weekend, a day
    /// off or a public holiday carries no booking. A day of leave does count, so booking someone on leave shows as overload.
    /// </summary>
    public bool IsBookable => ContractualHours > 0m && !IsFullHoliday;
}
