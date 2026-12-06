// <copyright file="ListSupplierInvoicesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Purchases.SupplierInvoices;

/// <summary>
/// Lists the documents received from suppliers, newest document date first unless the grid sorts differently
/// ("GET /api/v1/purchases/supplier-invoices" with the three filters, and "GET /api/v1/purchases/passive-invoices" without).
/// </summary>
/// <param name="Grid">The grid parameters.</param>
/// <param name="SupplierId">The exact supplier filter, when any.</param>
/// <param name="DocumentType">The exact document type filter, when any.</param>
/// <param name="PaymentStatus">The exact payment status filter, when any.</param>
public sealed record ListSupplierInvoicesQuery(GridRequest Grid, Guid? SupplierId = null, string? DocumentType = null, string? PaymentStatus = null)
    : IQuery<GridResult<PassiveInvoiceDto>>;
