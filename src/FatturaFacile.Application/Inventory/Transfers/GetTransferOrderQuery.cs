// <copyright file="GetTransferOrderQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// Gets a transfer order with its lines (the legacy "TransferOrderController::show").
/// </summary>
/// <param name="Id">The order.</param>
public sealed record GetTransferOrderQuery(Guid Id) : IQuery<TransferOrderDto>;
