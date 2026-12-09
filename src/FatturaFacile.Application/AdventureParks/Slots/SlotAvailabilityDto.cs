// <copyright file="SlotAvailabilityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.Slots;

/// <summary>
/// A slot of a day with its stock per size.
/// </summary>
/// <param name="Id">The slot.</param>
/// <param name="StartTime">The start as "HH:mm".</param>
/// <param name="EndTime">The end as "HH:mm".</param>
/// <param name="DurationMinutes">The length of the slot.</param>
/// <param name="WristbandColor">The wristband colour.</param>
/// <param name="IsOpen">Whether the slot runs on the day.</param>
/// <param name="Stock">The stock by harness size.</param>
/// <param name="ActiveVisitors">The people of this slot who are equipped or on the course.</param>
public sealed record SlotAvailabilityDto(
    Guid Id,
    string StartTime,
    string EndTime,
    int DurationMinutes,
    string WristbandColor,
    bool IsOpen,
    IReadOnlyDictionary<string, SizeStockDto> Stock,
    int ActiveVisitors);
