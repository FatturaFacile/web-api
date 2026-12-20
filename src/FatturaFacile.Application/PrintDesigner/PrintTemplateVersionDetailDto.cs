// <copyright file="PrintTemplateVersionDetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.PrintDesigner;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>A version of a template with the snapshot it stores: the layout, the stylesheet, the protected zones and the sheet.</summary>
public sealed record PrintTemplateVersionDetailDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number of the version.</summary>
    public int VersionNumber { get; init; }

    /// <summary>Gets what changed.</summary>
    public string? ChangeSummary { get; init; }

    /// <summary>Gets who saved the version.</summary>
    public Guid? CreatedBy { get; init; }

    /// <summary>Gets when the version was saved.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the elements added, removed and changed since the previous version.</summary>
    public PrintLayoutDiffCounts Diff { get; init; } = new(Added: 0, Removed: 0, Changed: 0);

    /// <summary>Gets the layout schema of the version.</summary>
    public JsonElement LayoutSchemaJson { get; init; }

    /// <summary>Gets the print stylesheet of the version.</summary>
    public string? CssPrintStyles { get; init; }

    /// <summary>Gets the protected zones of the version.</summary>
    public JsonElement? ProtectedZonesSnapshotJson { get; init; }

    /// <summary>Gets the sheet of the version.</summary>
    public JsonElement? GeometrySnapshotJson { get; init; }
}
