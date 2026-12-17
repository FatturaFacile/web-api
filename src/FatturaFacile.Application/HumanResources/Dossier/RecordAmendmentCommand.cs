// <copyright file="RecordAmendmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Contracts;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>Replaces the active contract of an employee; the values not sent are carried over.</summary>
public sealed record RecordAmendmentCommand : ICommand<EmploymentContractDto>, ITransactionalRequest
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the effective date.</summary>
    public Optional<DateOnly?> EffectiveDate { get; init; }

    /// <summary>Gets the change type.</summary>
    public Optional<string?> ChangeType { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>Gets the contract number.</summary>
    public Optional<string?> ContractNumber { get; init; }

    /// <summary>Gets the contract type.</summary>
    public Optional<string?> ContractType { get; init; }

    /// <summary>Gets the fte percentage.</summary>
    public Optional<decimal?> FtePercentage { get; init; }

    /// <summary>Gets the weekly hours.</summary>
    public Optional<decimal?> WeeklyHours { get; init; }

    /// <summary>Gets the base annual salary.</summary>
    public Optional<decimal?> BaseAnnualSalary { get; init; }

    /// <summary>Gets the monthly gross salary.</summary>
    public Optional<decimal?> MonthlyGrossSalary { get; init; }

    /// <summary>Gets the hourly rate.</summary>
    public Optional<decimal?> HourlyRate { get; init; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the work location.</summary>
    public Optional<string?> WorkLocation { get; init; }

    /// <summary>Gets the ch withholding tax applicable.</summary>
    public Optional<bool?> ChWithholdingTaxApplicable { get; init; }

    /// <summary>Gets the ch quellensteuer tariff code.</summary>
    public Optional<string?> ChQuellensteuerTariffCode { get; init; }

    /// <summary>Gets the ch bvg lpp plan.</summary>
    public Optional<string?> ChBvgLppPlan { get; init; }

    /// <summary>Gets the ch uvg laa category.</summary>
    public Optional<string?> ChUvgLaaCategory { get; init; }

    /// <summary>Gets the ch ktg ijm rate.</summary>
    public Optional<decimal?> ChKtgIjmRate { get; init; }

    /// <summary>Gets the it ccnl name.</summary>
    public Optional<string?> ItCcnlName { get; init; }

    /// <summary>Gets the it ccnl level.</summary>
    public Optional<string?> ItCcnlLevel { get; init; }

    /// <summary>Gets the it tfr destination.</summary>
    public Optional<string?> ItTfrDestination { get; init; }

    /// <summary>Gets the it inps matricola.</summary>
    public Optional<string?> ItInpsMatricola { get; init; }

    /// <summary>Gets the it inail pat code.</summary>
    public Optional<string?> ItInailPatCode { get; init; }

    /// <summary>Gets the it irpef municipal surcharge rate.</summary>
    public Optional<decimal?> ItIrpefMunicipalSurchargeRate { get; init; }

    /// <summary>Gets the instalments count.</summary>
    public Optional<int?> InstalmentsCount { get; init; }
}
