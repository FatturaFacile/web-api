// <copyright file="PrintSvgRasterizer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Frozen;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// Draws an SVG logo to a bitmap: rect, circle, ellipse, line, polyline, polygon and path shapes and text, with solid or gradient fill and stroke,
/// dashes, groups, transforms, opacity, clip paths, masks, style sheets and the viewBox. Text uses a built-in single-stroke font, not the requested
/// typeface. Images, use references, markers, filters and patterns are not drawn. The document is read without DTDs or external resources.
/// </summary>
internal static class PrintSvgRasterizer
{
    private const int LongSide = 1000;
    private const int MaxDepth = 32;
    private const int MaxElements = 20_000;
    private const int MaxMasks = 32;
    private const int PrefixLength = 2048;
    private const double RegularWeight = 0.08d;
    private const double BoldWeight = 0.14d;

    private static readonly FrozenSet<string> Skipped = FrozenSet.ToFrozenSet<string>(
    [
        "defs", "clipPath", "mask", "symbol", "marker", "pattern", "style", "title", "desc", "metadata", "linearGradient", "radialGradient", "filter", "image",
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
            root = XDocument.Load(reader, LoadOptions.PreserveWhitespace).Root;
        }
        catch (XmlException)
        {
            return null;
        }

        if (root is null || !string.Equals(root.Name.LocalName, "svg", StringComparison.Ordinal) || Layout(root) is not { } layout)
        {
            return null;
        }

        var scene = new PrintSvgScene(root, layout.Width, layout.Height, layout.ViewWidth, layout.ViewHeight);
        Draw(root, layout.Root, PrintSvgStyle.Default, scene, 0, clipping: false);
        return scene.Canvas.ToImage();
    }

    private static Sheet? Layout(XElement root)
    {
        var viewBox = PrintSvgPath.Numbers(root.Attribute("viewBox")?.Value ?? string.Empty);
        var declaredWidth = PrintSvgGeometry.Length(root.Attribute("width")?.Value);
        var declaredHeight = PrintSvgGeometry.Length(root.Attribute("height")?.Value);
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
        return new Sheet(width, height, vb.Width, vb.Height, matrix);
    }

    private static (double X, double Y, double Width, double Height)? Box(List<double> viewBox, double? width, double? height) =>
        viewBox.Count == 4 && viewBox[2] > 0d && viewBox[3] > 0d
            ? (viewBox[0], viewBox[1], viewBox[2], viewBox[3])
            : Declared(width, height);

    private static (double X, double Y, double Width, double Height)? Declared(double? width, double? height) =>
        width is > 0d && height is > 0d ? (0d, 0d, width.Value, height.Value) : null;

    /// <summary>Draws an element and its children; inside a clip path only the areas of the shapes count.</summary>
    /// <param name="element">The element.</param>
    /// <param name="parent">The transform of the parent.</param>
    /// <param name="inherited">The style of the parent.</param>
    /// <param name="scene">The drawing.</param>
    /// <param name="depth">The nesting depth.</param>
    /// <param name="clipping">Whether the content of a clip path is drawn.</param>
    private static void Draw(XElement element, PrintAffine parent, PrintSvgStyle inherited, PrintSvgScene scene, int depth, bool clipping)
    {
        if (depth > MaxDepth || ++scene.Elements > MaxElements || Skipped.Contains(element.Name.LocalName))
        {
            return;
        }

        var properties = scene.StyleSheet.Properties(element);
        var style = inherited.Apply(properties);
        var matrix = parent.Then(PrintAffine.Parse(element.Attribute("transform")?.Value));
        if (style.Hidden)
        {
            return;
        }

        var outer = scene.Canvas.Mask;
        Restrict(element, properties, matrix, style, scene, depth);
        if (string.Equals(element.Name.LocalName, "text", StringComparison.Ordinal))
        {
            Text(element, matrix, style, scene, clipping);
        }
        else
        {
            if (PrintSvgGeometry.PathData(element) is { } data)
            {
                Shape(PrintSvgPath.Parse(data, matrix.Scale), matrix, style, scene, clipping);
            }

            foreach (var child in element.Elements())
            {
                Draw(child, matrix, style, scene, depth + 1, clipping);
            }
        }

        scene.Canvas.Mask = outer;
    }

