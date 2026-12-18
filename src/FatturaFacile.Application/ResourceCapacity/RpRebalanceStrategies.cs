// <copyright file="RpRebalanceStrategies.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>The ways to relieve an overloaded employee.</summary>
public static class RpRebalanceStrategies
{
    /// <summary>Moves the allocation in time, keeping its duration; may hand it to a colleague in the same gesture.</summary>
    public const string Shift = "shift";

    /// <summary>Hands the allocation to another employee.</summary>
    public const string Reassign = "reassign";

    /// <summary>Cuts the allocation in two at a date; the second part can move to a colleague or later in time.</summary>
    public const string Split = "split";

    /// <summary>Changes the dates or the hours per day of the allocation.</summary>
    public const string Resize = "resize";

    /// <summary>Gets the accepted values.</summary>
    public static IReadOnlyList<string> All { get; } = [Shift, Reassign, Split, Resize];
}
