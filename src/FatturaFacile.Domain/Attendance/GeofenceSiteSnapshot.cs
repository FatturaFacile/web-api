// <copyright file="GeofenceSiteSnapshot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Attendance;

/// <summary>The figures of a site that a position is checked against.</summary>
/// <param name="Id">The site.</param>
/// <param name="Latitude">The latitude of the centre.</param>
/// <param name="Longitude">The longitude of the centre.</param>
/// <param name="RadiusMeters">The radius.</param>
/// <param name="WifiSsids">The allowed Wi-Fi network names.</param>
public sealed record GeofenceSiteSnapshot(Guid Id, double Latitude, double Longitude, int RadiusMeters, IReadOnlyList<string> WifiSsids);
