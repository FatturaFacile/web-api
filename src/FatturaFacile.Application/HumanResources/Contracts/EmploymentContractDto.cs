// <copyright file="EmploymentContractDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.HumanResources.Contracts;

/// <summary>An employment contract with its salary components.</summary>
public sealed record EmploymentContractDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the contract number.</summary>
    public string ContractNumber { get; init; } = string.Empty;

    /// <summary>Gets the contract type.</summary>
    public string ContractType { get; init; } = string.Empty;

    /// <summary>Gets the job title.</summary>
    public string JobTitle { get; init; } = string.Empty;

    /// <summary>Gets the job grade.</summary>
    public Guid? JobGradeId { get; init; }

    /// <summary>Gets the collective agreement.</summary>
    public string? CollectiveAgreement { get; init; }

    /// <summary>Gets the level code.</summary>
    public string? LevelCode { get; init; }

    /// <summary>Gets the first day.</summary>
    public DateOnly StartDate { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly? EndDate { get; init; }

    /// <summary>Gets the end of the probation.</summary>
    public DateOnly? ProbationEndDate { get; init; }

    /// <summary>Gets the weekly hours.</summary>
    public decimal WeeklyHours { get; init; }

    /// <summary>Gets the full-time equivalent percentage.</summary>
    public decimal FtePercentage { get; init; }

    /// <summary>Gets the gross annual salary.</summary>
    public decimal BaseAnnualSalary { get; init; }

    /// <summary>Gets the hourly rate.</summary>
    public decimal HourlyRate { get; init; }

    /// <summary>Gets the loaded hourly cost.</summary>
    public decimal LoadedHourlyCost { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the contract is in force.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the replacing contract.</summary>
    public Guid? SupersededByContractId { get; init; }

    /// <summary>Gets the free terms.</summary>
    public JsonElement? Terms { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the notice period.</summary>
    public int? NoticePeriodValue { get; init; }

    /// <summary>Gets the notice unit.</summary>
    public string? NoticePeriodUnit { get; init; }

    /// <summary>Gets the employer notice period.</summary>
    public int? NoticePeriodEmployerValue { get; init; }

    /// <summary>Gets the employer notice unit.</summary>
    public string? NoticePeriodEmployerUnit { get; init; }

    /// <summary>Gets the employee notice period.</summary>
    public int? NoticePeriodEmployeeValue { get; init; }

    /// <summary>Gets the employee notice unit.</summary>
    public string? NoticePeriodEmployeeUnit { get; init; }

    /// <summary>Gets the legal basis of the notice.</summary>
    public string? NoticePeriodBasis { get; init; }

    /// <summary>Gets the end of the notice.</summary>
    public DateOnly? NoticeEndDate { get; init; }

    /// <summary>Gets the salary installments per year.</summary>
    public int InstallmentsPerYear { get; init; }

    /// <summary>Gets the monthly gross salary.</summary>
    public decimal? MonthlyGrossSalary { get; init; }

    /// <summary>Gets the place of work.</summary>
    public string? WorkLocation { get; init; }

    /// <summary>Gets a value indicating whether Swiss withholding tax applies.</summary>
    public bool ChWithholdingTaxApplicable { get; init; }

    /// <summary>Gets the withholding tax tariff code.</summary>
    public string? ChQuellensteuerTariffCode { get; init; }

    /// <summary>Gets the pension plan.</summary>
    public string? ChBvgLppPlan { get; init; }

    /// <summary>Gets the accident insurance category.</summary>
    public string? ChUvgLaaCategory { get; init; }

    /// <summary>Gets the daily sickness benefit rate.</summary>
    public decimal? ChKtgIjmRate { get; init; }

    /// <summary>Gets the destination of the severance fund.</summary>
    public string? ItTfrDestination { get; init; }

    /// <summary>Gets the INPS registration number.</summary>
    public string? ItInpsMatricola { get; init; }

    /// <summary>Gets the INAIL position code.</summary>
    public string? ItInailPatCode { get; init; }

    /// <summary>Gets the municipal income tax surcharge rate.</summary>
    public decimal? ItIrpefMunicipalSurchargeRate { get; init; }

    /// <summary>Gets the salary components.</summary>
    public IReadOnlyList<SalaryComponentDto> SalaryComponents { get; init; } = [];
}
