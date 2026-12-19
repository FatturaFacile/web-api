// <copyright file="TravelPerDiemDay.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Travel;

/// <summary>
/// The per-diem calculation of one calendar day of a trip. The rate is snapshotted in the amounts, so changing the rate table
/// later never alters a day that was already calculated.
/// </summary>
public sealed class TravelPerDiemDay : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the trip.</summary>
    public Guid TripId { get; set; }

    /// <summary>Gets or sets the rate the day was calculated with.</summary>
    public Guid? RateId { get; set; }

    /// <summary>Gets or sets the calendar day.</summary>
    public DateOnly Day { get; set; }

    /// <summary>Gets or sets the hours the employee is away on the day.</summary>
    public decimal HoursAway { get; set; }

    /// <summary>Gets or sets the share of the daily amount the day counts for (0, 0.5 or 1).</summary>
    public decimal DayFactor { get; set; }

    /// <summary>Gets or sets a value indicating whether the employer provides the breakfast.</summary>
    public bool BreakfastProvided { get; set; }

    /// <summary>Gets or sets a value indicating whether the employer provides the lunch.</summary>
    public bool LunchProvided { get; set; }

    /// <summary>Gets or sets a value indicating whether the employer provides the dinner.</summary>
    public bool DinnerProvided { get; set; }

    /// <summary>Gets or sets a value indicating whether the employer provides the lodging.</summary>
    public bool LodgingProvided { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the allowance before the deductions.</summary>
    public decimal GrossAmount { get; set; }

    /// <summary>Gets or sets the deduction for the meals and the lodging provided.</summary>
    public decimal DeductionAmount { get; set; }

    /// <summary>Gets or sets the allowance after the deductions.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the tax-free part of the allowance.</summary>
    public decimal TaxFreeAmount { get; set; }

    /// <summary>Gets or sets the taxable part of the allowance (what payroll adds to the pay).</summary>
    public decimal TaxableAmount { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
