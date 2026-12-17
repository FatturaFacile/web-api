// <copyright file="ViewerManifestDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Plm.Viewer;

/// <summary>What the 3D and drawing viewer shows of a revision.</summary>
public sealed record ViewerManifestDto
{
    /// <summary>Gets the revision.</summary>
    public Guid RevisionId { get; init; }

    /// <summary>Gets the item code.</summary>
    public string? ItemCode { get; init; }

    /// <summary>Gets the item name.</summary>
    public string? ItemName { get; init; }

    /// <summary>Gets the label.</summary>
    public string RevisionCode { get; init; } = string.Empty;

    /// <summary>Gets the lifecycle state.</summary>
    public string LifecycleState { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the revision is obsolete.</summary>
    public bool IsObsolete { get; init; }

    /// <summary>Gets a value indicating whether to draw the watermark.</summary>
    public bool ObsoleteWatermark { get; init; }

    /// <summary>Gets the watermark text.</summary>
    public string? WatermarkLabel { get; init; }

    /// <summary>Gets the technical file.</summary>
    public string? TechnicalFileRef { get; init; }

    /// <summary>Gets the CAD drawings.</summary>
    public JsonElement Attachments { get; init; }

    /// <summary>Gets the engineering parts.</summary>
    public JsonElement EbomParts { get; init; }
}
