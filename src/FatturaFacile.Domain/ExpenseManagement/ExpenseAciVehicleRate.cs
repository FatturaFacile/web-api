// <copyright file="ExpenseAciVehicleRate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ExpenseManagement;

/// <summary>The cost per kilometre of a vehicle (ACI table for Italy, TCS table for Switzerland); a row without tenant is shared.</summary>
public sealed class ExpenseAciVehicleRate : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the source table (see <see cref="ExpenseCalculationSources"/>).</summary>
    public string Source { get; set; } = ExpenseCalculationSources.ItAciTable;

    /// <summary>Gets or sets the code of the vehicle.</summary>
    public string VehicleCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the make and model.</summary>
    public string MakeModel { get; set; } = string.Empty;

    /// <summary>Gets or sets the fuel.</summary>
    public string? Fuel { get; set; }

    /// <summary>Gets or sets the class of the vehicle.</summary>
    public string? VehicleClass { get; set; }

    /// <summary>Gets or sets the yearly kilometres the rate applies to.</summary>
    public int AnnualKmBracket { get; set; } = 15000;

    /// <summary>Gets or sets the cost per kilometre.</summary>
    public decimal RatePerKm { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the label of the period the rate was published for.</summary>
    public string RatePeriod { get; set; } = string.Empty;

    /// <summary>Gets or sets the first day the rate applies.</summary>
    public DateOnly ValidFrom { get; set; }

    /// <summary>Gets or sets the last day the rate applies.</summary>
    public DateOnly? ValidTo { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
