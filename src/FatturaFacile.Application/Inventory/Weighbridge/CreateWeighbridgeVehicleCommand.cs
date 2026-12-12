// <copyright file="CreateWeighbridgeVehicleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Weighbridge;

/// <summary>
/// Creates a vehicle card.
/// </summary>
public sealed record CreateWeighbridgeVehicleCommand : ICommand<WeighbridgeVehicleDto>, ITransactionalRequest
{
    /// <summary>Gets the licence plate (required, at most 30 characters, unique in the tenant).</summary>
    public Optional<string?> LicensePlate { get; init; }

    /// <summary>Gets the card number (at most 50 characters).</summary>
    public Optional<string?> CardNumber { get; init; }

    /// <summary>Gets the owner, a contact.</summary>
    public Optional<Guid?> ContactId { get; init; }

    /// <summary>Gets the stored tare in kg (greater than zero).</summary>
    public Optional<decimal?> StoredTareKg { get; init; }

    /// <summary>Gets the day the tare was recorded.</summary>
    public Optional<DateOnly?> TareRecordedOn { get; init; }

    /// <summary>Gets the notes (at most 2000 characters).</summary>
    public Optional<string?> Notes { get; init; }
}
