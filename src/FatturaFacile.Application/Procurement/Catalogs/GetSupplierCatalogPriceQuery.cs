// <copyright file="GetSupplierCatalogPriceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Catalogs;

/// <summary>
/// Looks up the price of a catalogue entry for a quantity on a day ("GET /procurement/catalogs/{id}/price").
/// </summary>
/// <param name="Id">The entry.</param>
/// <param name="Quantity">The quantity as written in the query (default 1).</param>
/// <param name="Date">The day as written in the query, "yyyy-MM-dd" (default today).</param>
public sealed record GetSupplierCatalogPriceQuery(Guid Id, string? Quantity = null, string? Date = null) : IQuery<SupplierPriceDto?>;
