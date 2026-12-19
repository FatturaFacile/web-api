// <copyright file="PrintComplianceContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>What a compliance strategy inspects: the layout, its sheet, the document type and the protected zones of the template.</summary>
/// <param name="DocumentType">The document type.</param>
/// <param name="Page">The sheet.</param>
/// <param name="Layout">The layout schema.</param>
/// <param name="Zones">The protected zones.</param>
public sealed record PrintComplianceContext(string DocumentType, PrintPageGeometry Page, JsonElement Layout, IReadOnlyList<PrintZoneSpec> Zones)
{
    /// <summary>Gets a zone of the template.</summary>
    /// <param name="type">The zone type.</param>
    /// <returns>The zone, or <see langword="null"/> when the template has none of that type.</returns>
    public PrintZoneSpec? Zone(string type) => Zones.FirstOrDefault(zone => string.Equals(zone.Type, type, StringComparison.Ordinal));

    /// <summary>Gets every element of the layout with its page position.</summary>
    /// <returns>The elements.</returns>
    public IReadOnlyList<PrintLayoutElement> Elements() => PrintLayoutWalker.Flatten(Layout);
}
