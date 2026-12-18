// <copyright file="GeofenceVerifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Attendance;

/// <summary>
/// Checks one position against the virtual geofences. Stateless on purpose: the position and the network name are the inputs of a single
/// punch and nothing is kept (privacy by design).
/// </summary>
public static class GeofenceVerifier
{
    private const double EarthRadiusMeters = 6_371_008.8;

    /// <summary>Computes the great-circle distance with the haversine formula.</summary>
    /// <param name="latitudeA">The latitude of the first point.</param>
    /// <param name="longitudeA">The longitude of the first point.</param>
    /// <param name="latitudeB">The latitude of the second point.</param>
    /// <param name="longitudeB">The longitude of the second point.</param>
    /// <returns>The distance in meters.</returns>
    public static double DistanceMeters(double latitudeA, double longitudeA, double latitudeB, double longitudeB)
    {
        var phiA = ToRadians(latitudeA);
        var phiB = ToRadians(latitudeB);
        var deltaPhi = ToRadians(latitudeB - latitudeA);
        var deltaLambda = ToRadians(longitudeB - longitudeA);
        var a = (Math.Sin(deltaPhi / 2) * Math.Sin(deltaPhi / 2)) + (Math.Cos(phiA) * Math.Cos(phiB) * Math.Sin(deltaLambda / 2) * Math.Sin(deltaLambda / 2));
        return EarthRadiusMeters * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    }

    /// <summary>
    /// Finds the best site for a punch: the closest site whose radius holds the position, else the site of the Wi-Fi network, else the closest
    /// site, reported as outside.
    /// </summary>
    /// <param name="sites">The active sites.</param>
    /// <param name="latitude">The latitude of the position.</param>
    /// <param name="longitude">The longitude of the position.</param>
    /// <param name="wifiSsid">The Wi-Fi network name.</param>
    /// <param name="preferredSiteId">The site the client claims, which restricts the search.</param>
    /// <returns>The match.</returns>
    public static GeofenceMatch Verify(IReadOnlyList<GeofenceSiteSnapshot> sites, double? latitude, double? longitude, string? wifiSsid, Guid? preferredSiteId)
    {
        ArgumentNullException.ThrowIfNull(sites);
        var candidates = preferredSiteId is { } preferred ? sites.Where(s => s.Id == preferred).ToList() : [.. sites];
        var hasPosition = latitude is not null && longitude is not null;
        GeofenceSiteSnapshot? closest = null;
        double? closestDistance = null;
        GeofenceSiteSnapshot? within = null;
        double? withinDistance = null;
        GeofenceSiteSnapshot? wifi = null;
        foreach (var site in candidates)
        {
            double? distance = hasPosition ? DistanceMeters(latitude!.Value, longitude!.Value, site.Latitude, site.Longitude) : null;
            if (distance is { } d)
            {
                if (closestDistance is null || d < closestDistance)
                {
                    closest = site;
                    closestDistance = d;
                }

                if (d <= site.RadiusMeters && (withinDistance is null || d < withinDistance))
                {
                    within = site;
                    withinDistance = d;
                }
            }

            if (wifi is null && AllowsSsid(site, wifiSsid))
            {
                wifi = site;
            }
        }

        if (within is not null)
        {
            return new GeofenceMatch(within.Id, WithinGeofence: true, AllowsSsid(within, wifiSsid), Round(withinDistance));
        }

        if (wifi is not null)
        {
            var wifiDistance = hasPosition ? DistanceMeters(latitude!.Value, longitude!.Value, wifi.Latitude, wifi.Longitude) : (double?)null;
            return new GeofenceMatch(wifi.Id, WithinGeofence: false, WifiMatched: true, Round(wifiDistance));
        }

        return new GeofenceMatch(closest?.Id, WithinGeofence: false, WifiMatched: false, Round(closestDistance));
    }

    private static int? Round(double? value) => value is { } v ? (int)Math.Round(v, MidpointRounding.AwayFromZero) : null;

    private static double ToRadians(double degrees) => degrees * Math.PI / 180d;

    private static bool AllowsSsid(GeofenceSiteSnapshot site, string? wifiSsid)
    {
        var ssid = wifiSsid?.Trim() ?? string.Empty;
        return ssid.Length > 0 && site.WifiSsids.Any(allowed => string.Equals(allowed.Trim(), ssid, StringComparison.OrdinalIgnoreCase));
    }
}
