// <copyright file="ListProcurementOrdersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Lists the purchase orders of the procurement module with their supplier and lines, newest first.
/// </summary>
/// <param name="Grid">The grid request (page, per page, filters, sorting, values).</param>
/// <param name="Status">The status to keep.</param>
/// <param name="SupplierId">The supplier to keep.</param>
/// <param name="Search">The text to find in the numbers and the notes.</param>
/// <param name="Sort">The legacy sort (a column, "-" for descending): created_at, po_number, total_amount, date or expected_delivery_date.</param>
public sealed record ListProcurementOrdersQuery(GridRequest Grid, string? Status = null, string? SupplierId = null, string? Search = null, string? Sort = null)
    : IQuery<GridResult<PurchaseOrderDto>>;
