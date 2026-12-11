// <copyright file="ListLookupItemsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GoodsReceiving.Lookups;

/// <summary>
/// Finds stock items by SKU, name or barcode, 25 at most ("GET /api/v1/goods-receipts/lookups/items").
/// </summary>
/// <param name="Query">The text to look for, or <see langword="null"/> for the first items.</param>
public sealed record ListLookupItemsQuery(string? Query) : IQuery<IReadOnlyList<ItemLookupDto>>;
