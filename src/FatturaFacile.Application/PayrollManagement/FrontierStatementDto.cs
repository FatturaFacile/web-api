// <copyright file="FrontierStatementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The Art. 165 TUIR statement of a frontier worker: income, franchigia, IRPEF, Swiss tax paid and the foreign tax credit.</summary>
public sealed record FrontierStatementDto
{
    /// <summary>Gets the employee, or <see langword="null"/> for a simulation.</summary>
    public Guid? EmployeeId { get; init; }

    /// <summary>Gets the name of the employee, or <see langword="null"/> for a simulation.</summary>
    public string? EmployeeName { get; init; }

    /// <summary>Gets the calendar year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the regime the statement was calculated for.</summary>
    public string Regime { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the regime is taxed in Italy.</summary>
    public bool Applicable { get; init; }

    /// <summary>Gets the CHF/EUR rate with six decimals.</summary>
    public string ExchangeRate { get; init; } = string.Empty;

    /// <summary>Gets where the rate comes from: "request" or "parameters".</summary>
    public string ExchangeRateSource { get; init; } = "request";

    /// <summary>Gets the income.</summary>
    public FrontierIncomeDto Income { get; init; } = new();

    /// <summary>Gets the franchigia in euro.</summary>
    public string FranchigiaEur { get; init; } = "0.00";

    /// <summary>Gets the IRPEF taxable base in euro.</summary>
    public string TaxableBaseEur { get; init; } = "0.00";

    /// <summary>Gets the Swiss tax.</summary>
    public FrontierSwissTaxDto SwissTax { get; init; } = new();

    /// <summary>Gets the IRPEF.</summary>
    public FrontierIrpefDto Irpef { get; init; } = new();

    /// <summary>Gets the foreign tax credit of art. 165 TUIR in euro.</summary>
    public string CreditArt165Eur { get; init; } = "0.00";

    /// <summary>Gets the IRPEF still due in Italy in euro.</summary>
    public string ResidualIrpefEur { get; init; } = "0.00";

    /// <summary>Gets the Swiss tax that exceeds the credit in euro.</summary>
    public string ExcessCreditEur { get; init; } = "0.00";

    /// <summary>Gets the warnings as codes the UI translates.</summary>
    public IReadOnlyList<string> Warnings { get; init; } = [];

    /// <summary>Gets the frozen statement of the year, when there is one.</summary>
    public FrontierFrozenDto? Frozen { get; init; }
}
