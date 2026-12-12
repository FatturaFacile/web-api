// <copyright file="WmsDockAppointmentStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The statuses of a dock appointment (Laravel "WmsDockAppointment::Statuses").
/// </summary>
public static class WmsDockAppointmentStatuses
{
    /// <summary>The slot is booked.</summary>
    public const string Scheduled = "scheduled";

    /// <summary>The carrier arrived and occupies the door.</summary>
    public const string CheckedIn = "checked_in";

    /// <summary>The carrier is done.</summary>
    public const string Completed = "completed";

    /// <summary>The booking was cancelled.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>The carrier never came.</summary>
    public const string NoShow = "no_show";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Scheduled, CheckedIn, Completed, Cancelled, NoShow];

    /// <summary>Gets the statuses that keep a door busy.</summary>
    public static IReadOnlyList<string> Busy { get; } = [Scheduled, CheckedIn];
}
