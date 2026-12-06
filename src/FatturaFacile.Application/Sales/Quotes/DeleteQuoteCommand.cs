// <copyright file="DeleteQuoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Deletes a quote ("DELETE /api/v1/sales/quotes/{id}"); accepted and invoiced quotes cannot be deleted. The number
/// stays used: the series never hands a number out twice.
/// </summary>
/// <param name="Id">The quote identifier.</param>
public sealed record DeleteQuoteCommand(Guid Id) : ICommand<bool>;
