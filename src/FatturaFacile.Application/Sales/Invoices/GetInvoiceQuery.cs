// <copyright file="GetInvoiceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Gets an invoice with its customer summary and its lines ("GET /api/v1/sales/invoices/{id}").
/// </summary>
/// <param name="Id">The invoice identifier.</param>
public sealed record GetInvoiceQuery(Guid Id) : IQuery<InvoiceDto>;
