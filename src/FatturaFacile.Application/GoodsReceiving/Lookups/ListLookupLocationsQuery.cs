// <copyright file="ListLookupLocationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GoodsReceiving.Lookups;

/// <summary>
/// Lists the storage bins of a warehouse by code, 1000 at most ("GET /api/v1/goods-receipts/lookups/locations").
/// </summary>
/// <param name="WarehouseId">The warehouse as sent; a missing or unknown one gives an empty list.</param>
public sealed record ListLookupLocationsQuery(string? WarehouseId) : IQuery<IReadOnlyList<LocationLookupDto>>;
