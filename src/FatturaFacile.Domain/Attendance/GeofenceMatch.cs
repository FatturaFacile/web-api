// <copyright file="GeofenceMatch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Attendance;

/// <summary>The result of checking a position against the sites.</summary>
/// <param name="SiteId">The best site, if any.</param>
/// <param name="WithinGeofence">Whether the position is inside the radius of the site.</param>
/// <param name="WifiMatched">Whether the Wi-Fi network is allowed by the site.</param>
/// <param name="DistanceMeters">The distance from the site.</param>
public sealed record GeofenceMatch(Guid? SiteId, bool WithinGeofence, bool WifiMatched, int? DistanceMeters);
