// <copyright file="TicketStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// States of a timed-slot ticket: BOOKED, WAIVER_SIGNED, EQUIPPED, ON_COURSE, RETURNED, with NO_SHOW from the first two.
/// </summary>
public static class TicketStatuses
{
    /// <summary>Longest stored value.</summary>
    public const int MaxLength = 20;

    /// <summary>Booked, waiver not signed yet.</summary>
    public const string Booked = "BOOKED";

    /// <summary>The waiver is signed.</summary>
    public const string WaiverSigned = "WAIVER_SIGNED";

    /// <summary>Every participant holds a harness.</summary>
    public const string Equipped = "EQUIPPED";

    /// <summary>The group is on the course.</summary>
    public const string OnCourse = "ON_COURSE";

    /// <summary>The equipment is back.</summary>
    public const string Returned = "RETURNED";

    /// <summary>The group never came.</summary>
    public const string NoShow = "NO_SHOW";

    /// <summary>Gets every state.</summary>
    public static IReadOnlyList<string> All { get; } = [Booked, WaiverSigned, Equipped, OnCourse, Returned, NoShow];

    /// <summary>Gets the states in which a signed waiver is on file.</summary>
    public static IReadOnlyList<string> WaiverCovered { get; } = [WaiverSigned, Equipped, OnCourse];

    /// <summary>Gets the states that no longer hold harnesses in the stock of the slot.</summary>
    public static IReadOnlyList<string> Released { get; } = [Returned, NoShow];

    /// <summary>Tells whether the life cycle allows a change of state.</summary>
    /// <param name="from">The current state.</param>
    /// <param name="to">The new state.</param>
    /// <returns><see langword="true"/> when the change is allowed.</returns>
    public static bool CanTransition(string from, string to) => (from, to) switch
    {
        (Booked, WaiverSigned or NoShow) => true,
        (WaiverSigned, Equipped or NoShow) => true,
        (Equipped, OnCourse or Returned) => true,
        (OnCourse, Returned) => true,
        _ => false,
    };
}
