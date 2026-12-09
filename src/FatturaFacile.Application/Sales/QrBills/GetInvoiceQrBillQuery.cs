// <copyright file="GetInvoiceQrBillQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.QrBills;

/// <summary>
/// Produces the Swiss QR-bill of an invoice.
/// </summary>
/// <param name="InvoiceId">The invoice.</param>
public sealed record GetInvoiceQrBillQuery(Guid InvoiceId) : IQuery<InvoiceQrBillSlipDto>;
