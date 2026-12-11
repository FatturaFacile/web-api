// <copyright file="ListSupplierReturnsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// Lists the returns to the supplier, the newest first ("GET /api/v1/returns/supplier-returns").
/// </summary>
/// <param name="Grid">The grid request (paging, sorting, column filters).</param>
/// <param name="Status">Only the returns in this status.</param>
/// <param name="SupplierId">Only the returns to this supplier.</param>
/// <param name="Search">Part of the return number or of the tracking number.</param>
public sealed record ListSupplierReturnsQuery(GridRequest Grid, string? Status, string? SupplierId, string? Search) : IQuery<GridResult<SupplierReturnDto>>;
