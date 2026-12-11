// <copyright file="ReserveSalesOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Outbound;

/// <summary>
/// Reserves the stock of a sales order in a warehouse (the legacy "OutboundController::reserve").
/// </summary>
/// <param name="Id">The sales order.</param>
public sealed record ReserveSalesOrderCommand(Guid Id) : ICommand<SalesOrderAutoReservationDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the warehouse to take the stock from (required).
    /// </summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>
    /// Gets the moment the reservations lapse (after now).
    /// </summary>
    public Optional<DateTime?> ExpiresAt { get; init; }
}
