// <copyright file="ListSupplierContractsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// Lists the supplier contracts ("GET /procurement/contracts"): optionally of one supplier or in one status, by end date,
/// through the grid protocol.
/// </summary>
/// <param name="Grid">The grid request (paging, column sort and filters, distinct values).</param>
/// <param name="SupplierId">The supplier the contracts are restricted to; an invalid identifier matches nothing.</param>
/// <param name="Status">The status the contracts are restricted to.</param>
public sealed record ListSupplierContractsQuery(GridRequest Grid, string? SupplierId = null, string? Status = null)
    : IQuery<GridResult<SupplierContractDto>>;
