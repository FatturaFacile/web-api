// <copyright file="SchoolBookingStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// States of a school booking (listed by the lookups; the bookings themselves belong to a later slice).
/// </summary>
public static class SchoolBookingStatuses
{
    /// <summary>Longest stored value.</summary>
    public const int MaxLength = 20;

    /// <summary>Being prepared.</summary>
    public const string Draft = "DRAFT";

    /// <summary>Confirmed.</summary>
    public const string Confirmed = "CONFIRMED";

    /// <summary>The visit took place.</summary>
    public const string Completed = "COMPLETED";

    /// <summary>The electronic invoice was generated.</summary>
    public const string Invoiced = "INVOICED";

    /// <summary>Gets every state.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Confirmed, Completed, Invoiced];
}
