// <copyright file="RpBookingTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ResourceCapacity;

/// <summary>
/// The kinds of booking: a tentative one holds capacity for an open opportunity, a committed one belongs to an active project.
/// </summary>
public static class RpBookingTypes
{
    /// <summary>A tentative booking.</summary>
    public const string SoftTentative = "SoftTentative";

    /// <summary>A committed booking.</summary>
    public const string HardCommitted = "HardCommitted";

    /// <summary>Gets the accepted values.</summary>
    public static IReadOnlyList<string> All { get; } = [SoftTentative, HardCommitted];

    /// <summary>Tells whether a booking type is the committed one.</summary>
    /// <param name="bookingType">The booking type.</param>
    /// <returns>True for a committed booking.</returns>
    public static bool IsCommitted(string? bookingType) => string.Equals(bookingType, HardCommitted, StringComparison.Ordinal);
}
