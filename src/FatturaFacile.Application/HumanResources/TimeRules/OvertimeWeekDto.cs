// <copyright file="OvertimeWeekDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>The overtime of an ISO week, after the daily overtime already counted.</summary>
/// <param name="Week">The ISO week, as yyyy-Www.</param>
/// <param name="WorkedMinutes">The minutes worked in the part of the week inside the period.</param>
/// <param name="DailyOvertimeMinutes">The minutes already counted by the daily rules.</param>
/// <param name="Overtime">The overtime of the weekly rules.</param>
public sealed record OvertimeWeekDto(string Week, int WorkedMinutes, int DailyOvertimeMinutes, IReadOnlyList<OvertimeBandDto> Overtime);
