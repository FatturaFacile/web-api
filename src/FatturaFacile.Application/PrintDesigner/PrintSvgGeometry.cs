// <copyright file="PrintSvgGeometry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Xml.Linq;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>The lengths of an SVG document and the path data of its shape elements.</summary>
internal static class PrintSvgGeometry
{
    /// <summary>Reads a length in pixels; percentages are not lengths.</summary>
    /// <param name="text">The text, with an optional unit.</param>
    /// <returns>The length, or <see langword="null"/>.</returns>
    public static double? Length(string? text)
    {
        var value = text?.Trim();
        if (string.IsNullOrEmpty(value) || value[^1] == '%')
        {
            return null;
        }

        var (factor, digits) = value switch
        {
            _ when value.EndsWith("px", StringComparison.Ordinal) => (1d, value[..^2]),
            _ when value.EndsWith("pt", StringComparison.Ordinal) => (96d / 72d, value[..^2]),
            _ when value.EndsWith("mm", StringComparison.Ordinal) => (96d / 25.4d, value[..^2]),
            _ when value.EndsWith("cm", StringComparison.Ordinal) => (96d / 2.54d, value[..^2]),
            _ when value.EndsWith("in", StringComparison.Ordinal) => (96d, value[..^2]),
            _ => (1d, value),
        };
        return double.TryParse(digits, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) && double.IsFinite(number) ? number * factor : null;
    }

    /// <summary>Gets the outline of a shape element as path data.</summary>
    /// <param name="element">The element.</param>
    /// <returns>The path data, or <see langword="null"/> for an element that is not a shape or has no size.</returns>
    public static string? PathData(XElement element)
    {
        var name = element.Name.LocalName;
        switch (name)
        {
            case "path":
                return element.Attribute("d")?.Value;
            case "rect":
                return Rectangle(Number(element, "x"), Number(element, "y"), Number(element, "width"), Number(element, "height"), element);
            case "circle":
                return Ellipse(Number(element, "cx"), Number(element, "cy"), Number(element, "r"), Number(element, "r"));
            case "ellipse":
                return Ellipse(Number(element, "cx"), Number(element, "cy"), Number(element, "rx"), Number(element, "ry"));
            case "line":
                return string.Create(CultureInfo.InvariantCulture, $"M{Number(element, "x1")} {Number(element, "y1")}L{Number(element, "x2")} {Number(element, "y2")}");
            case "polyline" or "polygon":
                var points = PrintSvgPath.Numbers(element.Attribute("points")?.Value ?? string.Empty);
                if (points.Count < 4)
                {
                    return null;
                }

                var builder = new StringBuilder();
                for (var index = 0; index + 1 < points.Count; index += 2)
                {
                    _ = builder.Append(CultureInfo.InvariantCulture, $"{(index == 0 ? 'M' : 'L')}{points[index]} {points[index + 1]}");
                }

                return string.Equals(name, "polygon", StringComparison.Ordinal) ? builder.Append('Z').ToString() : builder.ToString();
            default:
                return null;
        }
    }

    private static double Number(XElement element, string name, double fallback = 0d) => Length(element.Attribute(name)?.Value) ?? fallback;

    private static string? Rectangle(double x, double y, double width, double height, XElement element)
    {
        if (width <= 0d || height <= 0d)
        {
            return null;
        }

        var rx = Number(element, "rx", Number(element, "ry"));
        var ry = Number(element, "ry", rx);
        rx = Math.Min(rx, width / 2d);
        ry = Math.Min(ry, height / 2d);
        return rx <= 0d || ry <= 0d
            ? string.Create(CultureInfo.InvariantCulture, $"M{x} {y}H{x + width}V{y + height}H{x}Z")
            : string.Create(
                CultureInfo.InvariantCulture,
                $"M{x + rx} {y}H{x + width - rx}A{rx} {ry} 0 0 1 {x + width} {y + ry}V{y + height - ry}A{rx} {ry} 0 0 1 {x + width - rx} {y + height}H{x + rx}A{rx} {ry} 0 0 1 {x} {y + height - ry}V{y + ry}A{rx} {ry} 0 0 1 {x + rx} {y}Z");
    }

    private static string? Ellipse(double cx, double cy, double rx, double ry) => rx <= 0d || ry <= 0d
        ? null
        : string.Create(CultureInfo.InvariantCulture, $"M{cx + rx} {cy}A{rx} {ry} 0 1 1 {cx - rx} {cy}A{rx} {ry} 0 1 1 {cx + rx} {cy}Z");
}
