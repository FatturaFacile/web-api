// <copyright file="ReleaseSalesOrderReservationsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Outbound;

/// <summary>
/// Releases every stock reservation of a sales order (the legacy "OutboundController::releaseReservations").
/// </summary>
/// <param name="Id">The sales order.</param>
public sealed record ReleaseSalesOrderReservationsCommand(Guid Id) : ICommand<ReleasedReservationsDto>, ITransactionalRequest;
