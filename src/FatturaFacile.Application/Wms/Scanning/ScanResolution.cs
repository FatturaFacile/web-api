// <copyright file="ScanResolution.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// Everything a decoded scan points at.
/// </summary>
public sealed record ScanResolution
{
    /// <summary>Gets a value indicating whether a record was found.</summary>
    public bool Resolved { get; init; }

    /// <summary>Gets the kind of record.</summary>
    public string EntityType { get; init; } = "unknown";

    /// <summary>Gets what matched.</summary>
    public IReadOnlyList<string> MatchedBy { get; init; } = [];

    /// <summary>Gets the item.</summary>
    public ScannedItemInfo? Item { get; init; }

    /// <summary>Gets the lot.</summary>
    public ScannedLotInfo? Lot { get; init; }

    /// <summary>Gets the serial number.</summary>
    public ScannedSerialInfo? Serial { get; init; }

    /// <summary>Gets the bin.</summary>
    public ScannedBinInfo? Bin { get; init; }

    /// <summary>Gets the load unit.</summary>
    public ScannedLoadUnitInfo? LoadUnit { get; init; }

    /// <summary>Gets the expiry.</summary>
    public ScannedExpiryInfo Expiry { get; init; } = new(Date: null, "none", DaysLeft: null);

    /// <summary>Gets the quantity the code carries.</summary>
    public string? ScannedQuantity { get; init; }

    /// <summary>Gets the weights the code carries.</summary>
    public IReadOnlyDictionary<string, string> Weights { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets the stock of the item.</summary>
    public ScannedStockInfo? Stock { get; init; }
}
