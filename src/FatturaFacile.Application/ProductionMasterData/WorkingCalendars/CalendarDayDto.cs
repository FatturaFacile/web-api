// <copyright file="CalendarDayDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.WorkingCalendars;

/// <summary>A resolved day of a calendar.</summary>
/// <param name="Date">The day.</param>
/// <param name="DayType">working_shift, holiday, non_working_weekend or planned_shutdown.</param>
/// <param name="Label">The holiday or shutdown reason.</param>
/// <param name="AvailableMinutes">The net minutes.</param>
/// <param name="Shifts">The shifts.</param>
public sealed record CalendarDayDto(DateOnly Date, string DayType, string? Label, int AvailableMinutes, IReadOnlyList<CalendarDayShiftDto> Shifts);