    private static void Shape(List<PrintSvgSubpath> subpaths, PrintAffine matrix, PrintSvgStyle style, PrintSvgScene scene, bool clipping)
    {
        var device = subpaths.ConvertAll(subpath => (Points: subpath.Points.ConvertAll(point => matrix.Apply(point.X, point.Y)), subpath.Closed));
        List<List<(double X, double Y)>> Area() => [.. device.Where(subpath => subpath.Points.Count >= 3).Select(subpath => subpath.Points)];
        if (clipping)
        {
            scene.Canvas.Fill(Area(), style.ClipEvenOdd, new PrintSvgSolidShader((255, 255, 255)), 1d);
            return;
        }

        var bounds = Bounds(subpaths.SelectMany(subpath => subpath.Points));
        if (PrintSvgPaintServer.Shader(style.Fill, scene, matrix, bounds) is { } fill)
        {
            scene.Canvas.Fill(Area(), style.EvenOdd, fill, style.Opacity * style.FillOpacity);
        }

        if (style.StrokeWidth > 0d && PrintSvgPaintServer.Shader(style.Stroke, scene, matrix, bounds) is { } stroke)
        {
            var width = Math.Max(style.StrokeWidth * matrix.Scale, 0.5d);
            var dashes = style.Dashes.Select(length => length * matrix.Scale).ToList();
            var outline = PrintSvgStroke.Outline(device, width, dashes, style.DashOffset * matrix.Scale, style.RoundCaps);
            scene.Canvas.Fill(outline, evenOdd: false, stroke, style.Opacity * style.StrokeOpacity);
        }
    }

    private static void Text(XElement element, PrintAffine matrix, PrintSvgStyle style, PrintSvgScene scene, bool clipping)
    {
        var runs = PrintSvgText.Layout(element, style, scene.StyleSheet);
        var bounds = Bounds(runs.SelectMany(run => run.Lines).SelectMany(line => line));
        foreach (var run in runs)
        {
            // The strokes of the font are painted with the fill of the text, as the area of the glyphs would be.
            var filled = run.Style.Fill is not null and not "none";
            var paint = filled ? run.Style.Fill : run.Style.Stroke;
            var shader = clipping ? new PrintSvgSolidShader((255, 255, 255)) : PrintSvgPaintServer.Shader(paint, scene, matrix, bounds);
            if (shader is null)
            {
                continue;
            }

            var width = Math.Max(run.Style.FontSize * (run.Style.Bold ? BoldWeight : RegularWeight) * matrix.Scale, 0.5d);
            var lines = run.Lines.ConvertAll(line => (Points: line.ConvertAll(point => matrix.Apply(point.X, point.Y)), Closed: false));
            var paintOpacity = filled ? run.Style.FillOpacity : run.Style.StrokeOpacity;
            var opacity = clipping ? 1d : run.Style.Opacity * paintOpacity;
            scene.Canvas.Fill(PrintSvgStroke.Outline(lines, width, [], 0d, roundCaps: true), evenOdd: false, shader, opacity);
        }
    }

    private static (double X, double Y, double Width, double Height) Bounds(IEnumerable<(double X, double Y)> points)
    {
        var (left, top, right, bottom) = (double.MaxValue, double.MaxValue, double.MinValue, double.MinValue);
        foreach (var (x, y) in points)
        {
            (left, top, right, bottom) = (Math.Min(left, x), Math.Min(top, y), Math.Max(right, x), Math.Max(bottom, y));
        }

        return right < left ? default : (left, top, right - left, bottom - top);
    }

