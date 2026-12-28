// <copyright file="WorkflowCalendarFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Calendars;

/// <summary>The fields of a calendar sent by the caller.</summary>
public sealed record WorkflowCalendarFields
{
    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the time zone.</summary>
    public Optional<string?> Timezone { get; init; }

    /// <summary>Gets whether Monday is worked.</summary>
    public Optional<bool?> WorkMonday { get; init; }

    /// <summary>Gets whether Tuesday is worked.</summary>
    public Optional<bool?> WorkTuesday { get; init; }

    /// <summary>Gets whether Wednesday is worked.</summary>
    public Optional<bool?> WorkWednesday { get; init; }

    /// <summary>Gets whether Thursday is worked.</summary>
    public Optional<bool?> WorkThursday { get; init; }

    /// <summary>Gets whether Friday is worked.</summary>
    public Optional<bool?> WorkFriday { get; init; }

    /// <summary>Gets whether Saturday is worked.</summary>
    public Optional<bool?> WorkSaturday { get; init; }

    /// <summary>Gets whether Sunday is worked.</summary>
    public Optional<bool?> WorkSunday { get; init; }

    /// <summary>Gets the start of the working day, "HH:mm".</summary>
    public Optional<string?> WorkHoursStart { get; init; }

    /// <summary>Gets the end of the working day, "HH:mm".</summary>
    public Optional<string?> WorkHoursEnd { get; init; }

    /// <summary>Gets whether this becomes the default calendar.</summary>
    public Optional<bool?> IsDefault { get; init; }
}
