// <copyright file="DashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.DailyChecks;
using FatturaFacile.Application.AdventureParks.Slots;

namespace FatturaFacile.Application.AdventureParks.Dashboard;

/// <summary>
/// The dashboard of a day.
/// </summary>
/// <param name="Date">The day.</param>
/// <param name="Slots">The slots with their stock.</param>
/// <param name="OnCourseCount">The people on the course.</param>
/// <param name="TicketsToday">The tickets of the day, whatever their state.</param>
/// <param name="Alerts">The alerts of the register.</param>
/// <param name="DailyCheck">The opening check of the day, if it was recorded.</param>
public sealed record DashboardDto(
    DateOnly Date,
    IReadOnlyList<SlotAvailabilityDto> Slots,
    int OnCourseCount,
    int TicketsToday,
    DashboardAlertsDto Alerts,
    DailyCheckDto? DailyCheck);
