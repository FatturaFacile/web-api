// <copyright file="PrintSvgStyle.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Xml.Linq;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>The paint and text properties that an element inherits.</summary>
internal sealed record PrintSvgStyle
{
    /// <summary>Gets the initial values.</summary>
    public static PrintSvgStyle Default { get; } = new();

    /// <summary>Gets the fill: a colour, a reference to a paint server, or <see langword="null"/> for none.</summary>
    public string? Fill { get; init; } = "black";

    /// <summary>Gets the stroke, like <see cref="Fill"/>.</summary>
    public string? Stroke { get; init; }

    /// <summary>Gets the stroke width in user units.</summary>
    public double StrokeWidth { get; init; } = 1d;

    /// <summary>Gets the lengths of dashes and gaps in user units; empty for a solid line.</summary>
    public IReadOnlyList<double> Dashes { get; init; } = [];

    /// <summary>Gets the distance into the dash pattern at which a line starts.</summary>
    public double DashOffset { get; init; }

    /// <summary>Gets a value indicating whether the ends of dashes are rounded.</summary>
    public bool RoundCaps { get; init; }

    /// <summary>Gets the opacity of the fill.</summary>
    public double FillOpacity { get; init; } = 1d;

    /// <summary>Gets the opacity of the stroke.</summary>
    public double StrokeOpacity { get; init; } = 1d;

    /// <summary>Gets the opacity of the element and its ancestors.</summary>
    public double Opacity { get; init; } = 1d;

    /// <summary>Gets a value indicating whether the fill uses the even-odd rule.</summary>
    public bool EvenOdd { get; init; }

    /// <summary>Gets a value indicating whether a clip shape uses the even-odd rule.</summary>
    public bool ClipEvenOdd { get; init; }

    /// <summary>Gets the font size in user units.</summary>
    public double FontSize { get; init; } = 16d;

    /// <summary>Gets a value indicating whether text is bold.</summary>
    public bool Bold { get; init; }

    /// <summary>Gets the alignment of text: start, middle or end.</summary>
    public string Anchor { get; init; } = "start";

    /// <summary>Gets a value indicating whether the element is not displayed.</summary>
    public bool Hidden { get; init; }

    /// <summary>Gets the style of a child element.</summary>
    /// <param name="properties">The properties of the element.</param>
    /// <returns>The inherited values overridden by the ones of the element.</returns>
    public PrintSvgStyle Apply(IReadOnlyDictionary<string, string> properties)
    {
        var dashes = Dashes;
        if (properties.TryGetValue("stroke-dasharray", out var array))
        {
            var values = PrintSvgPath.Numbers(array);
            dashes = values.TrueForAll(value => value >= 0d) && values.Sum() > 0d ? values : [];
        }

        return this with
        {
            Fill = Paint(properties, "fill", Fill),
            Stroke = Paint(properties, "stroke", Stroke),
            StrokeWidth = Number(properties, "stroke-width", StrokeWidth),
            Dashes = dashes,
            DashOffset = properties.TryGetValue("stroke-dashoffset", out var start) && PrintSvgGeometry.Length(start) is { } offset ? offset : DashOffset,
            RoundCaps = properties.TryGetValue("stroke-linecap", out var cap) ? Is(cap, "round") || Is(cap, "square") : RoundCaps,
            FillOpacity = OpacityOf(properties, "fill-opacity", FillOpacity),
            StrokeOpacity = OpacityOf(properties, "stroke-opacity", StrokeOpacity),
            Opacity = Opacity * OpacityOf(properties, "opacity", 1d),
            EvenOdd = properties.TryGetValue("fill-rule", out var rule) ? Is(rule, "evenodd") : EvenOdd,
            ClipEvenOdd = properties.TryGetValue("clip-rule", out var clip) ? Is(clip, "evenodd") : ClipEvenOdd,
            FontSize = Number(properties, "font-size", FontSize),
            Bold = properties.TryGetValue("font-weight", out var weight) ? IsBold(weight) : Bold,
            Anchor = properties.TryGetValue("text-anchor", out var anchor) ? anchor : Anchor,
            Hidden = Hidden || Has(properties, "display", "none") || Has(properties, "visibility", "hidden"),
        };
    }

    /// <summary>Gets the style of a child element.</summary>
    /// <param name="element">The element.</param>
    /// <param name="sheet">The style sheet of the drawing.</param>
    /// <returns>The style.</returns>
    public PrintSvgStyle Apply(XElement element, PrintSvgStyleSheet sheet) => Apply(sheet.Properties(element));

    private static bool Is(string value, string expected) => string.Equals(value, expected, StringComparison.OrdinalIgnoreCase);

    private static bool Has(IReadOnlyDictionary<string, string> properties, string name, string expected) =>
        properties.TryGetValue(name, out var value) && Is(value, expected);

    private static bool IsBold(string weight) =>
        Is(weight, "bold") || Is(weight, "bolder") || (int.TryParse(weight, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) && number >= 600);

    private static string? Paint(IReadOnlyDictionary<string, string> properties, string name, string? inherited) =>
        !properties.TryGetValue(name, out var value) || Is(value, "inherit") ? inherited : value;

    private static double Number(IReadOnlyDictionary<string, string> properties, string name, double fallback) =>
        properties.TryGetValue(name, out var text) && PrintSvgGeometry.Length(text) is { } value && value >= 0d ? value : fallback;

    private static double OpacityOf(IReadOnlyDictionary<string, string> properties, string name, double fallback) =>
        properties.TryGetValue(name, out var text) && double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ? Math.Clamp(value, 0d, 1d) : fallback;
}
