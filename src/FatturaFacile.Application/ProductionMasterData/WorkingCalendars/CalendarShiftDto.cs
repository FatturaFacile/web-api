// <copyright file="CalendarShiftDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.WorkingCalendars;

/// <summary>A weekly shift.</summary>
/// <param name="DayOfWeek">The ISO day, 1 (Monday) to 7.</param>
/// <param name="ShiftCode">The code.</param>
/// <param name="StartTime">The local start, HH:mm.</param>
/// <param name="EndTime">The local end, HH:mm.</param>
/// <param name="CrossesMidnight">Whether it ends the following day.</param>
/// <param name="BreakMinutes">The break.</param>
/// <param name="NetAvailableMinutes">The net minutes.</param>
/// <param name="LaborMultiplier">The labor multiplier.</param>
public sealed record CalendarShiftDto(int DayOfWeek, string ShiftCode, string StartTime, string EndTime, bool CrossesMidnight, int BreakMinutes, int NetAvailableMinutes, decimal LaborMultiplier);
