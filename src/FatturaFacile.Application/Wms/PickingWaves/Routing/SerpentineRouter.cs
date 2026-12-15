// <copyright file="SerpentineRouter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingWaves.Routing;

/// <summary>
/// Orders the stops of a pick list as a serpentine walk and refines it with 2-opt (Laravel "SerpentineRoutingService"). Aisles run
/// along Y side by side along X, a front cross aisle at Y = 0 (where the depot is) and a back one connect them.
/// </summary>
public static class SerpentineRouter
{
    private const double AislePitch = 3.0;
    private const double WalkPitch = 1.2;
    private const double VerticalWeight = 2.5;
    private const double Epsilon = 1.0e-9;
    private const int MaxTwoOptPasses = 25;

    private static readonly RoutePoint Depot = new(-1, 0, 0, 0, string.Empty, string.Empty);

    /// <summary>Places the stops on the floor.</summary>
    /// <param name="stops">The stops.</param>
    /// <returns>The position of every stop, by key.</returns>
    public static IReadOnlyDictionary<int, RoutePoint> Place(IReadOnlyList<RouteStop> stops)
    {
        ArgumentNullException.ThrowIfNull(stops);
        var aisles = stops.Select(AisleOf)
            .Distinct(StringComparer.Ordinal)
            .Order(NaturalTextComparer.Instance)
            .Select((aisle, index) => (aisle, index))
            .ToDictionary(a => a.aisle, a => a.index, StringComparer.Ordinal);
        return stops.ToDictionary(
            s => s.Key,
            s => new RoutePoint(
                s.Key,
                s.X ?? (aisles[AisleOf(s)] * AislePitch),
                s.Y ?? ((s.WalkSequence ?? 0) * WalkPitch),
                s.Z ?? 0,
                AisleOf(s),
                s.BinCode));
    }

    /// <summary>Routes placed stops.</summary>
    /// <param name="points">The stops.</param>
    /// <returns>The walking order.</returns>
    public static RoutePlan Route(IReadOnlyList<RoutePoint> points)
    {
        ArgumentNullException.ThrowIfNull(points);
        if (points.Count == 0)
        {
            return new RoutePlan([], 0);
        }

        var backY = points.Max(p => p.Y);
        var tour = Serpentine(points);
        TwoOpt(tour, backY);
        var steps = new List<RouteStep>(tour.Count);
        var previous = Depot;
        var total = 0.0;
        foreach (var point in tour)
        {
            var distance = Distance(previous, point, backY);
            total += distance;
            steps.Add(new RouteStep(point.Key, steps.Count + 1, distance));
            previous = point;
        }

        return new RoutePlan(steps, total + Distance(previous, Depot, backY));
    }

    /// <summary>Measures a walk that visits the stops in the given order and comes back to the depot.</summary>
    /// <param name="tour">The stops in order.</param>
    /// <param name="backY">The position of the back cross aisle.</param>
    /// <returns>The length in meters.</returns>
    public static double TourLength(IReadOnlyList<RoutePoint> tour, double backY)
    {
        ArgumentNullException.ThrowIfNull(tour);
        var previous = Depot;
        var total = 0.0;
        foreach (var point in tour)
        {
            total += Distance(previous, point, backY);
            previous = point;
        }

        return total + Distance(previous, Depot, backY);
    }

    private static string AisleOf(RouteStop stop) => stop.Zone + "\u0001" + stop.Aisle;

    private static List<RoutePoint> Serpentine(IReadOnlyList<RoutePoint> points)
    {
        var tour = new List<RoutePoint>(points.Count);
        var ascending = true;
        foreach (var aisle in points.GroupBy(p => p.Aisle, StringComparer.Ordinal).OrderBy(g => g.First().X).ThenBy(g => g.Key, NaturalTextComparer.Instance))
        {
            var ordered = aisle.OrderBy(p => p.Y).ThenBy(p => p.Z).ThenBy(p => p.BinCode, NaturalTextComparer.Instance).ThenBy(p => p.Key);
            tour.AddRange(ascending ? ordered : ordered.Reverse());
            ascending = !ascending;
        }

        return tour;
    }

    private static void TwoOpt(List<RoutePoint> tour, double backY)
    {
        for (var pass = 0; tour.Count >= 3 && pass < MaxTwoOptPasses && ImprovePass(tour, backY); pass++)
        {
            // Every pass keeps only reversals that shorten the walk.
        }
    }

    private static bool ImprovePass(List<RoutePoint> tour, double backY)
    {
        var improved = false;
        for (var i = 0; i < tour.Count - 1; i++)
        {
            for (var j = i + 1; j < tour.Count; j++)
            {
                var before = Distance(At(tour, i - 1), tour[i], backY) + Distance(tour[j], At(tour, j + 1), backY);
                var after = Distance(At(tour, i - 1), tour[j], backY) + Distance(tour[i], At(tour, j + 1), backY);
                if (after + Epsilon < before)
                {
                    tour.Reverse(i, j - i + 1);
                    improved = true;
                }
            }
        }

        return improved;
    }

    private static RoutePoint At(List<RoutePoint> tour, int index) => index < 0 || index >= tour.Count ? Depot : tour[index];

    private static double Distance(RoutePoint from, RoutePoint to, double backY)
    {
        var vertical = VerticalWeight * Math.Abs(from.Z - to.Z);
        var sameAisle = from.Aisle.Length > 0 && string.Equals(from.Aisle, to.Aisle, StringComparison.Ordinal);
        var walk = sameAisle
            ? Math.Abs(from.Y - to.Y)
            : Math.Abs(from.X - to.X) + Math.Min(from.Y + to.Y, (2 * backY) - from.Y - to.Y);
        return walk + vertical;
    }
}
