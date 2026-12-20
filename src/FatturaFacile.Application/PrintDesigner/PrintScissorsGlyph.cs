// <copyright file="PrintScissorsGlyph.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// The geometry of the scissors drawn on the perforation line of the Swiss payment part: two crossing blades and two finger rings. The glyph is built
/// from lines and circles because the standard PDF font has no scissors character; every output format draws the same shapes.
/// </summary>
internal static class PrintScissorsGlyph
{
    private const double RingShare = 0.11d;
    private const string Up = "up";

    /// <summary>Gets the blades of the glyph in the box of a <see cref="PrintPrimitiveKind.Scissors"/> primitive.</summary>
    /// <param name="primitive">The scissors primitive.</param>
    /// <returns>The two blades as lines, in millimetres on the sheet.</returns>
    public static IReadOnlyList<(double X0, double Y0, double X1, double Y1)> Blades(PrintPrimitive primitive)
    {
        ArgumentNullException.ThrowIfNull(primitive);
        var (firstX, firstY) = Map(primitive, 0.2d, 0.2d);
        var (firstEndX, firstEndY) = Map(primitive, 1d, 0.8d);
        var (secondX, secondY) = Map(primitive, 0.2d, 0.8d);
        var (secondEndX, secondEndY) = Map(primitive, 1d, 0.2d);
        return [(firstX, firstY, firstEndX, firstEndY), (secondX, secondY, secondEndX, secondEndY)];
    }

    /// <summary>Gets the finger rings of the glyph.</summary>
    /// <param name="primitive">The scissors primitive.</param>
    /// <returns>The two rings as centre and radius, in millimetres on the sheet.</returns>
    public static IReadOnlyList<(double X, double Y, double Radius)> Rings(PrintPrimitive primitive)
    {
        ArgumentNullException.ThrowIfNull(primitive);
        var radius = RingShare * Math.Max(primitive.Width, primitive.Height);
        var (topX, topY) = Map(primitive, 0.12d, 0.2d);
        var (bottomX, bottomY) = Map(primitive, 0.12d, 0.8d);
        return [(topX, topY, radius), (bottomX, bottomY, radius)];
    }

    private static (double X, double Y) Map(PrintPrimitive primitive, double u, double v) =>
        string.Equals(primitive.Text, Up, StringComparison.Ordinal)
            ? (primitive.X + (v * primitive.Width), primitive.Y + ((1d - u) * primitive.Height))
            : (primitive.X + (u * primitive.Width), primitive.Y + (v * primitive.Height));
}
