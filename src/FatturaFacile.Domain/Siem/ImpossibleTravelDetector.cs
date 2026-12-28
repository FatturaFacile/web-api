// <copyright file="ImpossibleTravelDetector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Siem;

/// <summary>Two sign-ins further apart than a plane can fly in the elapsed time.</summary>
public static class ImpossibleTravelDetector
{
    private const double EarthRadiusKm = 6371.0088;

    /// <summary>The great circle distance of two points.</summary>
    /// <param name="from">The first point (latitude, longitude) in degrees.</param>
    /// <param name="to">The second point (latitude, longitude) in degrees.</param>
    /// <returns>The distance in kilometres.</returns>
    public static double DistanceKm((double Latitude, double Longitude) from, (double Latitude, double Longitude) to)
    {
        var latitude = Radians(to.Latitude - from.Latitude);
        var longitude = Radians(to.Longitude - from.Longitude);
        var a = Math.Pow(Math.Sin(latitude / 2), 2)
            + (Math.Cos(Radians(from.Latitude)) * Math.Cos(Radians(to.Latitude)) * Math.Pow(Math.Sin(longitude / 2), 2));
        return EarthRadiusKm * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    }

    /// <summary>Assesses a movement.</summary>
    /// <param name="distanceKm">The distance.</param>
    /// <param name="elapsed">The time between the two sign-ins.</param>
    /// <param name="maxSpeedKmh">The fastest plausible speed.</param>
    /// <param name="minDistanceKm">The distance below which nothing is flagged.</param>
    /// <returns>The speed in km/h when the movement is impossible, otherwise <see langword="null"/>.</returns>
    public static double? ImpossibleSpeed(double distanceKm, TimeSpan elapsed, double maxSpeedKmh, double minDistanceKm)
    {
        if (distanceKm < minDistanceKm)
        {
            return null;
        }

        var speed = distanceKm / (Math.Max(1, Math.Abs(elapsed.TotalSeconds)) / 3600);
        return speed > maxSpeedKmh ? speed : null;
    }

    private static double Radians(double degrees) => degrees * Math.PI / 180;
}
