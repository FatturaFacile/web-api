// <copyright file="AdrVehicleProfileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>The ADR equipment of a vehicle.</summary>
public sealed record AdrVehicleProfileDto
{
    /// <summary>Gets the Id value.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the FleetVehicleId value.</summary>
    public Guid? FleetVehicleId { get; init; }

    /// <summary>Gets the LicensePlate value.</summary>
    public string LicensePlate { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the HasOrangePlates value.</summary>
    public bool HasOrangePlates { get; init; }

    /// <summary>Gets a value indicating whether the HasAdrEquipmentKit value.</summary>
    public bool HasAdrEquipmentKit { get; init; }

    /// <summary>Gets the AdrVehicleCertificateExpiry value.</summary>
    public DateOnly? AdrVehicleCertificateExpiry { get; init; }

    /// <summary>Gets the TunnelPermitCategory value.</summary>
    public string? TunnelPermitCategory { get; init; }
}
