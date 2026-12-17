// <copyright file="AmendedContract.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>Builds the contract that replaces the active one.</summary>
public static class AmendedContract
{
    /// <summary>Carries over the values of the previous contract and applies the sent ones.</summary>
    /// <param name="command">The amendment.</param>
    /// <param name="employee">The employee.</param>
    /// <param name="previous">The active contract, if any.</param>
    /// <param name="start">The first day of the new contract.</param>
    /// <returns>The new contract.</returns>
    public static EmploymentContract From(RecordAmendmentCommand command, Employee employee, EmploymentContract? previous, DateOnly start)
    {
        ArgumentNullException.ThrowIfNull(command);
        ArgumentNullException.ThrowIfNull(employee);
        var contract = Carry(employee, previous);
        contract.EmployeeId = employee.Id;
        contract.StartDate = start;
        contract.ContractNumber = command.ContractNumber.Or(fallback: null)
            ?? string.Create(CultureInfo.InvariantCulture, $"CTR-{employee.EmployeeNumber}-{start:yyyyMMdd}");
        Terms(command, contract);
        Pay(command, contract);
        Country(command, contract);
        return contract;
    }

    private static EmploymentContract Carry(Employee employee, EmploymentContract? previous) => previous is null
        ? new EmploymentContract
        {
            BaseAnnualSalary = employee.BaseAnnualSalary,
            HourlyRate = HrPay.HourlyRate(employee.BaseAnnualSalary),
            LoadedHourlyCost = HrPay.LoadedHourlyCost(employee.BaseAnnualSalary),
            Currency = employee.Currency,
            JobTitle = "Specialist",
            JobGradeId = employee.JobGradeId,
        }
        : new EmploymentContract
        {
            ContractType = previous.ContractType,
            JobTitle = previous.JobTitle,
            JobGradeId = previous.JobGradeId,
            WeeklyHours = previous.WeeklyHours,
            FtePercentage = previous.FtePercentage,
            BaseAnnualSalary = previous.BaseAnnualSalary,
            MonthlyGrossSalary = previous.MonthlyGrossSalary,
            HourlyRate = previous.HourlyRate,
            LoadedHourlyCost = previous.LoadedHourlyCost,
            Currency = previous.Currency,
            CollectiveAgreement = previous.CollectiveAgreement,
            LevelCode = previous.LevelCode,
            NoticePeriodValue = previous.NoticePeriodValue,
            NoticePeriodUnit = previous.NoticePeriodUnit,
            NoticePeriodEmployerValue = previous.NoticePeriodEmployerValue,
            NoticePeriodEmployerUnit = previous.NoticePeriodEmployerUnit,
            NoticePeriodEmployeeValue = previous.NoticePeriodEmployeeValue,
            NoticePeriodEmployeeUnit = previous.NoticePeriodEmployeeUnit,
            NoticePeriodBasis = previous.NoticePeriodBasis,
            InstallmentsPerYear = previous.InstallmentsPerYear,
            WorkLocation = previous.WorkLocation,
            ChWithholdingTaxApplicable = previous.ChWithholdingTaxApplicable,
            ChQuellensteuerTariffCode = previous.ChQuellensteuerTariffCode,
            ChBvgLppPlan = previous.ChBvgLppPlan,
            ChUvgLaaCategory = previous.ChUvgLaaCategory,
            ChKtgIjmRate = previous.ChKtgIjmRate,
            ItTfrDestination = previous.ItTfrDestination,
            ItInpsMatricola = previous.ItInpsMatricola,
            ItInailPatCode = previous.ItInailPatCode,
            ItIrpefMunicipalSurchargeRate = previous.ItIrpefMunicipalSurchargeRate,
        };

    private static void Terms(RecordAmendmentCommand command, EmploymentContract contract)
    {
        contract.ContractType = command.ContractType.Or(fallback: null) ?? contract.ContractType;
        contract.FtePercentage = command.FtePercentage.Or(fallback: null) ?? contract.FtePercentage;
        contract.WeeklyHours = command.WeeklyHours.Or(fallback: null) ?? contract.WeeklyHours;
        contract.WorkLocation = command.WorkLocation.Or(contract.WorkLocation);
        contract.CollectiveAgreement = command.ItCcnlName.Or(contract.CollectiveAgreement);
        contract.LevelCode = command.ItCcnlLevel.Or(contract.LevelCode);
        contract.InstallmentsPerYear = command.InstalmentsCount.Or(fallback: null) ?? contract.InstallmentsPerYear;
    }

    private static void Pay(RecordAmendmentCommand command, EmploymentContract contract)
    {
        contract.Currency = command.Currency.Or(fallback: null) ?? contract.Currency;
        if (command.BaseAnnualSalary.Or(fallback: null) is { } salary && salary != contract.BaseAnnualSalary)
        {
            contract.BaseAnnualSalary = salary;
            contract.MonthlyGrossSalary = null;
            contract.HourlyRate = HrPay.HourlyRate(salary);
            contract.LoadedHourlyCost = HrPay.LoadedHourlyCost(salary);
        }

        contract.MonthlyGrossSalary = command.MonthlyGrossSalary.Or(contract.MonthlyGrossSalary);
        contract.HourlyRate = command.HourlyRate.Or(fallback: null) ?? contract.HourlyRate;
    }

    private static void Country(RecordAmendmentCommand command, EmploymentContract contract)
    {
        contract.ChWithholdingTaxApplicable = command.ChWithholdingTaxApplicable.Or(fallback: null) ?? contract.ChWithholdingTaxApplicable;
        contract.ChQuellensteuerTariffCode = command.ChQuellensteuerTariffCode.Or(contract.ChQuellensteuerTariffCode);
        contract.ChBvgLppPlan = command.ChBvgLppPlan.Or(contract.ChBvgLppPlan);
        contract.ChUvgLaaCategory = command.ChUvgLaaCategory.Or(contract.ChUvgLaaCategory);
        contract.ChKtgIjmRate = command.ChKtgIjmRate.Or(contract.ChKtgIjmRate);
        contract.ItTfrDestination = command.ItTfrDestination.Or(contract.ItTfrDestination);
        contract.ItInpsMatricola = command.ItInpsMatricola.Or(contract.ItInpsMatricola);
        contract.ItInailPatCode = command.ItInailPatCode.Or(contract.ItInailPatCode);
        contract.ItIrpefMunicipalSurchargeRate = command.ItIrpefMunicipalSurchargeRate.Or(contract.ItIrpefMunicipalSurchargeRate);
    }
}
