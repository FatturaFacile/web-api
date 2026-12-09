// <copyright file="SlotDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;

namespace FatturaFacile.Application.AdventureParks.Slots;

/// <summary>
/// A recurring slot of the park.
/// </summary>
/// <param name="Id">The slot.</param>
/// <param name="StartTime">The start as "HH:mm".</param>
/// <param name="EndTime">The end as "HH:mm".</param>
/// <param name="DurationMinutes">The length of the slot.</param>
/// <param name="WristbandColor">The wristband colour.</param>
/// <param name="Weekdays">The ISO weekdays it runs, or <see langword="null"/> for every day.</param>
/// <param name="IsActive">Whether it can be booked.</param>
public sealed record SlotDto(
    Guid Id,
    string StartTime,
    string EndTime,
    int DurationMinutes,
    string WristbandColor,
    IReadOnlyList<int>? Weekdays,
    bool IsActive)
{
    /// <summary>Builds the slot as returned to the client.</summary>
    /// <param name="slot">The slot.</param>
    /// <returns>The slot as returned to the client.</returns>
    public static SlotDto From(SlotTemplate slot)
    {
        ArgumentNullException.ThrowIfNull(slot);
        return new SlotDto(slot.Id, slot.StartTime, slot.EndTime, slot.Window().DurationMinutes, slot.WristbandColor, slot.Weekdays, slot.IsActive);
    }
}
