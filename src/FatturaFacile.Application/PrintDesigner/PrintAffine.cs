// <copyright file="PrintAffine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>A 2D affine transform (the SVG matrix a b c d e f): x' = a x + c y + e, y' = b x + d y + f.</summary>
/// <param name="A">The horizontal scale.</param>
/// <param name="B">The vertical skew.</param>
/// <param name="C">The horizontal skew.</param>
/// <param name="D">The vertical scale.</param>
/// <param name="E">The horizontal translation.</param>
/// <param name="F">The vertical translation.</param>
[StructLayout(LayoutKind.Auto)]
internal readonly partial record struct PrintAffine(double A, double B, double C, double D, double E, double F)
{
    /// <summary>Gets the transform that changes nothing.</summary>
    public static PrintAffine Identity { get; } = new(1d, 0d, 0d, 1d, 0d, 0d);

    /// <summary>Gets the mean scale of the transform.</summary>
    public double Scale => Math.Sqrt(Math.Abs((A * D) - (B * C)));

    [GeneratedRegex(@"(?<name>\w+)\s*\((?<args>[^)]*)\)", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Functions { get; }

    /// <summary>Reads an SVG transform list; an unknown function is ignored.</summary>
    /// <param name="text">The attribute value, for example "translate(10 5) scale(2)".</param>
    /// <returns>The transform.</returns>
    public static PrintAffine Parse(string? text)
    {
        var result = Identity;
        if (string.IsNullOrWhiteSpace(text))
        {
            return result;
        }

        foreach (Match match in Functions.Matches(text))
        {
            var values = PrintSvgPath.Numbers(match.Groups["args"].Value);
            result = result.Then(Function(match.Groups["name"].Value, values));
        }

        return result;
    }

    /// <summary>Applies this transform after <paramref name="inner"/> (the inner one is applied to a point first).</summary>
    /// <param name="inner">The transform of the child.</param>
    /// <returns>The combined transform.</returns>
    public PrintAffine Then(PrintAffine inner) => new(
        (A * inner.A) + (C * inner.B),
        (B * inner.A) + (D * inner.B),
        (A * inner.C) + (C * inner.D),
        (B * inner.C) + (D * inner.D),
        (A * inner.E) + (C * inner.F) + E,
        (B * inner.E) + (D * inner.F) + F);

    /// <summary>Gets the transform that undoes this one.</summary>
    /// <returns>The inverse, or <see langword="null"/> when this transform flattens the plane.</returns>
    public PrintAffine? Invert()
    {
        var determinant = (A * D) - (B * C);
        if (Math.Abs(determinant) < 1e-12 || !double.IsFinite(determinant))
        {
            return null;
        }

        var (a, b, c, d) = (D / determinant, -B / determinant, -C / determinant, A / determinant);
        return new PrintAffine(a, b, c, d, -((a * E) + (c * F)), -((b * E) + (d * F)));
    }

    /// <summary>Moves a point.</summary>
    /// <param name="x">The horizontal position.</param>
    /// <param name="y">The vertical position.</param>
    /// <returns>The new position.</returns>
    public (double X, double Y) Apply(double x, double y) => ((A * x) + (C * y) + E, (B * x) + (D * y) + F);

    private static PrintAffine Function(string name, IReadOnlyList<double> values)
    {
        double At(int index, double fallback) => index < values.Count ? values[index] : fallback;
        switch (name.ToLowerInvariant())
        {
            case "matrix" when values.Count >= 6:
                return new PrintAffine(values[0], values[1], values[2], values[3], values[4], values[5]);
            case "translate":
                return new PrintAffine(1d, 0d, 0d, 1d, At(0, 0d), At(1, 0d));
            case "scale":
                return new PrintAffine(At(0, 1d), 0d, 0d, At(1, At(0, 1d)), 0d, 0d);
            case "rotate":
                var angle = At(0, 0d) * Math.PI / 180d;
                var rotation = new PrintAffine(Math.Cos(angle), Math.Sin(angle), -Math.Sin(angle), Math.Cos(angle), 0d, 0d);
                var (cx, cy) = (At(1, 0d), At(2, 0d));
                return new PrintAffine(1d, 0d, 0d, 1d, cx, cy).Then(rotation).Then(new PrintAffine(1d, 0d, 0d, 1d, -cx, -cy));
            case "skewx":
                return new PrintAffine(1d, 0d, Math.Tan(At(0, 0d) * Math.PI / 180d), 1d, 0d, 0d);
            case "skewy":
                return new PrintAffine(1d, Math.Tan(At(0, 0d) * Math.PI / 180d), 0d, 1d, 0d, 0d);
            default:
                return Identity;
        }
    }
}
