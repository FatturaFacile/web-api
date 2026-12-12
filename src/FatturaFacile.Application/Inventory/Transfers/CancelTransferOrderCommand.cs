// <copyright file="CancelTransferOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// Cancels a transfer order that did not ship yet (the legacy "TransferOrderController::cancel"): a draft or approved order, which never
/// moved stock.
/// </summary>
/// <param name="Id">The order.</param>
public sealed record CancelTransferOrderCommand(Guid Id) : ICommand<TransferOrderDto>, ITransactionalRequest;
