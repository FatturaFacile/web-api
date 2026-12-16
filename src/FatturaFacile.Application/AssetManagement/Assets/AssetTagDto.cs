// <copyright file="AssetTagDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Assets;

/// <summary>
/// The data printed on an asset tag: the Code 128 barcode value, a QR payload that identifies the asset without exposing its
/// values, and the label lines (Laravel "AssetTagService::tagData"). Rendering is left to the label printer or the client.
/// </summary>
public sealed record AssetTagDto
{
    /// <summary>Gets the asset.</summary>
    public Guid AssetId { get; init; }

    /// <summary>Gets the asset number.</summary>
    public string AssetNumber { get; init; } = string.Empty;

    /// <summary>Gets the value of the barcode.</summary>
    public string BarcodeValue { get; init; } = string.Empty;

    /// <summary>Gets the barcode symbology.</summary>
    public string BarcodeSymbology { get; init; } = "code128";

    /// <summary>Gets the QR payload, a JSON text.</summary>
    public string QrPayload { get; init; } = string.Empty;

    /// <summary>Gets the lines of the label.</summary>
    public IReadOnlyList<string> LabelLines { get; init; } = [];
}
