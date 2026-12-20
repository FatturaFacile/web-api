// <copyright file="PrintSvgRasterizer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Frozen;
using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// Draws an SVG logo to a bitmap: rect, circle, ellipse, line, polyline, polygon and path shapes with solid fill and stroke (gradients use their first
/// stop), groups, transforms, opacity and the viewBox. Text, images, clipping, masks, filters, patterns, CSS style sheets and dashes are not drawn. The
/// document is read without DTDs or external resources.
/// </summary>
internal static class PrintSvgRasterizer
{
    private const int LongSide = 1000;
    private const int MaxDepth = 32;
    private const int MaxElements = 20_000;
    private const int PrefixLength = 2048;

    private static readonly FrozenSet<string> Skipped = FrozenSet.ToFrozenSet<string>(
    [
        "defs", "clipPath", "mask", "symbol", "marker", "pattern", "style", "title", "desc", "metadata", "linearGradient", "radialGradient", "filter", "text", "image",
        "use", "foreignObject", "script", "switch",
    ],
    StringComparer.Ordinal);

    /// <summary>Gets a value indicating whether the bytes look like an SVG document.</summary>
    /// <param name="content">The bytes of the file.</param>
    /// <returns><see langword="true"/> when the first characters are markup that contains an svg element.</returns>
    public static bool Matches(ReadOnlySpan<byte> content)
    {
        var prefix = Encoding.UTF8.GetString(content[..Math.Min(content.Length, PrefixLength)]).TrimStart('\uFEFF', ' ', '\t', '\r', '\n');
        return prefix.Length > 0 && prefix[0] == '<' && prefix.Contains("<svg", StringComparison.Ordinal);
    }

    /// <summary>Draws an SVG document.</summary>
    /// <param name="content">The bytes of the file.</param>
    /// <returns>The bitmap with its alpha channel, or <see langword="null"/> when the document is not well formed or has no size.</returns>
    public static PrintDecodedImage? Rasterize(ReadOnlySpan<byte> content)
    {
        XElement? root;
        try
        {
            using var stream = new MemoryStream(content.ToArray());
            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = 4_000_000 };
            using var reader = XmlReader.Create(stream, settings);
            root = XDocument.Load(reader).Root;
        }
        catch (XmlException)
        {
            return null;
        }

        if (root is null || !string.Equals(root.Name.LocalName, "svg", StringComparison.Ordinal) || Layout(root) is not { } layout)
        {
            return null;
        }

