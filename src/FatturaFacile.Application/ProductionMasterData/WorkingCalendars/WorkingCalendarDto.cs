// <copyright file="WorkingCalendarDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.WorkingCalendars;

/// <summary>A working calendar.</summary>
public sealed record WorkingCalendarDto
{
    /// <summary>Gets the calendar.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the time zone.</summary>
    public string Timezone { get; init; } = string.Empty;

    /// <summary>Gets the country.</summary>
    public string CountryCode { get; init; } = string.Empty;

    /// <summary>Gets the canton or province.</summary>
    public string? RegionCode { get; init; }

    /// <summary>Gets a value indicating whether it is the default calendar.</summary>
    public bool IsDefault { get; init; }

    /// <summary>Gets the weekly shifts.</summary>
    public IReadOnlyList<CalendarShiftDto> Shifts { get; init; } = [];

    /// <summary>Gets the planned shutdowns.</summary>
    public IReadOnlyList<CalendarClosureDto> Closures { get; init; } = [];

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }
}
