// <copyright file="ListSupplierCatalogsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Catalogs;

/// <summary>
/// Lists the catalogue entries ("GET /procurement/catalogs"): optionally of one supplier or for one internal SKU, by name,
/// through the grid protocol.
/// </summary>
/// <param name="Grid">The grid request (paging, column sort and filters, distinct values).</param>
/// <param name="SupplierId">The supplier the entries are restricted to; an invalid identifier matches nothing.</param>
/// <param name="InternalSku">The internal SKU the entries are restricted to.</param>
public sealed record ListSupplierCatalogsQuery(GridRequest Grid, string? SupplierId = null, string? InternalSku = null)
    : IQuery<GridResult<SupplierCatalogDto>>;
