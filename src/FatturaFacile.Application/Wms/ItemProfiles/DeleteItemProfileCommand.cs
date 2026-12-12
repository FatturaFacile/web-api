// <copyright file="DeleteItemProfileCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Wms.ItemProfiles;

/// <summary>
/// Resets the logistic profile of a stock item ("DELETE /api/v1/wms/packing/item-profiles/{id}"): the item goes back to no dimensions and stackable.
/// </summary>
/// <param name="StockItemId">The stock item.</param>
public sealed record DeleteItemProfileCommand(Guid StockItemId) : ICommand<Unit>, ITransactionalRequest;
