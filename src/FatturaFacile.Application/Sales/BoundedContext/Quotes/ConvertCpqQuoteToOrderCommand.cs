// <copyright file="ConvertCpqQuoteToOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BoundedContext.Quotes;

/// <summary>
/// Converts a signed CPQ quote into a sales order in one step ("POST /api/v1/sales-bounded-context/quotes/{id}/convert-to-order").
/// </summary>
/// <param name="Id">The quote.</param>
public sealed record ConvertCpqQuoteToOrderCommand(Guid Id) : ICommand<SbcCpqQuoteDto>, ITransactionalRequest;
