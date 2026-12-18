// <copyright file="ClockEventTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The kinds of clock event.</summary>
public static class ClockEventTypes
{
    /// <summary>The employee starts working.</summary>
    public const string In = "In";

    /// <summary>The employee stops working.</summary>
    public const string Out = "Out";

    /// <summary>A break starts.</summary>
    public const string BreakStart = "BreakStart";

    /// <summary>A break ends.</summary>
    public const string BreakEnd = "BreakEnd";

    /// <summary>Gets every kind.</summary>
    public static IReadOnlyList<string> All { get; } = [In, Out, BreakStart, BreakEnd];

    /// <summary>Tells whether work goes on after an event of this kind.</summary>
    /// <param name="eventType">The kind.</param>
    /// <returns>True for an entry or the end of a break.</returns>
    public static bool StartsWork(string? eventType) =>
        string.Equals(eventType, In, StringComparison.Ordinal) || string.Equals(eventType, BreakEnd, StringComparison.Ordinal);
}
