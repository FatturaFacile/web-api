// <copyright file="CancelPickListCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// Cancels a pick list and frees the stock of every stop not yet picked.
/// </summary>
/// <param name="Id">The pick list.</param>
public sealed record CancelPickListCommand(Guid Id) : ICommand<StockPickListDto>, ITransactionalRequest;
