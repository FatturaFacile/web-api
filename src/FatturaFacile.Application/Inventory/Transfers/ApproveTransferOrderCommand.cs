// <copyright file="ApproveTransferOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// Signs off a draft transfer order (the legacy "TransferOrderController::approve"): only an approved order can be shipped.
/// </summary>
/// <param name="Id">The order.</param>
public sealed record ApproveTransferOrderCommand(Guid Id) : ICommand<TransferOrderDto>, ITransactionalRequest;
