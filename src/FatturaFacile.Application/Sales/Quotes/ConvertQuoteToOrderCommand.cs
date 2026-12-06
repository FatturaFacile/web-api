// <copyright file="ConvertQuoteToOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Converts a quote into a confirmed sales order ("POST /api/v1/sales/quotes/{id}/convert-to-order").
/// </summary>
/// <param name="Id">The quote to convert.</param>
public sealed record ConvertQuoteToOrderCommand(Guid Id) : ICommand<QuoteConversionOutcome>, ITransactionalRequest;
