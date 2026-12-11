// <copyright file="ListLookupWarehousesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GoodsReceiving.Lookups;

/// <summary>
/// Lists the active warehouses by code ("GET /api/v1/goods-receipts/lookups/warehouses").
/// </summary>
public sealed record ListLookupWarehousesQuery : IQuery<IReadOnlyList<WarehouseLookupDto>>;
