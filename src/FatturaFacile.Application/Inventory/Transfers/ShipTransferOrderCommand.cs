// <copyright file="ShipTransferOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// Ships an approved transfer order (the legacy "TransferOrderController::ship"): every line leaves the source warehouse with the
/// picking strategy of the item and waits on the transit bin of the destination warehouse.
/// </summary>
/// <param name="Id">The order.</param>
public sealed record ShipTransferOrderCommand(Guid Id) : ICommand<TransferOrderDto>, ITransactionalRequest;
