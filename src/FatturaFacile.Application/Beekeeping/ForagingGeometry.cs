// <copyright file="ForagingGeometry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Finds the apiaries whose foraging circles overlap (they share flora and varroa pressure).
/// </summary>
public static class ForagingGeometry
{
    private const double EarthRadiusM = 6_371_008.8;

    /// <summary>The great-circle (haversine) distance between two WGS84 points.</summary>
    /// <param name="latitude">The first latitude.</param>
    /// <param name="longitude">The first longitude.</param>
    /// <param name="otherLatitude">The second latitude.</param>
    /// <param name="otherLongitude">The second longitude.</param>
    /// <returns>The distance in metres.</returns>
    public static double DistanceM(double latitude, double longitude, double otherLatitude, double otherLongitude)
    {
        var lat1 = double.DegreesToRadians(latitude);
        var lat2 = double.DegreesToRadians(otherLatitude);
        var halfLat = Math.Sin((lat2 - lat1) / 2);
        var halfLon = Math.Sin(double.DegreesToRadians(otherLongitude - longitude) / 2);
        var a = (halfLat * halfLat) + (Math.Cos(lat1) * Math.Cos(lat2) * halfLon * halfLon);
        return 2 * EarthRadiusM * Math.Asin(Math.Min(1.0, Math.Sqrt(a)));
    }

    /// <summary>The overlapping pairs of the located apiaries.</summary>
    /// <param name="apiaries">The apiaries.</param>
    /// <returns>The pairs.</returns>
    public static IReadOnlyList<ForagingOverlapDto> Overlaps(IReadOnlyList<Apiary> apiaries)
    {
        ArgumentNullException.ThrowIfNull(apiaries);
        var located = apiaries.Where(a => a.Latitude is not null && a.Longitude is not null).ToList();
        var pairs = new List<ForagingOverlapDto>();

        for (var i = 0; i < located.Count; i++)
        {
            for (var j = i + 1; j < located.Count; j++)
            {
                var first = located[i];
                var second = located[j];
                var distance = DistanceM((double)first.Latitude!.Value, (double)first.Longitude!.Value, (double)second.Latitude!.Value, (double)second.Longitude!.Value);
                var reach = first.ForagingRadiusM + second.ForagingRadiusM;
                if (distance >= reach)
                {
                    continue;
                }

                var smaller = Math.Min(first.ForagingRadiusM, second.ForagingRadiusM);
                var percent = smaller == 0 ? 0 : Math.Round(Math.Clamp((reach - distance) / (2.0 * smaller) * 100, 0, 100), 1, MidpointRounding.AwayFromZero);
                pairs.Add(new ForagingOverlapDto(first.Id, second.Id, Math.Round(distance, 1, MidpointRounding.AwayFromZero), percent));
            }
        }

        return pairs;
    }
}
