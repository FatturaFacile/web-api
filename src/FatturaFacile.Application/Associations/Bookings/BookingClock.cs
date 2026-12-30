// <copyright file="BookingClock.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Bookings;

/// <summary>Reads the instants of bookings as UTC.</summary>
public static class BookingClock
{
    /// <summary>Converts to UTC; a value without offset is already UTC.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The UTC instant.</returns>
    public static DateTime ToUtc(DateTime value) => value.Kind == DateTimeKind.Local
        ? value.ToUniversalTime()
        : DateTime.SpecifyKind(value, DateTimeKind.Utc);
}
