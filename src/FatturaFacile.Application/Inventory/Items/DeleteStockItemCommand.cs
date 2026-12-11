// <copyright file="DeleteStockItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Items;

/// <summary>
/// Deletes a stock item that has no stock, no movement and no count line.
/// </summary>
/// <param name="Id">The item.</param>
public sealed record DeleteStockItemCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
