// <copyright file="TravelBookingStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Travel;

/// <summary>The booking statuses of a leg.</summary>
public static class TravelBookingStatuses
{
    /// <summary>Planned, not booked yet.</summary>
    public const string Planned = "planned";

    /// <summary>Booked.</summary>
    public const string Booked = "booked";

    /// <summary>Cancelled: it stays on the record and costs nothing.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Planned, Booked, Cancelled];
}
