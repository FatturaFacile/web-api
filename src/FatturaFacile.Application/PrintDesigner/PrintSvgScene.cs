// <copyright file="PrintSvgScene.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Xml.Linq;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>The state of one SVG drawing: the canvas, the elements by id, the style sheet and the work done so far.</summary>
/// <param name="root">The svg element.</param>
/// <param name="width">The width of the raster.</param>
/// <param name="height">The height of the raster.</param>
/// <param name="viewWidth">The width of the drawing in user units.</param>
/// <param name="viewHeight">The height of the drawing in user units.</param>
internal sealed class PrintSvgScene(XElement root, int width, int height, double viewWidth, double viewHeight)
{
    private readonly Dictionary<string, XElement> _ids = root.DescendantsAndSelf()
        .Where(element => element.Attribute("id")?.Value.Length > 0)
        .GroupBy(element => element.Attribute("id")!.Value, StringComparer.Ordinal)
        .ToDictionary(group => group.Key, group => group.First(), StringComparer.Ordinal);

    /// <summary>Gets the width of the raster.</summary>
    public int Width { get; } = width;

    /// <summary>Gets the height of the raster.</summary>
    public int Height { get; } = height;

    /// <summary>Gets the width of the drawing in user units.</summary>
    public double ViewWidth { get; } = viewWidth;

    /// <summary>Gets the height of the drawing in user units.</summary>
    public double ViewHeight { get; } = viewHeight;

    /// <summary>Gets or sets the raster that is painted on; a mask is painted on one of its own.</summary>
    public PrintSvgCanvas Canvas { get; set; } = new(width, height);

    /// <summary>Gets the style sheet.</summary>
    public PrintSvgStyleSheet StyleSheet { get; } = PrintSvgStyleSheet.Read(root);

    /// <summary>Gets or sets the number of elements visited.</summary>
    public int Elements { get; set; }

    /// <summary>Gets the clip and mask rasters already built, by element, transform and bounding box.</summary>
    public Dictionary<(XElement Element, PrintAffine Matrix, (double X, double Y, double Width, double Height) Bounds), float[]> Masks { get; } = [];

    /// <summary>Finds an element by id.</summary>
    /// <param name="id">The id.</param>
    /// <returns>The element, or <see langword="null"/>.</returns>
    public XElement? ById(string id) => _ids.GetValueOrDefault(id);

    /// <summary>Finds the element a url(#id) value refers to.</summary>
    /// <param name="reference">The value.</param>
    /// <returns>The element, or <see langword="null"/>.</returns>
    public XElement? Referenced(string reference)
    {
        var start = reference.IndexOf('#', StringComparison.Ordinal);
        var end = reference.IndexOf(')', StringComparison.Ordinal);
        return start < 0 || end <= start ? null : ById(reference[(start + 1)..end].Trim('\'', '"', ' '));
    }
}
