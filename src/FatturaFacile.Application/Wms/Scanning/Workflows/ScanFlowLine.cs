// <copyright file="ScanFlowLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Scanning.Workflows;

/// <summary>
/// A line scanned so far on a transfer order.
/// </summary>
public sealed record ScanFlowLine
{
    /// <summary>Gets the stock item.</summary>
    public Guid? StockItemId { get; init; }

    /// <summary>Gets the lot.</summary>
    public Guid? LotId { get; init; }

    /// <summary>Gets the good quantity.</summary>
    public decimal? Quantity { get; init; }

    /// <summary>Gets the damaged quantity.</summary>
    public decimal? DamagedQty { get; init; }
}
