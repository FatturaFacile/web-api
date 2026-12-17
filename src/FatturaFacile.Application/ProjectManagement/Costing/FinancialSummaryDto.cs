// <copyright file="FinancialSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>The financial figures of a project.</summary>
public sealed record FinancialSummaryDto
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the total contract revenue.</summary>
    public decimal TotalContractRevenue { get; init; }

    /// <summary>Gets the total invoiced revenue.</summary>
    public decimal TotalInvoicedRevenue { get; init; }

    /// <summary>Gets the total recognized revenue.</summary>
    public decimal TotalRecognizedRevenue { get; init; }

    /// <summary>Gets the actual labour cost.</summary>
    public decimal ActualLabourCost { get; init; }

    /// <summary>Gets the actual material cost.</summary>
    public decimal ActualMaterialCost { get; init; }

    /// <summary>Gets the actual supplier cost.</summary>
    public decimal ActualSupplierCost { get; init; }

    /// <summary>Gets the actual fleet cost.</summary>
    public decimal ActualFleetCost { get; init; }

    /// <summary>Gets the actual expense cost.</summary>
    public decimal ActualExpenseCost { get; init; }

    /// <summary>Gets the total actual cost.</summary>
    public decimal TotalActualCost { get; init; }

    /// <summary>Gets the committed po cost.</summary>
    public decimal CommittedPoCost { get; init; }

    /// <summary>Gets the gross profit amount.</summary>
    public decimal GrossProfitAmount { get; init; }

    /// <summary>Gets the gross profit percentage.</summary>
    public decimal GrossProfitPercentage { get; init; }

    /// <summary>Gets the budget at completion.</summary>
    public decimal BudgetAtCompletion { get; init; }

    /// <summary>Gets the planned value.</summary>
    public decimal PlannedValue { get; init; }

    /// <summary>Gets the earned value.</summary>
    public decimal EarnedValue { get; init; }

    /// <summary>Gets the cost performance index.</summary>
    public decimal CostPerformanceIndex { get; init; }

    /// <summary>Gets the schedule performance index.</summary>
    public decimal SchedulePerformanceIndex { get; init; }

    /// <summary>Gets the estimate at completion.</summary>
    public decimal EstimateAtCompletion { get; init; }

    /// <summary>Gets the estimate to complete.</summary>
    public decimal EstimateToComplete { get; init; }

    /// <summary>Gets the variance at completion.</summary>
    public decimal VarianceAtCompletion { get; init; }

    /// <summary>Gets when the figures were computed.</summary>
    public DateTime LastRecalculatedAt { get; init; }
}
