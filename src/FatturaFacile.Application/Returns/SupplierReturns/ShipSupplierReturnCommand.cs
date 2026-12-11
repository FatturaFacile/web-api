// <copyright file="ShipSupplierReturnCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// Ships a draft return: its lines leave the warehouse through the stock ledger ("POST /api/v1/returns/supplier-returns/{id}/ship").
/// </summary>
public sealed record ShipSupplierReturnCommand : ICommand<SupplierReturnDto>, ITransactionalRequest
{
    /// <summary>Gets the return.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the warehouse the goods leave (default the one of the return, else the primary one).</summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>Gets the carrier.</summary>
    public Optional<string?> Carrier { get; init; }

    /// <summary>Gets the tracking number.</summary>
    public Optional<string?> TrackingNumber { get; init; }
}
