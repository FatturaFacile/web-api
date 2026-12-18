// <copyright file="AttWorkModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Domain.Attendance;

/// <summary>Where the work is done.</summary>
public static class AttWorkModes
{
    /// <summary>On site, at the office.</summary>
    public const string OnSiteOffice = "on_site_office";

    /// <summary>Remote or smart working.</summary>
    public const string RemoteSmartWorking = "remote_smart_working";

    /// <summary>At a client or in the field.</summary>
    public const string FieldClientSite = "field_client_site";

    /// <summary>On a business trip.</summary>
    public const string BusinessTrip = "business_trip";

    /// <summary>Gets the modes.</summary>
    public static IReadOnlyList<string> All { get; } = [OnSiteOffice, RemoteSmartWorking, FieldClientSite, BusinessTrip];

    /// <summary>Tells whether a position is read at the punch: never for remote work.</summary>
    /// <param name="mode">The mode.</param>
    /// <returns>True when the position may be captured.</returns>
    public static bool CapturesPosition(string mode) => !string.Equals(mode, RemoteSmartWorking, StringComparison.Ordinal);

    /// <summary>Maps a mode to the work location of the working time.</summary>
    /// <param name="mode">The mode.</param>
    /// <returns>The work location.</returns>
    public static string ToLocation(string mode) => mode switch
    {
        RemoteSmartWorking => WorkLocations.SmartWorking,
        FieldClientSite => WorkLocations.ClientSite,
        BusinessTrip => WorkLocations.Field,
        _ => WorkLocations.Office,
    };

    /// <summary>Maps a work location of the working time back to the work mode.</summary>
    /// <param name="location">The work location, one of <see cref="WorkLocations"/>.</param>
    /// <returns>The work mode, the office for an unknown location.</returns>
    public static string FromLocation(string? location) => location switch
    {
        WorkLocations.SmartWorking or WorkLocations.Remote => RemoteSmartWorking,
        WorkLocations.ClientSite => FieldClientSite,
        WorkLocations.Field => BusinessTrip,
        _ => OnSiteOffice,
    };
}
