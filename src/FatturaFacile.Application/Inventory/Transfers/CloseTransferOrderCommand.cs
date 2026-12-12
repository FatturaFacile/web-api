// <copyright file="CloseTransferOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// Closes a fully received transfer order (the legacy "TransferOrderController::close"); an order with discrepancies closes with the
/// last resolution instead.
/// </summary>
/// <param name="Id">The order.</param>
public sealed record CloseTransferOrderCommand(Guid Id) : ICommand<TransferOrderDto>, ITransactionalRequest;
