// <copyright file="ReceivingOrderLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Scanning.Workflows;

/// <summary>
/// An order line a terminal can receive.
/// </summary>
/// <param name="LineId">The line.</param>
/// <param name="LineNumber">The position.</param>
/// <param name="StockItemId">The stock item.</param>
/// <param name="Sku">The SKU.</param>
/// <param name="Ordered">The ordered quantity.</param>
/// <param name="Received">The received quantity.</param>
/// <param name="Remaining">The open quantity.</param>
public sealed record ReceivingOrderLine(Guid LineId, int LineNumber, Guid StockItemId, string Sku, decimal Ordered, decimal Received, decimal Remaining);
