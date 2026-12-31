// <copyright file="SaveAdrVehicleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Creates or updates a vehicle profile.</summary>
public sealed record SaveAdrVehicleCommand : ICommand<AdrVehicleProfileDto>, ITransactionalRequest
{
    /// <summary>Gets the Id value.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the FleetVehicleId value.</summary>
    public Optional<Guid?> FleetVehicleId { get; init; }

    /// <summary>Gets the LicensePlate value.</summary>
    public Optional<string?> LicensePlate { get; init; }

    /// <summary>Gets the HasOrangePlates value.</summary>
    public Optional<bool?> HasOrangePlates { get; init; }

    /// <summary>Gets the HasAdrEquipmentKit value.</summary>
    public Optional<bool?> HasAdrEquipmentKit { get; init; }

    /// <summary>Gets the AdrVehicleCertificateExpiry value.</summary>
    public Optional<DateOnly?> AdrVehicleCertificateExpiry { get; init; }

    /// <summary>Gets the TunnelPermitCategory value.</summary>
    public Optional<string?> TunnelPermitCategory { get; init; }
}
