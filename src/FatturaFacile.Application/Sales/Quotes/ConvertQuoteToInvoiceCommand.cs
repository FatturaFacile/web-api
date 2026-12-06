// <copyright file="ConvertQuoteToInvoiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Invoices a quote directly ("POST /api/v1/sales/quotes/{id}/invoice").
/// </summary>
/// <param name="Id">The quote to invoice.</param>
public sealed record ConvertQuoteToInvoiceCommand(Guid Id) : ICommand<QuoteConversionOutcome>, ITransactionalRequest;
