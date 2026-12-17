// <copyright file="CalendarDayShiftDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.WorkingCalendars;

/// <summary>A shift on a given day.</summary>
/// <param name="ShiftCode">The code.</param>
/// <param name="StartAt">The start instant.</param>
/// <param name="EndAt">The end instant.</param>
/// <param name="NetMinutes">The net minutes.</param>
/// <param name="LaborMultiplier">The labor multiplier.</param>
public sealed record CalendarDayShiftDto(string ShiftCode, DateTimeOffset StartAt, DateTimeOffset EndAt, int NetMinutes, decimal LaborMultiplier);
