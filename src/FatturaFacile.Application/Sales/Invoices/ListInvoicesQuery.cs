// <copyright file="ListInvoicesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CustomFields;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Lists the invoices of the active tenant with the grid protocol ("GET /api/v1/sales/invoices"), newest document date
/// first.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="PaymentStatus">The exact payment status filter, or <see langword="null"/>.</param>
/// <param name="Jurisdiction">The jurisdiction filter (case-insensitive), or <see langword="null"/>.</param>
/// <param name="Search">The text searched in the number and in the name of the customer, or <see langword="null"/>.</param>
/// <param name="CustomFields">The custom field filters and sort.</param>
public sealed record ListInvoicesQuery(GridRequest Grid, string? PaymentStatus = null, string? Jurisdiction = null, string? Search = null, CustomFieldListQuery? CustomFields = null)
    : IQuery<GridResult<InvoiceDto>>;
