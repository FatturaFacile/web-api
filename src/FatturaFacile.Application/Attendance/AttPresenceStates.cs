// <copyright file="AttPresenceStates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.Attendance;

/// <summary>The states of the presence board.</summary>
public static class AttPresenceStates
{
    /// <summary>The employee is at work.</summary>
    public const string Working = "working";

    /// <summary>The employee is on a break.</summary>
    public const string Break = "break";

    /// <summary>The employee is out.</summary>
    public const string Out = "out";

    /// <summary>Gets the states.</summary>
    public static IReadOnlyList<string> All { get; } = [Working, Break, Out];

    /// <summary>Reads the state a last punch leaves the employee in.</summary>
    /// <param name="eventType">The last punch, null when there is none.</param>
    /// <returns>The state.</returns>
    public static string Of(string? eventType) => eventType switch
    {
        ClockEventTypes.In or ClockEventTypes.BreakEnd => Working,
        ClockEventTypes.BreakStart => Break,
        _ => Out,
    };
}
