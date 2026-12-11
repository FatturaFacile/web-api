// <copyright file="ReceivedLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.GoodsReceiving.Posting;

/// <summary>
/// A line of a receipt being posted with the records it refers to.
/// </summary>
/// <param name="Line">The tracked receipt line.</param>
/// <param name="Item">The stock item of the order line, <see langword="null"/> for a service or a non-stock purchase.</param>
/// <param name="OrderLine">The purchase order line.</param>
/// <param name="Tracking">The tracking entries of the line.</param>
public sealed record ReceivedLine(GoodsReceivingLine Line, StockItem? Item, PurchaseOrderLine OrderLine, IReadOnlyList<GoodsReceivingTracking> Tracking);
