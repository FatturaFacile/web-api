// <copyright file="MesDrawingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>The engineering drawing of the manufactured item, watermarked when superseded.</summary>
public sealed record MesDrawingDto
{
    /// <summary>Gets the revision.</summary>
    public Guid RevisionId { get; init; }

    /// <summary>Gets the revision code.</summary>
    public string RevisionCode { get; init; } = string.Empty;

    /// <summary>Gets the lifecycle state.</summary>
    public string LifecycleState { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the revision is superseded.</summary>
    public bool IsObsolete { get; init; }

    /// <summary>Gets a value indicating whether to watermark the drawing.</summary>
    public bool ObsoleteWatermark { get; init; }

    /// <summary>Gets the watermark text.</summary>
    public string? WatermarkLabel { get; init; }

    /// <summary>Gets the technical file reference.</summary>
    public string? TechnicalFileRef { get; init; }

    /// <summary>Gets the attached drawing files.</summary>
    public JsonElement? Attachments { get; init; }
}
