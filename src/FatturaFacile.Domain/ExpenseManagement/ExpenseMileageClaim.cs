// <copyright file="ExpenseMileageClaim.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ExpenseManagement;

/// <summary>The journey and the rate behind a mileage line of an expense report.</summary>
public sealed class ExpenseMileageClaim : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the report.</summary>
    public Guid ExpenseReportId { get; set; }

    /// <summary>Gets or sets the expense line the claim produced.</summary>
    public Guid ExpenseLineId { get; set; }

    /// <summary>Gets or sets the start of the journey.</summary>
    public string OriginAddress { get; set; } = string.Empty;

    /// <summary>Gets or sets the end of the journey.</summary>
    public string DestinationAddress { get; set; } = string.Empty;

    /// <summary>Gets or sets the intermediate stops as a JSON array of addresses.</summary>
    public string? WaypointAddressesJson { get; set; }

    /// <summary>Gets or sets the kilometres charged (doubled for a round trip).</summary>
    public decimal DistanceKm { get; set; }

    /// <summary>Gets or sets a value indicating whether the journey is a round trip.</summary>
    public bool IsRoundTrip { get; set; }

    /// <summary>Gets or sets the vehicle of the employee, when one is registered.</summary>
    public Guid? VehicleId { get; set; }

    /// <summary>Gets or sets the vehicle class of the rate table.</summary>
    public string VehicleClassCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the make and the model of the vehicle.</summary>
    public string? VehicleMakeModel { get; set; }

    /// <summary>Gets or sets the rate per kilometre.</summary>
    public decimal RatePerKm { get; set; }

    /// <summary>Gets or sets the amount to reimburse.</summary>
    public decimal CalculatedAmount { get; set; }

    /// <summary>Gets or sets the origin of the rate (see <see cref="ExpenseCalculationSources"/>).</summary>
    public string CalculationSource { get; set; } = ExpenseCalculationSources.ItAciTable;

    /// <summary>Gets or sets the date the rate applies from.</summary>
    public DateOnly? RateEffectiveDate { get; set; }

    /// <summary>Gets or sets the period of the rate.</summary>
    public string? RatePeriod { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
