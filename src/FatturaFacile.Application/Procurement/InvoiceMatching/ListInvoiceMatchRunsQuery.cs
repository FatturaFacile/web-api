// <copyright file="ListInvoiceMatchRunsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Lists the current matching run of each invoice (Laravel "InvoiceMatchingController::index").
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">Filters by status.</param>
/// <param name="MatchType">Filters by kind of matching.</param>
/// <param name="SupplierId">Filters by supplier.</param>
/// <param name="Search">Searches the invoice and the order number.</param>
/// <param name="Queue">"blocked" lists the blocked discrepancy queue.</param>
public sealed record ListInvoiceMatchRunsQuery(GridRequest Grid, string? Status = null, string? MatchType = null, string? SupplierId = null, string? Search = null, string? Queue = null)
    : IQuery<GridResult<InvoiceMatchRunDto>>;
