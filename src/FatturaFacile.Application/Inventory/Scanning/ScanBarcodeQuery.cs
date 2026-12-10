// <copyright file="ScanBarcodeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Scanning;

/// <summary>
/// Parses and resolves the raw data of a scan. It changes nothing, so it is a query even though it is a POST.
/// </summary>
public sealed record ScanBarcodeQuery : IQuery<IReadOnlyDictionary<string, object?>>
{
    /// <summary>
    /// The symbologies a scan can be declared with.
    /// </summary>
    public static readonly IReadOnlyList<string> Symbologies = ["auto", "GS1-128", "EAN-13", "CODE-128", "QR", "DataMatrix"];

    /// <summary>
    /// Gets the raw scan data (required, at most 500 characters).
    /// </summary>
    public Optional<string?> RawPayload { get; init; }

    /// <summary>
    /// Gets the symbology (required): "auto", "GS1-128", "EAN-13", "CODE-128", "QR" or "DataMatrix".
    /// </summary>
    public Optional<string?> Symbology { get; init; }

    /// <summary>
    /// Gets the warehouse of the scan, if any.
    /// </summary>
    public Optional<Guid?> WarehouseId { get; init; }
}
