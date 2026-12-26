// <copyright file="PrintPageSetup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PrintDesigner;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>The sheet of a template.</summary>
public static class PrintPageSetup
{
    /// <summary>The font size in points when the template names none.</summary>
    public const double DefaultFontSize = 9.5;

    /// <summary>Gets the margins of a template.</summary>
    /// <param name="layout">The template.</param>
    /// <returns>The margins.</returns>
    public static PrintMargins Margins(PrintTemplateLayout layout)
    {
        ArgumentNullException.ThrowIfNull(layout);
        return new(
            PrintJson.Clamped(layout.Margins, "top", 15, 0, 80),
            PrintJson.Clamped(layout.Margins, "right", 15, 0, 80),
            PrintJson.Clamped(layout.Margins, "bottom", 18, 0, 80),
            PrintJson.Clamped(layout.Margins, "left", 15, 0, 80));
    }

    /// <summary>Gets the sheet of a template.</summary>
    /// <param name="layout">The template.</param>
    /// <returns>The sheet.</returns>
    public static PrintPageGeometry Geometry(PrintTemplateLayout layout)
    {
        ArgumentNullException.ThrowIfNull(layout);
        var (size, width, height) = layout.PageFormat switch
        {
            "A5" => (PrintPageSizes.A5, 148d, 210d),
            "Letter" => ("letter", 215.9d, 279.4d),
            "Legal" => ("legal", 215.9d, 355.6d),
            _ => (PrintPageSizes.A4, 210d, 297d),
        };
        return string.Equals(layout.Orientation, PrintOrientations.Landscape, StringComparison.Ordinal)
            ? new PrintPageGeometry(size, PrintOrientations.Landscape, height, width)
            : new PrintPageGeometry(size, PrintOrientations.Portrait, width, height);
    }
}
