// <copyright file="PrintPageGeometry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>The printable sheet of a template, in millimetres.</summary>
/// <param name="Size">The sheet format.</param>
/// <param name="Orientation">The orientation.</param>
/// <param name="Width">The width.</param>
/// <param name="Height">The height.</param>
public sealed record PrintPageGeometry(string Size, string Orientation, double Width, double Height)
{
    /// <summary>Gets a value indicating whether the sheet is a portrait A4: the only sheet the Swiss payment part is defined for.</summary>
    public bool IsPortraitA4 => string.Equals(Size, PrintPageSizes.A4, StringComparison.Ordinal) && string.Equals(Orientation, PrintOrientations.Portrait, StringComparison.Ordinal);

    /// <summary>Builds the geometry of a sheet.</summary>
    /// <param name="size">The sheet format.</param>
    /// <param name="orientation">The orientation.</param>
    /// <param name="customWidth">The width of a custom label.</param>
    /// <param name="customHeight">The height of a custom label or of a thermal roll.</param>
    /// <returns>The geometry.</returns>
    public static PrintPageGeometry Of(string size, string orientation, double? customWidth = null, double? customHeight = null)
    {
        var (width, height) = PrintPageSizes.DimensionsMm(size, orientation, customWidth, customHeight);
        return new PrintPageGeometry(size, orientation, width, height);
    }
}
