// <copyright file="SavePayrollSwissSettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Changes the Swiss payroll settings of the company; the fields that are absent stay as they are.</summary>
public sealed record SavePayrollSwissSettingsCommand : ICommand<PayrollSwissSettingsDto>, ITransactionalRequest
{
    /// <summary>The highest rate of a contribution, in percent.</summary>
    public const decimal MaximumRatePercent = 20m;

    /// <summary>Gets the AHV rate of the employee.</summary>
    public Optional<decimal?> AhvEmployeeRatePercent { get; init; }

    /// <summary>Gets the AHV rate of the employer.</summary>
    public Optional<decimal?> AhvEmployerRatePercent { get; init; }

    /// <summary>Gets the AHV administration cost rate.</summary>
    public Optional<decimal?> AhvAdministrationCostPercent { get; init; }

    /// <summary>Gets the ALV rate of the employee.</summary>
    public Optional<decimal?> AlvEmployeeRatePercent { get; init; }

    /// <summary>Gets the ALV rate of the employer.</summary>
    public Optional<decimal?> AlvEmployerRatePercent { get; init; }

    /// <summary>Gets the annual ceiling of the ALV salary.</summary>
    public Optional<decimal?> AlvAnnualCeiling { get; init; }

    /// <summary>Gets the annual ceiling of the UVG salary.</summary>
    public Optional<decimal?> UvgAnnualCeiling { get; init; }

    /// <summary>Gets the non-occupational accident rate of the employee.</summary>
    public Optional<decimal?> NbuEmployeeRatePercent { get; init; }

    /// <summary>Gets the occupational accident rate of the employer.</summary>
    public Optional<decimal?> BuEmployerRatePercent { get; init; }

    /// <summary>Gets the daily sickness rate of the employee.</summary>
    public Optional<decimal?> KtgEmployeeRatePercent { get; init; }

    /// <summary>Gets the daily sickness rate of the employer.</summary>
    public Optional<decimal?> KtgEmployerRatePercent { get; init; }

    /// <summary>Gets the family allowance fund rate of the employer.</summary>
    public Optional<decimal?> FakEmployerRatePercent { get; init; }

    /// <summary>Gets the share of the pension contributions the employer pays.</summary>
    public Optional<decimal?> BvgEmployerSharePercent { get; init; }

    /// <summary>Gets the risk rate of the pension fund.</summary>
    public Optional<decimal?> BvgRiskRatePercent { get; init; }

    /// <summary>Gets the monthly allowance of a pensioner.</summary>
    public Optional<decimal?> PensionerAllowanceMonthly { get; init; }

    /// <summary>Gets the default canton of work.</summary>
    public Optional<string?> DefaultWorkCanton { get; init; }

    /// <summary>Gets the AHV member number.</summary>
    public Optional<string?> AhvMemberNumber { get; init; }

    /// <summary>Gets the accident insurer.</summary>
    public Optional<string?> UvgInsurer { get; init; }

    /// <summary>Gets the pension fund.</summary>
    public Optional<string?> BvgInsurer { get; init; }

    /// <summary>Gets the numbers of the company as a withholding tax debtor.</summary>
    public Optional<IReadOnlyList<string>?> WithholdingDebtorNumbers { get; init; }
}
