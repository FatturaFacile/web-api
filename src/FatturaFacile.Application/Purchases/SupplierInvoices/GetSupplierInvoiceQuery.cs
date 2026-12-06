// <copyright file="GetSupplierInvoiceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Purchases.SupplierInvoices;

/// <summary>
/// Gets a document received from a supplier ("GET /api/v1/purchases/supplier-invoices/{id}").
/// </summary>
/// <param name="Id">The document identifier.</param>
public sealed record GetSupplierInvoiceQuery(Guid Id) : IQuery<PassiveInvoiceDto>;
