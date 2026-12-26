// <copyright file="WorkflowCalendarDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Calendars;

/// <summary>A business calendar.</summary>
public sealed record WorkflowCalendarDto
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the time zone.</summary>
    public string Timezone { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether Monday is worked.</summary>
    public bool WorkMonday { get; init; }

    /// <summary>Gets a value indicating whether Tuesday is worked.</summary>
    public bool WorkTuesday { get; init; }

    /// <summary>Gets a value indicating whether Wednesday is worked.</summary>
    public bool WorkWednesday { get; init; }

    /// <summary>Gets a value indicating whether Thursday is worked.</summary>
    public bool WorkThursday { get; init; }

    /// <summary>Gets a value indicating whether Friday is worked.</summary>
    public bool WorkFriday { get; init; }

    /// <summary>Gets a value indicating whether Saturday is worked.</summary>
    public bool WorkSaturday { get; init; }

    /// <summary>Gets a value indicating whether Sunday is worked.</summary>
    public bool WorkSunday { get; init; }

    /// <summary>Gets the start of the working day, "HH:mm".</summary>
    public string WorkHoursStart { get; init; } = string.Empty;

    /// <summary>Gets the end of the working day, "HH:mm".</summary>
    public string WorkHoursEnd { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether this is the default calendar.</summary>
    public bool IsDefault { get; init; }

    /// <summary>Gets the number of holidays.</summary>
    public int HolidaysCount { get; init; }
}
