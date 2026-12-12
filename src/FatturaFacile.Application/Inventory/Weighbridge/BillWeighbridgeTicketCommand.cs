// <copyright file="BillWeighbridgeTicketCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Weighbridge;

/// <summary>
/// Bills a closed ticket on a delivery note line, in kg, tonnes or cubic metres.
/// </summary>
public sealed record BillWeighbridgeTicketCommand : ICommand<WeighbridgeTicketDto>, ITransactionalRequest
{
    /// <summary>Gets the ticket.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the delivery note line (required).</summary>
    public Optional<Guid?> DeliveryNoteItemId { get; init; }

    /// <summary>Gets the billing unit: "kg", "t" or "m3" (required).</summary>
    public Optional<string?> BillingUom { get; init; }

    /// <summary>Gets the density of the load in kg/m3 (required for "m3", greater than zero).</summary>
    public Optional<decimal?> DensityKgM3 { get; init; }
}