        var scene = new Scene(layout.Width, layout.Height, root);
        Draw(root, layout.Root, Style.Default, scene, 0);
        return scene.Canvas.ToImage();
    }

    private static Sheet? Layout(XElement root)
    {
        var viewBox = PrintSvgPath.Numbers(root.Attribute("viewBox")?.Value ?? string.Empty);
        var declaredWidth = Length(root.Attribute("width")?.Value);
        var declaredHeight = Length(root.Attribute("height")?.Value);
        var box = Box(viewBox, declaredWidth, declaredHeight);
        if (box is not { } vb)
        {
            return null;
        }

        var ratio = declaredWidth is > 0d && declaredHeight is > 0d ? declaredWidth.Value / declaredHeight.Value : vb.Width / vb.Height;
        var width = ratio >= 1d ? LongSide : Math.Max(1, (int)Math.Round(LongSide * ratio, MidpointRounding.AwayFromZero));
        var height = ratio >= 1d ? Math.Max(1, (int)Math.Round(LongSide / ratio, MidpointRounding.AwayFromZero)) : LongSide;
        var scale = Math.Min(width / vb.Width, height / vb.Height);
        var matrix = new PrintAffine(scale, 0d, 0d, scale, ((width - (vb.Width * scale)) / 2d) - (vb.X * scale), ((height - (vb.Height * scale)) / 2d) - (vb.Y * scale));
        return new Sheet(width, height, matrix);
    }

    private static (double X, double Y, double Width, double Height)? Box(List<double> viewBox, double? width, double? height) =>
        viewBox.Count == 4 && viewBox[2] > 0d && viewBox[3] > 0d
            ? (viewBox[0], viewBox[1], viewBox[2], viewBox[3])
            : Declared(width, height);

    private static (double X, double Y, double Width, double Height)? Declared(double? width, double? height) =>
        width is > 0d && height is > 0d ? (0d, 0d, width.Value, height.Value) : null;

    private static double? Length(string? text)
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

    private static double Number(XElement element, string name, double fallback = 0d) => Length(element.Attribute(name)?.Value) ?? fallback;

    private static void Draw(XElement element, PrintAffine parent, Style inherited, Scene scene, int depth)
    {
        if (depth > MaxDepth || ++scene.Elements > MaxElements || Skipped.Contains(element.Name.LocalName))
        {
            return;
        }

        var style = inherited.Apply(element, scene);
        var matrix = parent.Then(PrintAffine.Parse(element.Attribute("transform")?.Value));
        if (style.Hidden)
        {
            return;
        }

        if (Geometry(element) is { } data)
        {
            Render(PrintSvgPath.Parse(data, matrix.Scale), matrix, style, scene);
        }

        foreach (var child in element.Elements())
        {
            Draw(child, matrix, style, scene, depth + 1);
        }
    }

    private static string? Geometry(XElement element)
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

    private static void Render(List<PrintSvgSubpath> subpaths, PrintAffine matrix, Style style, Scene scene)
    {
        var device = subpaths.ConvertAll(subpath => (Points: subpath.Points.ConvertAll(point => matrix.Apply(point.X, point.Y)), subpath.Closed));
        if (style.Fill is { } fill)
        {
            scene.Canvas.Fill([.. device.Where(subpath => subpath.Points.Count >= 3).Select(subpath => subpath.Points)], style.EvenOdd, fill, style.Opacity * style.FillOpacity);
        }

        if (style.Stroke is { } stroke && style.StrokeWidth > 0d)
        {
            var width = Math.Max(style.StrokeWidth * matrix.Scale, 0.5d);
            scene.Canvas.Fill(Outline(device, width), evenOdd: false, stroke, style.Opacity * style.StrokeOpacity);
        }
    }

    private static List<List<(double X, double Y)>> Outline(List<(List<(double X, double Y)> Points, bool Closed)> subpaths, double width)
    {
        var polygons = new List<List<(double X, double Y)>>();
        var half = width / 2d;
        foreach (var (points, closed) in subpaths)
        {
            var count = closed ? points.Count : points.Count - 1;
            for (var index = 0; index < count; index++)
            {
                var (x0, y0) = points[index];
                var (x1, y1) = points[(index + 1) % points.Count];
                var length = Math.Sqrt(((x1 - x0) * (x1 - x0)) + ((y1 - y0) * (y1 - y0)));
                if (length > 0d)
                {
                    var (nx, ny) = (-(y1 - y0) / length * half, (x1 - x0) / length * half);
                    polygons.Add(Positive([(x0 + nx, y0 + ny), (x1 + nx, y1 + ny), (x1 - nx, y1 - ny), (x0 - nx, y0 - ny)]));
                }
            }

            foreach (var (x, y) in points)
            {
                polygons.Add(Positive([.. Enumerable.Range(0, 12).Select(step => (x + (half * Math.Cos(step * Math.PI / 6d)), y + (half * Math.Sin(step * Math.PI / 6d))))]));
            }
        }

        return polygons;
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

    private sealed class Scene(int width, int height, XElement root)
    {
        public PrintSvgCanvas Canvas { get; } = new(width, height);

        public int Elements { get; set; }

        public XElement Root { get; } = root;
    }

    private sealed record Sheet(int Width, int Height, PrintAffine Root);

    /// <summary>The paint properties that an element inherits.</summary>
    /// <param name="Fill">The fill colour, or <see langword="null"/> for none.</param>
    /// <param name="Stroke">The stroke colour, or <see langword="null"/> for none.</param>
    /// <param name="StrokeWidth">The stroke width in user units.</param>
    /// <param name="FillOpacity">The opacity of the fill.</param>
    /// <param name="StrokeOpacity">The opacity of the stroke.</param>
    /// <param name="Opacity">The opacity of the element and its ancestors.</param>
    /// <param name="EvenOdd">Whether the fill uses the even-odd rule.</param>
    /// <param name="Hidden">Whether the element is not displayed.</param>
    private sealed record Style(
        (int R, int G, int B)? Fill,
        (int R, int G, int B)? Stroke,
        double StrokeWidth,
        double FillOpacity,
        double StrokeOpacity,
        double Opacity,
        bool EvenOdd,
        bool Hidden)
    {
        public static Style Default { get; } = new(Fill: (0, 0, 0), Stroke: null, StrokeWidth: 1d, FillOpacity: 1d, StrokeOpacity: 1d, Opacity: 1d, EvenOdd: false, Hidden: false);

        public Style Apply(XElement element, Scene scene)
        {
            var properties = Properties(element);
            var style = this;
            if (properties.TryGetValue("fill", out var fill))
            {
                style = style with { Fill = PaintOf(fill, scene, style.Fill) };
            }

            if (properties.TryGetValue("stroke", out var stroke))
            {
                style = style with { Stroke = PaintOf(stroke, scene, style.Stroke) };
            }

            return style with
            {
                StrokeWidth = NumberOf(properties, "stroke-width", style.StrokeWidth),
                FillOpacity = OpacityOf(properties, "fill-opacity", style.FillOpacity),
                StrokeOpacity = OpacityOf(properties, "stroke-opacity", style.StrokeOpacity),
                Opacity = style.Opacity * OpacityOf(properties, "opacity", 1d),
                EvenOdd = properties.TryGetValue("fill-rule", out var rule) ? string.Equals(rule, "evenodd", StringComparison.OrdinalIgnoreCase) : style.EvenOdd,
                Hidden = style.Hidden || Is(properties, "display", "none") || Is(properties, "visibility", "hidden"),
            };
        }

        private static Dictionary<string, string> Properties(XElement element)
        {
            var properties = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var attribute in element.Attributes().Where(attribute => !attribute.IsNamespaceDeclaration))
            {
                properties[attribute.Name.LocalName] = attribute.Value.Trim();
            }

            foreach (var declaration in (element.Attribute("style")?.Value ?? string.Empty).Split(';', StringSplitOptions.RemoveEmptyEntries))
            {
                var colon = declaration.IndexOf(':', StringComparison.Ordinal);
                if (colon > 0)
                {
                    properties[declaration[..colon].Trim()] = declaration[(colon + 1)..].Trim();
                }
            }

            return properties;
        }

        private static bool Is(Dictionary<string, string> properties, string name, string expected) =>
            properties.TryGetValue(name, out var value) && string.Equals(value, expected, StringComparison.OrdinalIgnoreCase);

        private static double NumberOf(Dictionary<string, string> properties, string name, double fallback) =>
            properties.TryGetValue(name, out var text) && PrintSvgRasterizer.Length(text) is { } value && value >= 0d ? value : fallback;

        private static double OpacityOf(Dictionary<string, string> properties, string name, double fallback) =>
            properties.TryGetValue(name, out var text) && double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ? Math.Clamp(value, 0d, 1d) : fallback;

        private static (int R, int G, int B)? PaintOf(string value, Scene scene, (int R, int G, int B)? inherited) => value switch
        {
            "inherit" => inherited,
            _ when value.StartsWith("url(", StringComparison.Ordinal) => Gradient(value, scene),
            _ => PrintSvgColor.Parse(value),
        };

        private static (int R, int G, int B)? Gradient(string reference, Scene scene)
        {
            var start = reference.IndexOf('#', StringComparison.Ordinal);
            var end = reference.IndexOf(')', StringComparison.Ordinal);
            if (start < 0 || end <= start)
            {
                return null;
            }

            var id = reference[(start + 1)..end].Trim('\'', '"', ' ');
            var gradient = scene.Root.Descendants().FirstOrDefault(candidate => string.Equals(candidate.Attribute("id")?.Value, id, StringComparison.Ordinal));
            var stop = gradient?.Elements().FirstOrDefault(child => string.Equals(child.Name.LocalName, "stop", StringComparison.Ordinal));
            if (stop is null)
            {
                return null;
            }

            var colour = stop.Attribute("stop-color")?.Value;
            if (colour is null && (stop.Attribute("style")?.Value ?? string.Empty).Split(';').FirstOrDefault(part => part.TrimStart().StartsWith("stop-color", StringComparison.Ordinal)) is { } declaration)
            {
                colour = declaration[(declaration.IndexOf(':', StringComparison.Ordinal) + 1)..];
            }

            return PrintSvgColor.Parse(colour) ?? (0, 0, 0);
        }
    }
}
