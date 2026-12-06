// <copyright file="ConvertQuoteToDeliveryNoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Ships a quote straight away, without an order ("POST /api/v1/sales/quotes/{id}/delivery-note").
/// </summary>
/// <param name="Id">The quote to ship.</param>
/// <param name="Transport">The transport data.</param>
public sealed record ConvertQuoteToDeliveryNoteCommand(Guid Id, QuoteDeliveryNoteRequest Transport) : ICommand<QuoteConversionOutcome>, ITransactionalRequest;
