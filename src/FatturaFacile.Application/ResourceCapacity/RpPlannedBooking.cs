// <copyright file="RpPlannedBooking.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>A booking as the load engine reads it: an allocation, or a hypothetical one when a candidate is evaluated.</summary>
/// <param name="EmployeeId">The employee.</param>
/// <param name="Start">The first day.</param>
/// <param name="End">The last day.</param>
/// <param name="HoursPerDay">The hours booked on every working day.</param>
/// <param name="Committed">Whether the booking is committed rather than tentative.</param>
/// <param name="Billable">Whether the hours are billable.</param>
public sealed record RpPlannedBooking(Guid EmployeeId, DateOnly Start, DateOnly End, decimal HoursPerDay, bool Committed, bool Billable);
