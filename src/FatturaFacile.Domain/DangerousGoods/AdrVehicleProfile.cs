// <copyright file="AdrVehicleProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DangerousGoods;

/// <summary>The ADR equipment of a vehicle.</summary>
public sealed class AdrVehicleProfile : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the fleet vehicle.</summary>
    public Guid? FleetVehicleId { get; set; }

    /// <summary>Gets or sets the license plate.</summary>
    public string LicensePlate { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the vehicle has orange plates.</summary>
    public bool HasOrangePlates { get; set; }

    /// <summary>Gets or sets a value indicating whether the vehicle has the ADR equipment kit.</summary>
    public bool HasAdrEquipmentKit { get; set; }

    /// <summary>Gets or sets the expiry of the vehicle certificate.</summary>
    public DateOnly? AdrVehicleCertificateExpiry { get; set; }

    /// <summary>Gets or sets the tunnel category the vehicle may travel.</summary>
    public string? TunnelPermitCategory { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
