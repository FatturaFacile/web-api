// <copyright file="ShiftTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Mobile;

/// <summary>
/// The kinds of shift (Laravel "in:regular,night,on_call,holiday").
/// </summary>
public static class ShiftTypes
{
    /// <summary>A regular daytime shift.</summary>
    public const string Regular = "regular";

    /// <summary>A night shift.</summary>
    public const string Night = "night";

    /// <summary>An on-call shift.</summary>
    public const string OnCall = "on_call";

    /// <summary>A shift on a public holiday.</summary>
    public const string Holiday = "holiday";

    /// <summary>Gets every kind of shift.</summary>
    public static IReadOnlyList<string> All { get; } = [Regular, Night, OnCall, Holiday];
}
