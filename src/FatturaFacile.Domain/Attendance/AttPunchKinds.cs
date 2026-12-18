// <copyright file="AttPunchKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Domain.Attendance;

/// <summary>The punches of the time clock.</summary>
public static class AttPunchKinds
{
    /// <summary>Starts the shift.</summary>
    public const string ClockIn = "clock_in";

    /// <summary>Starts a break.</summary>
    public const string BreakStart = "break_start";

    /// <summary>Ends a break.</summary>
    public const string BreakEnd = "break_end";

    /// <summary>Ends the shift.</summary>
    public const string ClockOut = "clock_out";

    /// <summary>Gets the punches.</summary>
    public static IReadOnlyList<string> All { get; } = [ClockIn, BreakStart, BreakEnd, ClockOut];

    /// <summary>Maps a punch to the event type of the working time.</summary>
    /// <param name="kind">The punch.</param>
    /// <returns>The event type.</returns>
    public static string ToEventType(string kind) => kind switch
    {
        BreakStart => ClockEventTypes.BreakStart,
        BreakEnd => ClockEventTypes.BreakEnd,
        ClockOut => ClockEventTypes.Out,
        _ => ClockEventTypes.In,
    };

    /// <summary>Maps an event type of the working time to a punch.</summary>
    /// <param name="eventType">The event type.</param>
    /// <returns>The punch.</returns>
    public static string FromEventType(string eventType) => eventType switch
    {
        ClockEventTypes.BreakStart => BreakStart,
        ClockEventTypes.BreakEnd => BreakEnd,
        ClockEventTypes.Out => ClockOut,
        _ => ClockIn,
    };
}
