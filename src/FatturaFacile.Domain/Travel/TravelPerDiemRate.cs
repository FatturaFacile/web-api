// <copyright file="TravelPerDiemRate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Travel;

/// <summary>
/// The daily allowance of a company for a jurisdiction, year and scope, optionally for one destination country. The deductions
/// are percentages of the daily amount for the meals and the lodging the employer provided.
/// </summary>
public sealed class TravelPerDiemRate : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the jurisdiction (see <see cref="TravelJurisdictions"/>).</summary>
    public string Jurisdiction { get; set; } = TravelJurisdictions.Italy;

    /// <summary>Gets or sets the year.</summary>
    public int Year { get; set; }

    /// <summary>Gets or sets the scope (see <see cref="TravelRateScopes"/>).</summary>
    public string Scope { get; set; } = TravelRateScopes.Domestic;

    /// <summary>Gets or sets the destination country (ISO 3166-1 alpha-2), null for the generic row of the scope.</summary>
    public string? Country { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the daily amount.</summary>
    public decimal DailyAmount { get; set; }

    /// <summary>Gets or sets the tax-free daily amount.</summary>
    public decimal? TaxFreeDailyAmount { get; set; }

    /// <summary>Gets or sets the deduction for the lodging the employer provides, in percent.</summary>
    public decimal LodgingDeductionPercent { get; set; }

    /// <summary>Gets or sets the deduction for a breakfast the employer provides, in percent.</summary>
    public decimal BreakfastDeductionPercent { get; set; }

    /// <summary>Gets or sets the deduction for a meal the employer provides, in percent.</summary>
    public decimal MealDeductionPercent { get; set; }

    /// <summary>Gets or sets a value indicating whether every provided meal is deducted (otherwise the meal deduction applies once).</summary>
    public bool DeductEachMeal { get; set; }

    /// <summary>Gets or sets the hours away that make a half day.</summary>
    public int HalfDayMinHours { get; set; } = 8;

    /// <summary>Gets or sets the hours away that make a full day.</summary>
    public int FullDayMinHours { get; set; } = 12;

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
