// <copyright file="PrintSystemTemplateDefinition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>A system template: the sheet, the protected zones and the layout every company reads and can copy.</summary>
/// <param name="Key">The key of the template; it names the template and selects its translated name.</param>
/// <param name="DocumentType">The kind of document, see <see cref="PrintDocumentTypes"/>.</param>
/// <param name="PageSize">The sheet format, see <see cref="PrintPageSizes"/>.</param>
/// <param name="Orientation">The orientation, see <see cref="PrintOrientations"/>.</param>
/// <param name="CustomWidthMm">The width of a custom label in millimetres.</param>
/// <param name="CustomHeightMm">The height of a custom label in millimetres.</param>
/// <param name="LayoutSchemaJson">The JSON layout schema.</param>
/// <param name="Zones">The protected zones.</param>
public sealed record PrintSystemTemplateDefinition(
    string Key,
    string DocumentType,
    string PageSize,
    string Orientation,
    decimal? CustomWidthMm,
    decimal? CustomHeightMm,
    string LayoutSchemaJson,
    IReadOnlyList<PrintZoneSpec> Zones)
{
    /// <summary>Gets the sheet of the template.</summary>
    public PrintPageGeometry Geometry => PrintPageGeometry.Of(PageSize, Orientation, (double?)CustomWidthMm, (double?)CustomHeightMm);
}
