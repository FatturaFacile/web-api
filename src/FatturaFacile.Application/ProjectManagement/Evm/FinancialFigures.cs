// <copyright file="FinancialFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>The earned value figures of a project or of a WBS node, with four decimals.</summary>
/// <param name="BudgetAtCompletion">The budget at completion.</param>
/// <param name="PlannedValue">The planned value.</param>
/// <param name="EarnedValue">The earned value.</param>
/// <param name="ActualCost">The actual cost.</param>
/// <param name="CostVariance">The cost variance.</param>
/// <param name="ScheduleVariance">The schedule variance.</param>
/// <param name="CostPerformanceIndex">The cost performance index; null while the actual cost is zero.</param>
/// <param name="SchedulePerformanceIndex">The schedule performance index; null while the planned value is zero.</param>
/// <param name="EstimateAtCompletion">The estimate at completion.</param>
/// <param name="EstimateToComplete">The estimate to complete.</param>
/// <param name="VarianceAtCompletion">The variance at completion.</param>
/// <param name="BudgetAbsorptionPercent">The share of the budget spent, in percent; null without budget.</param>
/// <param name="ManualEtcOverride">The manual estimate to complete that replaced the formula, when there is one.</param>
public sealed record FinancialFigures(
    decimal BudgetAtCompletion,
    decimal PlannedValue,
    decimal EarnedValue,
    decimal ActualCost,
    decimal CostVariance,
    decimal ScheduleVariance,
    decimal? CostPerformanceIndex,
    decimal? SchedulePerformanceIndex,
    decimal EstimateAtCompletion,
    decimal EstimateToComplete,
    decimal VarianceAtCompletion,
    decimal? BudgetAbsorptionPercent,
    decimal? ManualEtcOverride);
