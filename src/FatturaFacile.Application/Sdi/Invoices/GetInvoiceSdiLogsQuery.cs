// <copyright file="GetInvoiceSdiLogsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sdi.Invoices;

/// <summary>
/// Reads the SDI exchanges of an invoice.
/// </summary>
/// <param name="InvoiceId">The invoice.</param>
public sealed record GetInvoiceSdiLogsQuery(Guid InvoiceId) : IQuery<InvoiceSdiLogsDto>;
