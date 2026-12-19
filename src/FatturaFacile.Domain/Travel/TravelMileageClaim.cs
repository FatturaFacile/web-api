// <copyright file="TravelMileageClaim.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Travel;

/// <summary>
/// A journey with the own vehicle of the employee, reimbursed by kilometre. The rate in force is snapshotted when the claim is
/// saved, so a later change of the rate table never alters it.
/// </summary>
public sealed class TravelMileageClaim : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the trip.</summary>
    public Guid TripId { get; set; }

    /// <summary>Gets or sets the day of the journey.</summary>
    public DateOnly TravelDate { get; set; }

    /// <summary>Gets or sets where the journey starts.</summary>
    public string FromLocation { get; set; } = string.Empty;

    /// <summary>Gets or sets where the journey ends.</summary>
    public string ToLocation { get; set; } = string.Empty;

    /// <summary>Gets or sets the vehicle type (see <see cref="TravelVehicleTypes"/>).</summary>
    public string VehicleType { get; set; } = TravelVehicleTypes.Car;

    /// <summary>Gets or sets a value indicating whether the distance is travelled twice.</summary>
    public bool RoundTrip { get; set; }

    /// <summary>Gets or sets the one-way distance in kilometres.</summary>
    public decimal DistanceKm { get; set; }

    /// <summary>Gets or sets the reimbursement per kilometre in force when the claim was saved.</summary>
    public decimal RatePerKm { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the reimbursed amount.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
