// <copyright file="EmploymentContract.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>An employment contract of an employee.</summary>
public sealed class EmploymentContract : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the contract number, unique within the tenant.</summary>
    public string ContractNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the contract type.</summary>
    public string ContractType { get; set; } = "permanent";

    /// <summary>Gets or sets the job title.</summary>
    public string JobTitle { get; set; } = string.Empty;

    /// <summary>Gets or sets the job grade.</summary>
    public Guid? JobGradeId { get; set; }

    /// <summary>Gets or sets the first day of the contract.</summary>
    public DateOnly StartDate { get; set; }

    /// <summary>Gets or sets the last day of the contract.</summary>
    public DateOnly? EndDate { get; set; }

    /// <summary>Gets or sets the end of the probation period.</summary>
    public DateOnly? ProbationEndDate { get; set; }

    /// <summary>Gets or sets the contractual weekly hours.</summary>
    public decimal WeeklyHours { get; set; } = 40m;

    /// <summary>Gets or sets the full-time equivalent percentage.</summary>
    public decimal FtePercentage { get; set; } = 100m;

    /// <summary>Gets or sets the gross annual salary.</summary>
    public decimal BaseAnnualSalary { get; set; }

    /// <summary>Gets or sets the gross hourly rate.</summary>
    public decimal HourlyRate { get; set; }

    /// <summary>Gets or sets the hourly cost including employer contributions.</summary>
    public decimal LoadedHourlyCost { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the contract status.</summary>
    public string Status { get; set; } = "active";

    /// <summary>Gets or sets a value indicating whether this is the contract in force.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets the name of the collective agreement.</summary>
    public string? CollectiveAgreement { get; set; }

    /// <summary>Gets or sets the level of the collective agreement.</summary>
    public string? LevelCode { get; set; }

    /// <summary>Gets or sets the contract that replaced this one.</summary>
    public Guid? SupersededByContractId { get; set; }

    /// <summary>Gets or sets the free terms as JSON.</summary>
    public string? Terms { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets the notice period used when no party specific one is stated.</summary>
    public int? NoticePeriodValue { get; set; }

    /// <summary>Gets or sets the unit of the notice period: months, weeks or days.</summary>
    public string? NoticePeriodUnit { get; set; }

    /// <summary>Gets or sets the notice period of the employer.</summary>
    public int? NoticePeriodEmployerValue { get; set; }

    /// <summary>Gets or sets the unit of the employer notice period.</summary>
    public string? NoticePeriodEmployerUnit { get; set; }

    /// <summary>Gets or sets the notice period of the employee.</summary>
    public int? NoticePeriodEmployeeValue { get; set; }

    /// <summary>Gets or sets the unit of the employee notice period.</summary>
    public string? NoticePeriodEmployeeUnit { get; set; }

    /// <summary>Gets or sets the legal basis of the notice period.</summary>
    public string? NoticePeriodBasis { get; set; }

    /// <summary>Gets or sets the end of the notice after a termination.</summary>
    public DateOnly? NoticeEndDate { get; set; }

    /// <summary>Gets or sets the salary installments per year.</summary>
    public int InstallmentsPerYear { get; set; } = 12;

    /// <summary>Gets or sets the monthly gross salary.</summary>
    public decimal? MonthlyGrossSalary { get; set; }

    /// <summary>Gets or sets the place of work.</summary>
    public string? WorkLocation { get; set; }

    /// <summary>Gets or sets a value indicating whether Swiss withholding tax applies.</summary>
    public bool ChWithholdingTaxApplicable { get; set; }

    /// <summary>Gets or sets the withholding tax tariff code.</summary>
    public string? ChQuellensteuerTariffCode { get; set; }

    /// <summary>Gets or sets the pension plan.</summary>
    public string? ChBvgLppPlan { get; set; }

    /// <summary>Gets or sets the accident insurance category.</summary>
    public string? ChUvgLaaCategory { get; set; }

    /// <summary>Gets or sets the daily sickness benefit rate.</summary>
    public decimal? ChKtgIjmRate { get; set; }

    /// <summary>Gets or sets the destination of the severance fund.</summary>
    public string? ItTfrDestination { get; set; }

    /// <summary>Gets or sets the INPS registration number.</summary>
    public string? ItInpsMatricola { get; set; }

    /// <summary>Gets or sets the INAIL position code.</summary>
    public string? ItInailPatCode { get; set; }

    /// <summary>Gets or sets the municipal income tax surcharge rate.</summary>
    public decimal? ItIrpefMunicipalSurchargeRate { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
