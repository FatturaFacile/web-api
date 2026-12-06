// <copyright file="ListSuppliersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Lists the suppliers ("GET /procurement/suppliers"): search, approved vendor and category filters, the Laravel "sort" key
/// and the grid protocol.
/// </summary>
/// <param name="Grid">The grid request (paging, column sort and filters, distinct values).</param>
/// <param name="Search">The text searched in the company name, the code and the VAT number.</param>
/// <param name="AvlOnly">Whether only the approved vendor list is returned.</param>
/// <param name="CategoryId">The category the suppliers are restricted to.</param>
/// <param name="Sort">The Laravel "sort" key: a column, with a leading dash for descending (default "company_name").</param>
public sealed record ListSuppliersQuery(GridRequest Grid, string? Search = null, bool AvlOnly = false, Guid? CategoryId = null, string? Sort = null)
    : IQuery<GridResult<SupplierDto>>;