    /// <summary>Gets the points of an element and its descendants in the user units of the element.</summary>
    /// <param name="element">The element.</param>
    /// <param name="transform">The transform from the units of the element to the ones of the first element.</param>
    /// <param name="scene">The drawing.</param>
    /// <param name="depth">The nesting depth.</param>
    /// <returns>The points.</returns>
    private static IEnumerable<(double X, double Y)> Points(XElement element, PrintAffine transform, PrintSvgScene scene, int depth)
    {
        if (depth > MaxDepth || ++scene.Elements > MaxElements)
        {
            yield break;
        }

        if (PrintSvgGeometry.PathData(element) is { } data)
        {
            foreach (var (x, y) in PrintSvgPath.Parse(data, 1d).SelectMany(subpath => subpath.Points))
            {
                yield return transform.Apply(x, y);
            }
        }

        if (string.Equals(element.Name.LocalName, "text", StringComparison.Ordinal))
        {
            var style = PrintSvgStyle.Default.Apply(element, scene.StyleSheet);
            foreach (var (x, y) in PrintSvgText.Layout(element, style, scene.StyleSheet).SelectMany(run => run.Lines).SelectMany(line => line))
            {
                yield return transform.Apply(x, y);
            }

            yield break;
        }

        foreach (var child in element.Elements().Where(child => !Skipped.Contains(child.Name.LocalName)))
        {
            foreach (var point in Points(child, transform.Then(PrintAffine.Parse(child.Attribute("transform")?.Value)), scene, depth + 1))
            {
                yield return point;
            }
        }
    }

    /// <summary>Restricts the painting of an element to its clip path and mask.</summary>
    /// <param name="element">The element.</param>
    /// <param name="properties">The properties of the element.</param>
    /// <param name="matrix">The transform of the element.</param>
    /// <param name="style">The style of the element.</param>
    /// <param name="scene">The drawing.</param>
    /// <param name="depth">The nesting depth.</param>
    private static void Restrict(XElement element, Dictionary<string, string> properties, PrintAffine matrix, PrintSvgStyle style, PrintSvgScene scene, int depth)
    {
        foreach (var (property, kind) in new[] { ("clip-path", "clipPath"), ("mask", "mask") })
        {
            if (!properties.TryGetValue(property, out var reference) || scene.Referenced(reference) is not { } source || !string.Equals(source.Name.LocalName, kind, StringComparison.Ordinal))
            {
                continue;
            }

            var clipping = string.Equals(kind, "clipPath", StringComparison.Ordinal);
            var units = clipping ? "clipPathUnits" : "maskContentUnits";
            var relative = string.Equals(source.Attribute(units)?.Value, "objectBoundingBox", StringComparison.Ordinal);
            var bounds = relative ? Bounds(Points(element, PrintAffine.Identity, scene, 0)) : default;
            if (!scene.Masks.TryGetValue((source, matrix, bounds), out var mask))
            {
                if (scene.Masks.Count >= MaxMasks)
                {
                    continue;
                }

                // Reserved before drawing, so that a mask that refers to itself ends.
                scene.Masks[(source, matrix, bounds)] = mask = new float[scene.Width * scene.Height];
                var content = relative ? matrix.Then(new PrintAffine(bounds.Width, 0d, 0d, bounds.Height, bounds.X, bounds.Y)) : matrix;
                Fill(mask, source, content, style, scene, depth, clipping);
            }

            scene.Canvas.Mask = Intersect(scene.Canvas.Mask, mask);
        }
    }

    private static void Fill(float[] mask, XElement source, PrintAffine matrix, PrintSvgStyle style, PrintSvgScene scene, int depth, bool clipping)
    {
        var target = scene.Canvas;
        scene.Canvas = new PrintSvgCanvas(scene.Width, scene.Height);

        // The content inherits from the clip path or mask, not from the element that uses it, except for the hidden state.
        var own = PrintSvgStyle.Default.Apply(source, scene.StyleSheet) with { Hidden = style.Hidden };
        var properties = scene.StyleSheet.Properties(source);
        var placed = matrix.Then(PrintAffine.Parse(source.Attribute("transform")?.Value));
        Restrict(source, properties, placed, own, scene, depth + 1);
        foreach (var child in source.Elements())
        {
            Draw(child, placed, own, scene, depth + 1, clipping);
        }

        var alphaOnly = clipping || string.Equals(properties.GetValueOrDefault("mask-type"), "alpha", StringComparison.Ordinal);
        scene.Canvas.CopyCoverage(mask, alphaOnly);
        scene.Canvas = target;
    }

    private static float[] Intersect(float[]? outer, float[] inner)
    {
        if (outer is null)
        {
            return inner;
        }

        var result = new float[inner.Length];
        for (var index = 0; index < result.Length; index++)
        {
            result[index] = outer[index] * inner[index];
        }

        return result;
    }

    private sealed record Sheet(int Width, int Height, double ViewWidth, double ViewHeight, PrintAffine Root);
}
