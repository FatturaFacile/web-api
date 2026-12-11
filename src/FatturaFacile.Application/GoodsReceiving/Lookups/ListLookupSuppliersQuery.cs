// <copyright file="ListLookupSuppliersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GoodsReceiving.Lookups;

/// <summary>
/// Finds suppliers by company name or code, 25 at most ("GET /api/v1/goods-receipts/lookups/suppliers").
/// </summary>
/// <param name="Query">The text to look for, or <see langword="null"/> for the first suppliers.</param>
public sealed record ListLookupSuppliersQuery(string? Query) : IQuery<IReadOnlyList<SupplierLookupDto>>;
