// <copyright file="PrintSvgStroke.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Turns polylines into the polygons of their stroke, solid or dashed, with round joins.</summary>
internal static class PrintSvgStroke
{
    private const int MaxDashes = 4000;
    private const int CircleSides = 12;

    /// <summary>Gets the polygons of the stroke of some lines; all of them turn the same way, so they are filled with the non-zero rule.</summary>
    /// <param name="subpaths">The lines in pixels.</param>
    /// <param name="width">The stroke width in pixels.</param>
    /// <param name="dashes">The lengths of dashes and gaps in pixels; empty for a solid line.</param>
    /// <param name="offset">The distance into the pattern at which a line starts, in pixels.</param>
    /// <param name="roundCaps">Whether the ends of dashes are rounded; a solid line always has round ends.</param>
    /// <returns>The polygons.</returns>
    public static List<List<(double X, double Y)>> Outline(
        IReadOnlyList<(List<(double X, double Y)> Points, bool Closed)> subpaths,
        double width,
        IReadOnlyList<double> dashes,
        double offset,
        bool roundCaps)
    {
        var polygons = new List<List<(double X, double Y)>>();
        var half = width / 2d;
        var pattern = dashes.Count % 2 == 0 ? dashes : [.. dashes, .. dashes];
        var total = pattern.Sum();
        var budget = MaxDashes;
        foreach (var (points, closed) in subpaths)
        {
            var line = closed && points.Count > 1 ? [.. points, points[0]] : points;
            if (total > 0d && Length(line) / total * pattern.Count < budget)
            {
                foreach (var dash in Split(line, pattern, offset))
                {
                    budget--;
                    Add(polygons, dash, half, roundCaps);
                }
            }
            else
            {
                Add(polygons, line, half, roundEnds: true);
            }
        }

        return polygons;
    }

    private static double Distance((double X, double Y) from, (double X, double Y) to) =>
        Math.Sqrt(((to.X - from.X) * (to.X - from.X)) + ((to.Y - from.Y) * (to.Y - from.Y)));

    private static double Length(List<(double X, double Y)> line)
    {
        var length = 0d;
        for (var index = 1; index < line.Count; index++)
        {
            length += Distance(line[index - 1], line[index]);
        }

        return length;
    }

    private static List<List<(double X, double Y)>> Split(List<(double X, double Y)> line, IReadOnlyList<double> pattern, double offset)
    {
        var dashes = new List<List<(double X, double Y)>>();
        var total = pattern.Sum();
        var into = ((offset % total) + total) % total;
        var entry = 0;
        while (into >= pattern[entry] && into > 0d)
        {
            into -= pattern[entry];
            entry = (entry + 1) % pattern.Count;
        }

        var remaining = pattern[entry] - into;
        var dash = entry % 2 == 0 && line.Count > 0 ? new List<(double X, double Y)> { line[0] } : null;
        for (var index = 1; index < line.Count; index++)
        {
            var (from, to) = (line[index - 1], line[index]);
            var length = Distance(from, to);
            var done = 0d;
            while (length - done > remaining)
            {
                done += remaining;
                var point = (from.X + ((to.X - from.X) * done / length), from.Y + ((to.Y - from.Y) * done / length));
                if (dash is null)
                {
                    dash = [point];
                }
                else
                {
                    dash.Add(point);
                    dashes.Add(dash);
                    dash = null;
                }

                entry = (entry + 1) % pattern.Count;
                remaining = pattern[entry];
                if (entry % 2 == 0 && dash is null)
                {
                    dash = [point];
                }
            }

            remaining -= length - done;
            dash?.Add(to);
        }

        if (dash is { Count: > 1 })
        {
            dashes.Add(dash);
        }

        return dashes;
    }

    private static void Add(List<List<(double X, double Y)>> polygons, List<(double X, double Y)> line, double half, bool roundEnds)
    {
        for (var index = 1; index < line.Count; index++)
        {
            var (x0, y0) = line[index - 1];
            var (x1, y1) = line[index];
            var length = Distance(line[index - 1], line[index]);
            if (length > 0d)
            {
                var (nx, ny) = (-(y1 - y0) / length * half, (x1 - x0) / length * half);
                polygons.Add(Positive([(x0 + nx, y0 + ny), (x1 + nx, y1 + ny), (x1 - nx, y1 - ny), (x0 - nx, y0 - ny)]));
            }
        }

        var first = roundEnds ? 0 : 1;
        for (var index = first; index < line.Count - first; index++)
        {
            var (x, y) = line[index];
            polygons.Add(Positive([.. Enumerable.Range(0, CircleSides).Select(step => (x + (half * Math.Cos(step * Math.Tau / CircleSides)), y + (half * Math.Sin(step * Math.Tau / CircleSides))))]));
        }
    }

    private static List<(double X, double Y)> Positive(List<(double X, double Y)> polygon)
    {
        var area = 0d;
        for (var index = 0; index < polygon.Count; index++)
        {
            var (x0, y0) = polygon[index];
            var (x1, y1) = polygon[(index + 1) % polygon.Count];
            area += (x0 * y1) - (x1 * y0);
        }

        if (area < 0d)
        {
            polygon.Reverse();
        }

        return polygon;
    }
}
