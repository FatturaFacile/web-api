// <copyright file="PurchaseOrderLookupQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GoodsReceiving.Lookups;

/// <summary>
/// Finds the purchase orders that can still receive goods by order number, supplier, item SKU or barcode, or by the barcode of
/// the order or of the supplier delivery note scanned at the dock, 25 at most ("GET /api/v1/goods-receipts/po-lookup").
/// </summary>
/// <param name="Query">The text to look for, or <see langword="null"/>.</param>
/// <param name="Barcode">The scanned barcode, or <see langword="null"/>.</param>
/// <param name="SupplierId">The supplier to keep, or <see langword="null"/>.</param>
public sealed record PurchaseOrderLookupQuery(string? Query, string? Barcode, string? SupplierId) : IQuery<IReadOnlyList<PurchaseOrderLookupDto>>;
