// <copyright file="PayrollSwissSettingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The Swiss payroll settings of the company, as returned to clients.</summary>
public sealed record PayrollSwissSettingsDto
{
    /// <summary>Gets the identifier, none while the company has not stored settings yet.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the company, none for the default settings.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the AHV rate of the employee, in percent.</summary>
    public string AhvEmployeeRatePercent { get; init; } = "0.0000";

    /// <summary>Gets the AHV rate of the employer, in percent.</summary>
    public string AhvEmployerRatePercent { get; init; } = "0.0000";

    /// <summary>Gets the AHV administration cost rate, in percent.</summary>
    public string AhvAdministrationCostPercent { get; init; } = "0.0000";

    /// <summary>Gets the ALV rate of the employee, in percent.</summary>
    public string AlvEmployeeRatePercent { get; init; } = "0.0000";

    /// <summary>Gets the ALV rate of the employer, in percent.</summary>
    public string AlvEmployerRatePercent { get; init; } = "0.0000";

    /// <summary>Gets the annual ceiling of the ALV salary.</summary>
    public string AlvAnnualCeiling { get; init; } = "0.00";

    /// <summary>Gets the annual ceiling of the UVG salary.</summary>
    public string UvgAnnualCeiling { get; init; } = "0.00";

    /// <summary>Gets the non-occupational accident rate of the employee, in percent.</summary>
    public string NbuEmployeeRatePercent { get; init; } = "0.0000";

    /// <summary>Gets the occupational accident rate of the employer, in percent.</summary>
    public string BuEmployerRatePercent { get; init; } = "0.0000";

    /// <summary>Gets the daily sickness rate of the employee, in percent.</summary>
    public string KtgEmployeeRatePercent { get; init; } = "0.0000";

    /// <summary>Gets the daily sickness rate of the employer, in percent.</summary>
    public string KtgEmployerRatePercent { get; init; } = "0.0000";

    /// <summary>Gets the family allowance fund rate of the employer, in percent.</summary>
    public string FakEmployerRatePercent { get; init; } = "0.0000";

    /// <summary>Gets the share of the pension contributions the employer pays, in percent.</summary>
    public string BvgEmployerSharePercent { get; init; } = "0.0000";

    /// <summary>Gets the risk rate of the pension fund, in percent.</summary>
    public string BvgRiskRatePercent { get; init; } = "0.0000";

    /// <summary>Gets the monthly allowance of a pensioner.</summary>
    public string PensionerAllowanceMonthly { get; init; } = "0.00";

    /// <summary>Gets the default canton of work.</summary>
    public string DefaultWorkCanton { get; init; } = string.Empty;

    /// <summary>Gets the AHV member number of the company.</summary>
    public string? AhvMemberNumber { get; init; }

    /// <summary>Gets the accident insurer.</summary>
    public string? UvgInsurer { get; init; }

    /// <summary>Gets the pension fund.</summary>
    public string? BvgInsurer { get; init; }

    /// <summary>Gets the numbers of the company as a withholding tax debtor.</summary>
    public IReadOnlyList<string> WithholdingDebtorNumbers { get; init; } = [];

    /// <summary>Gets the moment the row was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the moment the row was last changed.</summary>
    public DateTime? UpdatedAt { get; init; }

    /// <summary>Gets a value indicating whether the settings are the defaults that no company has stored.</summary>
    public bool IsGeneric { get; init; }
}
