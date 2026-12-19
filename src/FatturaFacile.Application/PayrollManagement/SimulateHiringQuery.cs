// <copyright file="SimulateHiringQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Simulates the pay and the cost of a hire from an annual gross salary or a target net salary.</summary>
public sealed record SimulateHiringQuery : IQuery<HiringSimulationDto>
{
    /// <summary>Gets the first year that can be simulated.</summary>
    public const int MinimumYear = 2000;

    /// <summary>Gets the last year that can be simulated.</summary>
    public const int MaximumYear = 2100;

    /// <summary>Gets the largest annual gross salary.</summary>
    public const decimal MaximumAnnualGross = 100_000_000m;

    /// <summary>Gets the largest target net salary.</summary>
    public const decimal MaximumTargetNet = 10_000_000m;

    /// <summary>Gets the year of the rates.</summary>
    public Optional<int?> Year { get; init; }

    /// <summary>Gets the annual gross salary.</summary>
    public Optional<decimal?> AnnualGross { get; init; }

    /// <summary>Gets the net salary of an installment to reach.</summary>
    public Optional<decimal?> TargetNetMonthly { get; init; }

    /// <summary>Gets the date of birth.</summary>
    public Optional<DateTime?> DateOfBirth { get; init; }

    /// <summary>Gets the share of a full time job, up to 1.</summary>
    public Optional<decimal?> FteRatio { get; init; }

    /// <summary>Gets the number of installments of the year, 12 to 14.</summary>
    public Optional<int?> SalaryInstallmentsPerYear { get; init; }

    /// <summary>Gets the rate of the withholding tax in percent.</summary>
    public Optional<decimal?> WithholdingTaxRatePercent { get; init; }

    /// <summary>Gets the rate of the pension fund contribution of the employee in percent of the insured salary.</summary>
    public Optional<decimal?> PensionFundEmployeeRatePercent { get; init; }

    /// <summary>Gets the country of residence.</summary>
    public Optional<string?> ResidenceCountry { get; init; }
}
