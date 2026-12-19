// <copyright file="TravelMileageRate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Travel;

/// <summary>The reimbursement per kilometre of a company for a jurisdiction, year and vehicle type.</summary>
public sealed class TravelMileageRate : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the jurisdiction (see <see cref="TravelJurisdictions"/>).</summary>
    public string Jurisdiction { get; set; } = TravelJurisdictions.Italy;

    /// <summary>Gets or sets the year.</summary>
    public int Year { get; set; }

    /// <summary>Gets or sets the vehicle type (see <see cref="TravelVehicleTypes"/>).</summary>
    public string VehicleType { get; set; } = TravelVehicleTypes.Car;

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the reimbursement per kilometre.</summary>
    public decimal RatePerKm { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
