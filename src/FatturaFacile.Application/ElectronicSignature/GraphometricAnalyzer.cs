// <copyright file="GraphometricAnalyzer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Measures a capture of the pen: duration, length of the path, speed, acceleration, pressure and tilt.</summary>
public static class GraphometricAnalyzer
{
    private const int Digits = 4;

    /// <summary>Computes the measures that characterise the writing.</summary>
    /// <param name="points">The samples in the order they were taken.</param>
    /// <returns>The measures.</returns>
    public static GraphometricFeaturesDto Features(IReadOnlyList<GraphometricPoint> points)
    {
        ArgumentNullException.ThrowIfNull(points);
        var strokes = new HashSet<int>();
        var tally = new Tally();
        GraphometricPoint? previous = null;
        double? previousSpeed = null;
        foreach (var point in points)
        {
            _ = strokes.Add(point.Stroke ?? 0);
            var force = point.Pressure ?? 0;
            tally.Pressure += force;
            tally.PeakPressure = Math.Max(tally.PeakPressure, force);
            if (point.TiltX is { } tiltX && point.TiltY is { } tiltY)
            {
                tally.Tilt += Math.Sqrt((tiltX * tiltX) + (tiltY * tiltY));
                tally.TiltCount++;
            }

            previousSpeed = previous is not null && (previous.Stroke ?? 0) == (point.Stroke ?? 0)
                ? Move(tally, previous, point, previousSpeed)
                : null;
            previous = point;
        }

        var count = points.Count;
        var times = points.Select(p => p.T ?? 0).ToList();
        return new GraphometricFeaturesDto
        {
            Points = count,
            Strokes = strokes.Count,
            DurationMs = count == 0 ? 0 : (int)Math.Round(times.Max() - times.Min(), MidpointRounding.AwayFromZero),
            PathLength = Round(tally.Length, 2),
            AverageSpeed = tally.SpeedCount == 0 ? 0 : Round(tally.SpeedSum / tally.SpeedCount, Digits),
            PeakSpeed = Round(tally.PeakSpeed, Digits),
            AverageAcceleration = tally.AccelerationCount == 0 ? 0 : Round(tally.AccelerationSum / tally.AccelerationCount, Digits),
            AveragePressure = count == 0 ? 0 : Round(tally.Pressure / count, Digits),
            PeakPressure = Round(tally.PeakPressure, Digits),
            AverageTilt = tally.TiltCount == 0 ? 0 : Round(tally.Tilt / tally.TiltCount, Digits),
        };
    }

    /// <summary>Lists the measures with the names the audit trail uses.</summary>
    /// <param name="features">The measures.</param>
    /// <returns>The measures by name.</returns>
    public static IReadOnlyDictionary<string, object?> ToMetadata(GraphometricFeaturesDto features)
    {
        ArgumentNullException.ThrowIfNull(features);
        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["points"] = features.Points,
            ["strokes"] = features.Strokes,
            ["duration_ms"] = features.DurationMs,
            ["path_length"] = features.PathLength,
            ["average_speed"] = features.AverageSpeed,
            ["peak_speed"] = features.PeakSpeed,
            ["average_acceleration"] = features.AverageAcceleration,
            ["average_pressure"] = features.AveragePressure,
            ["peak_pressure"] = features.PeakPressure,
            ["average_tilt"] = features.AverageTilt,
        };
    }

    private static double Round(double value, int digits) => Math.Round(value, digits, MidpointRounding.AwayFromZero);

    private static double? Move(Tally tally, GraphometricPoint previous, GraphometricPoint point, double? previousSpeed)
    {
        var dt = (point.T ?? 0) - (previous.T ?? 0);
        var dx = (point.X ?? 0) - (previous.X ?? 0);
        var dy = (point.Y ?? 0) - (previous.Y ?? 0);
        var distance = Math.Sqrt((dx * dx) + (dy * dy));
        tally.Length += distance;
        if (dt <= 0)
        {
            return previousSpeed;
        }

        var speed = distance / dt;
        tally.SpeedSum += speed;
        tally.SpeedCount++;
        tally.PeakSpeed = Math.Max(tally.PeakSpeed, speed);
        if (previousSpeed is { } before)
        {
            tally.AccelerationSum += Math.Abs(speed - before) / dt;
            tally.AccelerationCount++;
        }

        return speed;
    }

    private sealed class Tally
    {
        public double Length { get; set; }

        public double PeakSpeed { get; set; }

        public double SpeedSum { get; set; }

        public int SpeedCount { get; set; }

        public double AccelerationSum { get; set; }

        public int AccelerationCount { get; set; }

        public double Pressure { get; set; }

        public double PeakPressure { get; set; }

        public double Tilt { get; set; }

        public int TiltCount { get; set; }
    }
}
