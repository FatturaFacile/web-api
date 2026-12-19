// <copyright file="LmEntitlementPolicy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.LeaveManagement;

/// <summary>
/// The entitlement, accrual, carry-over, waiting period, comporto and art. 329a and 329b CO rules of a leave type and country.
/// The Laravel table "lm_leave_entitlement_policies".
/// </summary>
public sealed class LmEntitlementPolicy : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique in the company.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the country.</summary>
    public string Country { get; set; } = LmCountries.Switzerland;

    /// <summary>Gets or sets the leave type code.</summary>
    public string LeaveType { get; set; } = string.Empty;

    /// <summary>Gets or sets the collective agreement or contract the policy comes from.</summary>
    public string? CcnlOrContractRef { get; set; }

    /// <summary>Gets or sets the unit of the balances.</summary>
    public string UnitMode { get; set; } = LmUnitModes.Days;

    /// <summary>Gets or sets the entitlement of a year.</summary>
    public decimal AnnualEntitlement { get; set; } = 20m;

    /// <summary>Gets or sets the entitlement up to the age of twenty.</summary>
    public decimal? AnnualEntitlementUnder20 { get; set; }

    /// <summary>Gets or sets the entitlement from the age of fifty.</summary>
    public decimal? AnnualEntitlementOver50 { get; set; }

    /// <summary>Gets or sets the hours of a working day.</summary>
    public decimal HoursPerWorkday { get; set; } = 8m;

    /// <summary>Gets or sets how often the entitlement accrues.</summary>
    public string AccrualFrequency { get; set; } = LmAccrualFrequencies.Monthly;

    /// <summary>Gets or sets a value indicating whether the accrual follows the full-time equivalent.</summary>
    public bool ProrateByFte { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether the months of hiring and termination accrue in part.</summary>
    public bool ProrateHireTermination { get; set; } = true;

    /// <summary>Gets or sets the days to work in a month for the month to accrue in full (Italy).</summary>
    public int MinDaysWorkedInMonthForAccrual { get; set; } = 15;

    /// <summary>Gets or sets the most that is carried over to the next year.</summary>
    public decimal? MaxCarryOver { get; set; }

    /// <summary>Gets or sets the months after which the carried over balance expires.</summary>
    public int? ExpirationMonths { get; set; }

    /// <summary>Gets or sets a value indicating whether the Italian eighteen month alert applies.</summary>
    public bool Inps18MonthAlertEnabled { get; set; }

    /// <summary>Gets or sets a value indicating whether a request needs approval.</summary>
    public bool RequiresApproval { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether a request needs a medical certificate.</summary>
    public bool RequiresMedicalCertificate { get; set; }

    /// <summary>Gets or sets a value indicating whether a request needs the INPS protocol.</summary>
    public bool RequiresInpsPuc { get; set; }

    /// <summary>Gets or sets the days before the indemnity starts.</summary>
    public int WaitingPeriodDays { get; set; }

    /// <summary>Gets or sets the share of the pay the employer keeps paying, in percent.</summary>
    public decimal EmployerIndemnityPercent { get; set; } = 100m;

    /// <summary>Gets or sets the share of the pay the insurer pays, in percent.</summary>
    public decimal InsurerIndemnityPercent { get; set; }

    /// <summary>Gets or sets the share of the pay the insurer pays in the second tier, in percent.</summary>
    public decimal? InsurerIndemnityPercentTier2 { get; set; }

    /// <summary>Gets or sets the sick days of the comporto ceiling.</summary>
    public int? ComportoMaxDays { get; set; }

    /// <summary>Gets or sets the months of the comporto window.</summary>
    public int ComportoWindowMonths { get; set; } = 12;

    /// <summary>Gets or sets the months of absence that do not reduce the Swiss vacation.</summary>
    public int ChCurtailmentGraceMonths { get; set; } = 1;

    /// <summary>Gets or sets a value indicating whether the Swiss vacation curtailment applies.</summary>
    public bool ChCurtailmentEnabled { get; set; }

    /// <summary>Gets or sets the days a month of law 104 permits.</summary>
    public decimal? Legge104MonthlyDaysLimit { get; set; }

    /// <summary>Gets or sets a value indicating whether the leave is paid.</summary>
    public bool IsPaid { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether the policy is used.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets the free metadata as a JSON object.</summary>
    public string? MetadataJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
