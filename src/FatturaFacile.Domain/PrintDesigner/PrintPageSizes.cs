// <copyright file="PrintPageSizes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>The sheet formats of the designer; the sizes are in millimetres, portrait.</summary>
public static class PrintPageSizes
{
    /// <summary>A4.</summary>
    public const string A4 = "a4";

    /// <summary>A5.</summary>
    public const string A5 = "a5";

    /// <summary>A thermal roll 80 mm wide.</summary>
    public const string Thermal80Mm = "thermal_80mm";

    /// <summary>A label of a custom size.</summary>
    public const string CustomLabel = "custom_label";

    /// <summary>The default length of a thermal roll ticket when the template sets none.</summary>
    public const double ThermalDefaultHeightMm = 297d;

    /// <summary>Gets every sheet format.</summary>
    public static IReadOnlyList<string> All { get; } = [A4, A5, Thermal80Mm, CustomLabel];

    /// <summary>Gets the width and the height of a sheet in millimetres.</summary>
    /// <param name="size">The sheet format.</param>
    /// <param name="orientation">The orientation.</param>
    /// <param name="customWidth">The width of a custom label.</param>
    /// <param name="customHeight">The height of a custom label or of a thermal roll.</param>
    /// <returns>The width and the height.</returns>
    public static (double Width, double Height) DimensionsMm(string size, string orientation, double? customWidth = null, double? customHeight = null)
    {
        var (width, height) = size switch
        {
            A5 => (148d, 210d),
            Thermal80Mm => (80d, customHeight ?? ThermalDefaultHeightMm),
            CustomLabel => (customWidth ?? 100d, customHeight ?? 150d),
            _ => (210d, 297d),
        };
        return string.Equals(orientation, PrintOrientations.Landscape, StringComparison.Ordinal) ? (height, width) : (width, height);
    }
}
