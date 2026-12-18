// <copyright file="EvmFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>The earned value figures of a project at a date.</summary>
/// <param name="PercentComplete">The actual percent complete.</param>
/// <param name="PlannedPercentComplete">The planned percent complete.</param>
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
/// <param name="Health">The health: green, yellow or red.</param>
public sealed record EvmFigures(
    decimal PercentComplete,
    decimal PlannedPercentComplete,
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
    string Health);
