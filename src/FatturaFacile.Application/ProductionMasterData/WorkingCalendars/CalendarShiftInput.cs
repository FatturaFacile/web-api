// <copyright file="CalendarShiftInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.WorkingCalendars;

/// <summary>A shift of a calendar form.</summary>
public sealed record CalendarShiftInput
{
    /// <summary>Gets the ISO day.</summary>
    public Optional<int?> DayOfWeek { get; init; }

    /// <summary>Gets the code.</summary>
    public Optional<string?> ShiftCode { get; init; }

    /// <summary>Gets the start, HH:mm.</summary>
    public Optional<string?> StartTime { get; init; }

    /// <summary>Gets the end, HH:mm.</summary>
    public Optional<string?> EndTime { get; init; }

    /// <summary>Gets the break minutes.</summary>
    public Optional<int?> BreakMinutes { get; init; }

    /// <summary>Gets the labor multiplier.</summary>
    public Optional<decimal?> LaborMultiplier { get; init; }
}
