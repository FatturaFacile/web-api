// <copyright file="SlotFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AdventureParks.Slots;

/// <summary>
/// The fields of a slot as received; on a change a field that is not sent keeps its value.
/// </summary>
public abstract record SlotFields
{
    /// <summary>Gets the start as "HH:mm".</summary>
    public Optional<string?> StartTime { get; init; }

    /// <summary>Gets the end as "HH:mm".</summary>
    public Optional<string?> EndTime { get; init; }

    /// <summary>Gets the wristband colour.</summary>
    public Optional<string?> WristbandColor { get; init; }

    /// <summary>Gets the ISO weekdays (1 = Monday) the slot runs.</summary>
    public Optional<IReadOnlyList<decimal>?> Weekdays { get; init; }

    /// <summary>Gets whether the slot can be booked.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Gets the weekdays as sorted distinct numbers, or <see langword="null"/> when there are none.</summary>
    /// <returns>The weekdays.</returns>
    public IReadOnlyList<int>? NormalizedWeekdays() =>
        Weekdays.Value is { Count: > 0 } days ? [.. days.Select(day => (int)day).Distinct().Order()] : null;
}
