// <copyright file="ReleaseStockReservationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Reservations;

/// <summary>
/// Releases a stock reservation and gives its stock back (the legacy "StockReservationController::release").
/// </summary>
/// <param name="Id">The reservation.</param>
public sealed record ReleaseStockReservationCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
