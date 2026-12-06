// <copyright file="ListSupplierInvoiceLinesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Purchases.SupplierInvoices;

/// <summary>
/// Lists the lines of a received document in line order ("GET /api/v1/purchases/supplier-invoices/{id}/lines"); documents
/// received before the lines were stored have none.
/// </summary>
/// <param name="Id">The document identifier.</param>
public sealed record ListSupplierInvoiceLinesQuery(Guid Id) : IQuery<IReadOnlyList<PassiveInvoiceLineDto>>;
