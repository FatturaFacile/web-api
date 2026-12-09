// <copyright file="ConsumptionBudgetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiOrchestrator.Telemetry;

/// <summary>
/// The utilisation of the monthly budget.
/// </summary>
/// <param name="MonthlyCap">The cap, or <see langword="null"/> for none.</param>
/// <param name="Currency">The currency of the budget.</param>
/// <param name="MonthSpend">What this month cost so far, with six decimals.</param>
/// <param name="UtilizationPercent">The share of the cap spent, or <see langword="null"/> without a cap.</param>
/// <param name="Exceeded">Whether the cap is spent.</param>
/// <param name="DegradeToLocalOnBudgetExceeded">Whether a spent budget degrades to a local model.</param>
/// <param name="DataResidencyMode">The data residency mode.</param>
public sealed record ConsumptionBudgetDto(
    string? MonthlyCap,
    string Currency,
    string MonthSpend,
    decimal? UtilizationPercent,
    bool Exceeded,
    bool DegradeToLocalOnBudgetExceeded,
    string DataResidencyMode);
