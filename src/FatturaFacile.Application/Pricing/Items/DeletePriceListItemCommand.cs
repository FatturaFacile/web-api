// <copyright file="DeletePriceListItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Pricing.Items;

/// <summary>
/// Deletes an item of a price list ("DELETE /api/v1/pricing/price-lists/{listId}/items/{id}"); the deletion is written in the
/// price history.
/// </summary>
/// <param name="ListId">The price list.</param>
/// <param name="Id">The item.</param>
public sealed record DeletePriceListItemCommand(Guid ListId, Guid Id) : ICommand<Unit>, ITransactionalRequest;
