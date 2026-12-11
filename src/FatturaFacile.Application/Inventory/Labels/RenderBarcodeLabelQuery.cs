// <copyright file="RenderBarcodeLabelQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Labels;

/// <summary>
/// Renders the barcode of an item, lot, serial number, bin or package (the legacy "StockLabelController::barcode").
/// </summary>
public sealed record RenderBarcodeLabelQuery : IQuery<BarcodeLabelDto>
{
    /// <summary>
    /// Gets the kind of record: "item", "lot", "serial", "bin" or "package" (required).
    /// </summary>
    public Optional<string?> Target { get; init; }

    /// <summary>
    /// Gets the record (required).
    /// </summary>
    public Optional<Guid?> Id { get; init; }

    /// <summary>
    /// Gets the symbology: "ean13" or "code39" (required).
    /// </summary>
    public Optional<string?> Symbology { get; init; }

    /// <summary>
    /// Gets the image format: "svg" (default) or "png".
    /// </summary>
    public Optional<string?> Format { get; init; }
}
