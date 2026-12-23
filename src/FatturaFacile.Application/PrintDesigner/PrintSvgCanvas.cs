// <copyright file="PrintSvgCanvas.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Runtime.InteropServices;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// A raster the SVG shapes are painted on: premultiplied RGBA floats, polygons filled with the non-zero or even-odd rule by scanline sampling (four
/// sub-scanlines per pixel row and exact horizontal coverage).
/// </summary>
/// <param name="width">The width in pixels.</param>
/// <param name="height">The height in pixels.</param>
internal sealed class PrintSvgCanvas(int width, int height)
{
    private const int SubScanlines = 4;
    private const float Tolerance = 1e-6f;

    private readonly float[] _pixels = new float[width * height * 4];

    /// <summary>Gets or sets the share (0 to 1) of the paint that reaches every pixel, or <see langword="null"/> for all of it.</summary>
    public float[]? Mask { get; set; }

    /// <summary>Fills polygons; every polygon is implicitly closed.</summary>
    /// <param name="polygons">The polygons in pixel coordinates.</param>
    /// <param name="evenOdd">Whether the even-odd rule applies instead of the non-zero rule.</param>
    /// <param name="shader">The paint.</param>
    /// <param name="opacity">The opacity from 0 to 1.</param>
    public void Fill(IReadOnlyList<List<(double X, double Y)>> polygons, bool evenOdd, IPrintSvgShader shader, double opacity)
    {
        var edges = Edges(polygons);
        if (edges.Count == 0 || opacity < Tolerance)
        {
            return;
        }

        var top = Math.Max(0, (int)Math.Floor(edges.Min(edge => edge.Top)));
        var bottom = Math.Min(height - 1, (int)Math.Ceiling(edges.Max(edge => edge.Bottom)));
        var coverage = new float[width];
        var crossings = new List<(double X, int Direction)>();
        for (var row = top; row <= bottom; row++)
        {
            Array.Clear(coverage);
            var touched = false;
            for (var sub = 0; sub < SubScanlines; sub++)
            {
                var y = row + ((sub + 0.5d) / SubScanlines);
                touched |= Spans(edges, y, evenOdd, crossings, coverage);
            }

            if (touched)
            {
                Composite(row, coverage, shader, opacity);
            }
        }
    }

    /// <summary>Reads the painted picture as a mask.</summary>
    /// <param name="target">One value per pixel.</param>
    /// <param name="alphaOnly">Whether the opacity alone counts; otherwise the luminance of the premultiplied colour does.</param>
    public void CopyCoverage(float[] target, bool alphaOnly)
    {
        ArgumentNullException.ThrowIfNull(target);
        for (var pixel = 0; pixel < target.Length; pixel++)
        {
            var offset = pixel * 4;
            target[pixel] = alphaOnly
                ? _pixels[offset + 3]
                : (0.2126f * _pixels[offset]) + (0.7152f * _pixels[offset + 1]) + (0.0722f * _pixels[offset + 2]);
        }
    }

    /// <summary>Gets the picture: straight (not premultiplied) colour and the opacity of every pixel.</summary>
    /// <returns>The picture, with the alpha channel.</returns>
    public PrintDecodedImage ToImage()
    {
        var colour = new byte[width * height * 3];
        var alpha = new byte[width * height];
        for (var pixel = 0; pixel < width * height; pixel++)
        {
            var a = _pixels[(pixel * 4) + 3];
            alpha[pixel] = (byte)Math.Clamp((int)MathF.Round(a * 255f, MidpointRounding.AwayFromZero), 0, 255);
            if (a < Tolerance)
            {
                continue;
            }

            for (var channel = 0; channel < 3; channel++)
            {
                colour[(pixel * 3) + channel] = (byte)Math.Clamp((int)MathF.Round(_pixels[(pixel * 4) + channel] / a * 255f, MidpointRounding.AwayFromZero), 0, 255);
            }
        }

        return new PrintDecodedImage(width, height, 3, IsJpeg: false, colour, alpha);
    }

    private static List<Edge> Edges(IReadOnlyList<List<(double X, double Y)>> polygons)
    {
        var edges = new List<Edge>();
        foreach (var polygon in polygons)
        {
            for (var index = 0; index < polygon.Count; index++)
            {
                var (x0, y0) = polygon[index];
                var (x1, y1) = polygon[(index + 1) % polygon.Count];
                if (Math.Abs(y0 - y1) > Tolerance && double.IsFinite(x0 + y0 + x1 + y1))
                {
                    edges.Add(y0 < y1 ? new Edge(x0, y0, x1, y1, 1) : new Edge(x1, y1, x0, y0, -1));
                }
            }
        }

        return edges;
    }

    private bool Spans(List<Edge> edges, double y, bool evenOdd, List<(double X, int Direction)> crossings, float[] coverage)
    {
        crossings.Clear();
        foreach (var edge in edges)
        {
            if (y >= edge.Top && y < edge.Bottom)
            {
                crossings.Add((edge.X0 + ((y - edge.Top) * (edge.X1 - edge.X0) / (edge.Bottom - edge.Top)), edge.Direction));
            }
        }

        crossings.Sort((left, right) => left.X.CompareTo(right.X));
        var winding = 0;
        var touched = false;
        for (var index = 0; index < crossings.Count - 1; index++)
        {
            winding += crossings[index].Direction;
            var inside = evenOdd ? (index & 1) == 0 : winding != 0;
            if (inside)
            {
                touched |= AddSpan(coverage, crossings[index].X, crossings[index + 1].X);
            }
        }

        return touched;
    }

    private bool AddSpan(float[] coverage, double from, double to)
    {
        var start = Math.Max(0d, from);
        var end = Math.Min(width, to);
        if (end <= start)
        {
            return false;
        }

        var first = (int)Math.Floor(start);
        var last = Math.Min(width - 1, (int)Math.Floor(end));
        for (var pixel = first; pixel <= last; pixel++)
        {
            var overlap = Math.Min(end, pixel + 1d) - Math.Max(start, pixel);
            if (overlap > 0d)
            {
                coverage[pixel] += (float)(overlap / SubScanlines);
            }
        }

        return true;
    }

    private void Composite(int row, float[] coverage, IPrintSvgShader shader, double opacity)
    {
        for (var x = 0; x < width; x++)
        {
            if (coverage[x] < Tolerance)
            {
                continue;
            }

            var (red, green, blue, alpha) = shader.At(x + 0.5d, row + 0.5d);
            var source = Math.Min(1f, coverage[x]) * (float)opacity * alpha * (Mask?[(row * width) + x] ?? 1f);
            var offset = ((row * width) + x) * 4;
            var remaining = 1f - source;
            _pixels[offset] = (red * source) + (_pixels[offset] * remaining);
            _pixels[offset + 1] = (green * source) + (_pixels[offset + 1] * remaining);
            _pixels[offset + 2] = (blue * source) + (_pixels[offset + 2] * remaining);
            _pixels[offset + 3] = source + (_pixels[offset + 3] * remaining);
        }
    }

    [StructLayout(LayoutKind.Auto)]
    private readonly record struct Edge(double X0, double Top, double X1, double Bottom, int Direction);
}
