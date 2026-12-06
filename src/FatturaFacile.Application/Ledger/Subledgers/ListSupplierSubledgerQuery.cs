// <copyright file="ListSupplierSubledgerQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Subledgers;

/// <summary>
/// Lists the open items of the supplier subledger by due date.
/// </summary>
/// <param name="Grid">The grid request (paging, sorting, filters, column values).</param>
/// <param name="SupplierId">The supplier filter, when any.</param>
/// <param name="Status">The status filter, when any.</param>
public sealed record ListSupplierSubledgerQuery(GridRequest Grid, Guid? SupplierId = null, string? Status = null)
    : IQuery<GridResult<SupplierSubledgerItemDto>>;
