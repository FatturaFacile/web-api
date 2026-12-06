// <copyright file="ConvertProformaCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Turns a proforma into an invoice with its own number, linked to the proforma
/// ("POST /api/v1/sales/invoices/{id}/convert-proforma"): the customer, currency, VAT regime and payment details carry over.
/// </summary>
/// <param name="Id">The proforma identifier.</param>
public sealed record ConvertProformaCommand(Guid Id) : ICommand<InvoiceDto>, ITransactionalRequest;
