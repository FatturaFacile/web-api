// <copyright file="DeleteWarehouseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Deletes a warehouse that holds no stock (the legacy "WarehouseController::destroy"); the primary warehouse cannot be deleted.
/// </summary>
/// <param name="Id">The warehouse.</param>
public sealed record DeleteWarehouseCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
