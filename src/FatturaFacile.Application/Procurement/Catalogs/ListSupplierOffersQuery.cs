// <copyright file="ListSupplierOffersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Catalogs;

/// <summary>
/// Compares the offers of every supplier for an internal SKU ("GET /procurement/offers").
/// </summary>
/// <param name="Sku">The internal SKU.</param>
/// <param name="Quantity">The quantity as sent by the caller (1 when absent).</param>
public sealed record ListSupplierOffersQuery(string? Sku, string? Quantity) : IQuery<IReadOnlyList<SupplierOfferDto>>;
