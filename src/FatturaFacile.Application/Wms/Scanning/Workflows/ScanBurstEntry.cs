// <copyright file="ScanBurstEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Scanning.Workflows;

/// <summary>
/// One scan of a count burst: a barcode, a GS1 code or an RFID tag, with the quantity typed for it.
/// </summary>
public sealed record ScanBurstEntry
{
    /// <summary>Gets the scanned text.</summary>
    public string? Scan { get; init; }

    /// <summary>Gets the typed quantity: it replaces the count of the code in "set" mode.</summary>
    public decimal? Quantity { get; init; }
}
