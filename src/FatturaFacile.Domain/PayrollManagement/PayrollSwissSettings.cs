// <copyright file="PayrollSwissSettings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>The Swiss payroll settings of a company: the contribution rates, the ceilings and the insurers.</summary>
public sealed class PayrollSwissSettings : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The default AHV, IV and EO rate of the employee and of the employer, in percent.</summary>
    public const decimal DefaultAhvRatePercent = 5.3m;

    /// <summary>The default ALV rate of the employee and of the employer, in percent.</summary>
    public const decimal DefaultAlvRatePercent = 1.1m;

    /// <summary>The default annual ceiling of the ALV and UVG salaries.</summary>
    public const decimal DefaultAnnualCeiling = 148_200m;

    /// <summary>The default share of the pension contributions the employer pays, in percent.</summary>
    public const decimal DefaultBvgEmployerSharePercent = 50m;

    /// <summary>The default monthly allowance of a pensioner.</summary>
    public const decimal DefaultPensionerAllowanceMonthly = 1400m;

    /// <summary>The default canton of work.</summary>
    public const string DefaultWorkCanton = "TI";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the AHV rate of the employee, in percent.</summary>
    public decimal AhvEmployeeRatePercent { get; set; } = DefaultAhvRatePercent;

    /// <summary>Gets or sets the AHV rate of the employer, in percent.</summary>
    public decimal AhvEmployerRatePercent { get; set; } = DefaultAhvRatePercent;

    /// <summary>Gets or sets the AHV administration cost rate, in percent.</summary>
    public decimal AhvAdministrationCostPercent { get; set; }

    /// <summary>Gets or sets the ALV rate of the employee, in percent.</summary>
    public decimal AlvEmployeeRatePercent { get; set; } = DefaultAlvRatePercent;

    /// <summary>Gets or sets the ALV rate of the employer, in percent.</summary>
    public decimal AlvEmployerRatePercent { get; set; } = DefaultAlvRatePercent;

    /// <summary>Gets or sets the annual ceiling of the ALV salary.</summary>
    public decimal AlvAnnualCeiling { get; set; } = DefaultAnnualCeiling;

    /// <summary>Gets or sets the annual ceiling of the UVG salary.</summary>
    public decimal UvgAnnualCeiling { get; set; } = DefaultAnnualCeiling;

    /// <summary>Gets or sets the rate of the non-occupational accident insurance paid by the employee, in percent.</summary>
    public decimal NbuEmployeeRatePercent { get; set; }

    /// <summary>Gets or sets the rate of the occupational accident insurance paid by the employer, in percent.</summary>
    public decimal BuEmployerRatePercent { get; set; }

    /// <summary>Gets or sets the rate of the daily sickness insurance paid by the employee, in percent.</summary>
    public decimal KtgEmployeeRatePercent { get; set; }

    /// <summary>Gets or sets the rate of the daily sickness insurance paid by the employer, in percent.</summary>
    public decimal KtgEmployerRatePercent { get; set; }

    /// <summary>Gets or sets the rate of the family allowance fund paid by the employer, in percent.</summary>
    public decimal FakEmployerRatePercent { get; set; }

    /// <summary>Gets or sets the share of the pension contributions the employer pays, in percent.</summary>
    public decimal BvgEmployerSharePercent { get; set; } = DefaultBvgEmployerSharePercent;

    /// <summary>Gets or sets the risk rate of the pension fund, in percent.</summary>
    public decimal BvgRiskRatePercent { get; set; }

    /// <summary>Gets or sets the monthly allowance of a pensioner.</summary>
    public decimal PensionerAllowanceMonthly { get; set; } = DefaultPensionerAllowanceMonthly;

    /// <summary>Gets or sets the default canton of work.</summary>
    public string DefaultCanton { get; set; } = DefaultWorkCanton;

    /// <summary>Gets or sets the AHV member number of the company.</summary>
    public string? AhvMemberNumber { get; set; }

    /// <summary>Gets or sets the accident insurer.</summary>
    public string? UvgInsurer { get; set; }

    /// <summary>Gets or sets the pension fund.</summary>
    public string? BvgInsurer { get; set; }

    /// <summary>Gets or sets the numbers of the company as a withholding tax debtor, as a JSON array of strings.</summary>
    public string WithholdingDebtorNumbers { get; set; } = "[]";

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
