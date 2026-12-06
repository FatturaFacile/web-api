// <copyright file="ListInvoicePaymentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Lists the payments recorded against an invoice, oldest first ("GET /api/v1/sales/invoices/{id}/payments").
/// </summary>
/// <param name="InvoiceId">The invoice identifier.</param>
public sealed record ListInvoicePaymentsQuery(Guid InvoiceId) : IQuery<IReadOnlyList<InvoicePaymentDto>>;
