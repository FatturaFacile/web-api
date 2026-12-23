// <copyright file="PrintSvgPaintServer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Xml.Linq;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// Turns the value of a fill or stroke property into a shader: a colour, or a linear or radial gradient with its stops, units, transform, spread
/// method and inherited (href) attributes. Patterns are not drawn.
/// </summary>
internal static class PrintSvgPaintServer
{
    private const int MaxReferences = 8;
    private const int RampSize = 512;

    /// <summary>Builds the shader of a paint.</summary>
    /// <param name="paint">The value of the property.</param>
    /// <param name="scene">The drawing.</param>
    /// <param name="matrix">The transform from the user units of the painted element to pixels.</param>
    /// <param name="bounds">The bounding box of the painted element in its user units.</param>
    /// <returns>The shader, or <see langword="null"/> when nothing is painted.</returns>
    public static IPrintSvgShader? Shader(string? paint, PrintSvgScene scene, PrintAffine matrix, (double X, double Y, double Width, double Height) bounds)
    {
        return paint switch
        {
            null => null,
            _ when paint.StartsWith("url(", StringComparison.Ordinal) => Server(paint, scene, matrix, bounds),
            _ => Solid(paint),
        };
    }

    private static PrintSvgGradientShader? Server(string paint, PrintSvgScene scene, PrintAffine matrix, (double X, double Y, double Width, double Height) bounds) =>
        scene.Referenced(paint) is { } server && IsGradient(server.Name.LocalName) ? Gradient(server, scene, matrix, bounds) : null;

    private static PrintSvgSolidShader? Solid(string paint) => PrintSvgColor.Parse(paint) is { } colour ? new PrintSvgSolidShader(colour) : null;

    private static bool IsGradient(string name) =>
        string.Equals(name, "linearGradient", StringComparison.Ordinal) || string.Equals(name, "radialGradient", StringComparison.Ordinal);

    private static List<XElement> Chain(XElement gradient, PrintSvgScene scene)
    {
        var chain = new List<XElement> { gradient };
        while (chain.Count < MaxReferences
            && chain[^1].Attributes().FirstOrDefault(attribute => string.Equals(attribute.Name.LocalName, "href", StringComparison.Ordinal))?.Value is ['#', .. var id]
            && scene.ById(id) is { } next
            && !chain.Contains(next))
        {
            chain.Add(next);
        }

        return chain;
    }

    private static PrintSvgGradientShader? Gradient(XElement element, PrintSvgScene scene, PrintAffine matrix, (double X, double Y, double Width, double Height) bounds)
    {
        var chain = Chain(element, scene);
        string? Attribute(string name) => chain.Select(link => link.Attribute(name)?.Value).FirstOrDefault(value => value is not null);
        var stops = chain.Select(link => Stops(link, scene)).FirstOrDefault(list => list.Count > 0);
        if (stops is null)
        {
            return null;
        }

        var user = string.Equals(Attribute("gradientUnits"), "userSpaceOnUse", StringComparison.Ordinal);
        var transform = matrix;
        if (!user)
        {
            if (bounds.Width <= 0d || bounds.Height <= 0d)
            {
                return null;
            }

            transform = transform.Then(new PrintAffine(bounds.Width, 0d, 0d, bounds.Height, bounds.X, bounds.Y));
        }

        transform = transform.Then(PrintAffine.Parse(Attribute("gradientTransform")));
        if (transform.Invert() is not { } inverse)
        {
            return null;
        }

        var (width, height) = user ? (scene.ViewWidth, scene.ViewHeight) : (1d, 1d);
        double Value(string name, double fallback, double whole) => Coordinate(Attribute(name), whole) ?? (fallback * whole);
        double[] geometry;
        if (string.Equals(element.Name.LocalName, "linearGradient", StringComparison.Ordinal))
        {
            geometry = [Value("x1", 0d, width), Value("y1", 0d, height), Value("x2", 1d, width), Value("y2", 0d, height)];
        }
        else
        {
            var (cx, cy, radius) = (Value("cx", 0.5d, width), Value("cy", 0.5d, height), Value("r", 0.5d, width));
            var (fx, fy) = (Coordinate(Attribute("fx"), width) ?? cx, Coordinate(Attribute("fy"), height) ?? cy);

            // A focal point outside of the circle is moved onto it.
            var distance = Math.Sqrt(((fx - cx) * (fx - cx)) + ((fy - cy) * (fy - cy)));
            if (distance > radius * 0.999d && distance > 0d)
            {
                var factor = radius * 0.999d / distance;
                (fx, fy) = (cx + ((fx - cx) * factor), cy + ((fy - cy) * factor));
            }

            geometry = [cx, cy, radius, fx, fy];
        }

        return new PrintSvgGradientShader(inverse, geometry, Ramp(stops), Attribute("spreadMethod") ?? "pad");
    }

    private static double? Coordinate(string? text, double whole)
    {
        var value = text?.Trim();
        return value is [.. var number, '%']
            ? PrintSvgGeometry.Length(number) / 100d * whole
            : PrintSvgGeometry.Length(value);
    }

    private static List<(double Offset, float R, float G, float B, float A)> Stops(XElement gradient, PrintSvgScene scene)
    {
        var stops = new List<(double Offset, float R, float G, float B, float A)>();
        var last = 0d;
        foreach (var stop in gradient.Elements().Where(child => string.Equals(child.Name.LocalName, "stop", StringComparison.Ordinal)))
        {
            var properties = scene.StyleSheet.Properties(stop);
            last = Math.Clamp(Math.Max(last, Coordinate(properties.GetValueOrDefault("offset"), 1d) ?? 0d), 0d, 1d);
            var (r, g, b) = PrintSvgColor.Parse(properties.GetValueOrDefault("stop-color")) ?? (0, 0, 0);
            var opacity = double.TryParse(properties.GetValueOrDefault("stop-opacity"), NumberStyles.Float, CultureInfo.InvariantCulture, out var alpha)
                ? Math.Clamp(alpha, 0d, 1d)
                : 1d;
            stops.Add((last, r / 255f, g / 255f, b / 255f, (float)opacity));
        }

        return stops;
    }

    private static (float R, float G, float B, float A)[] Ramp(List<(double Offset, float R, float G, float B, float A)> stops)
    {
        var ramp = new (float R, float G, float B, float A)[RampSize];
        var next = 0;
        for (var index = 0; index < RampSize; index++)
        {
            var offset = index / (double)(RampSize - 1);
            while (next < stops.Count && stops[next].Offset <= offset)
            {
                next++;
            }

            var (start, red, green, blue, alpha) = stops[Math.Max(0, next - 1)];
            var (end, toRed, toGreen, toBlue, toAlpha) = stops[Math.Min(stops.Count - 1, next)];
            var share = end > start ? (float)Math.Clamp((offset - start) / (end - start), 0d, 1d) : 0f;
            ramp[index] = (red + ((toRed - red) * share), green + ((toGreen - green) * share), blue + ((toBlue - blue) * share), alpha + ((toAlpha - alpha) * share));
        }

        // The end takes the last colour, also when several stops share the offset 1.
        ramp[^1] = (stops[^1].R, stops[^1].G, stops[^1].B, stops[^1].A);
        return ramp;
    }
}
