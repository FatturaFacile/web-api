// <copyright file="PrintSvgGradientShader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>A linear or radial gradient.</summary>
/// <param name="toGradient">The transform from pixels to the coordinates of the gradient.</param>
/// <param name="geometry">x1 y1 x2 y2 of a linear gradient, or cx cy r fx fy of a radial one.</param>
/// <param name="ramp">The colours from offset 0 to offset 1.</param>
/// <param name="spread">What happens outside of 0 to 1: pad, reflect or repeat.</param>
internal sealed class PrintSvgGradientShader(PrintAffine toGradient, double[] geometry, (float R, float G, float B, float A)[] ramp, string spread) : IPrintSvgShader
{
    private const double Epsilon = 1e-9;

    /// <inheritdoc/>
    public (float R, float G, float B, float A) At(double x, double y)
    {
        var (u, v) = toGradient.Apply(x, y);
        var offset = geometry.Length == 4 ? Linear(u, v) : Radial(u, v);
        offset = spread switch
        {
            "repeat" => offset - Math.Floor(offset),
            "reflect" => 1d - Math.Abs(offset - (2d * Math.Floor(offset / 2d)) - 1d),
            _ => offset,
        };
        return ramp[(int)Math.Round(Math.Clamp(double.IsFinite(offset) ? offset : 0d, 0d, 1d) * (ramp.Length - 1), MidpointRounding.AwayFromZero)];
    }

    private double Linear(double u, double v)
    {
        var (dx, dy) = (geometry[2] - geometry[0], geometry[3] - geometry[1]);
        var length = (dx * dx) + (dy * dy);
        return length < Epsilon ? 1d : (((u - geometry[0]) * dx) + ((v - geometry[1]) * dy)) / length;
    }

    private double Radial(double u, double v)
    {
        var (cx, cy, radius, fx, fy) = (geometry[0], geometry[1], geometry[2], geometry[3], geometry[4]);
        var (dx, dy) = (u - fx, v - fy);
        var (gx, gy) = (fx - cx, fy - cy);
        var square = (dx * dx) + (dy * dy);
        if (square < Epsilon || radius < Epsilon)
        {
            return radius < Epsilon ? 1d : 0d;
        }

        // The point is at the fraction 1 / k of the way from the focal point to the circle, k solving |g + k d| = r.
        var dot = (gx * dx) + (gy * dy);
        var root = Math.Sqrt(Math.Max(0d, (dot * dot) - (square * ((gx * gx) + (gy * gy) - (radius * radius)))));
        var k = (root - dot) / square;
        return k < Epsilon ? 1d : 1d / k;
    }
}
