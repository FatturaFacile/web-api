// <copyright file="InvoiceInstallmentsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// The payment schedule of an invoice ("GET /api/v1/invoicing/invoices/{id}/installments").
/// </summary>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="Currency">The currency of the invoice.</param>
/// <param name="Installments">The installments, earliest first.</param>
public sealed record InvoiceInstallmentsDto(Guid InvoiceId, string Currency, IReadOnlyList<InvoiceInstallmentDto> Installments);
