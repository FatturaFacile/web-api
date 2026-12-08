// <copyright file="GetInvoiceEbillQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// The eBill lifecycle of an invoice.
/// </summary>
/// <param name="InvoiceId">The invoice.</param>
public sealed record GetInvoiceEbillQuery(Guid InvoiceId) : IRequest<InvoiceEbillDto>;
