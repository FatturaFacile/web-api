// <copyright file="BaselineLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.ControlTower;

/// <summary>A baseline cost line of one WBS node and cost category.</summary>
public sealed record BaselineLineDto
{
    /// <summary>Gets the line.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the baseline budget.</summary>
    public Guid BaselineBudgetId { get; init; }

    /// <summary>Gets the WBS node.</summary>
    public Guid WbsNodeId { get; init; }

    /// <summary>Gets the cost category.</summary>
    public string CostCategory { get; init; } = string.Empty;

    /// <summary>Gets the budgeted quantity.</summary>
    [FixedScaleDecimal(4)]
    public decimal BudgetedQty { get; init; }

    /// <summary>Gets the budgeted unit cost.</summary>
    [FixedScaleDecimal(4)]
    public decimal BudgetedUnitCost { get; init; }

    /// <summary>Gets the baseline cost.</summary>
    [FixedScaleDecimal(4)]
    public decimal TotalBaselineCost { get; init; }

    /// <summary>Gets the approved variations.</summary>
    [FixedScaleDecimal(4)]
    public decimal ApprovedVariations { get; init; }

    /// <summary>Gets the revised budget.</summary>
    [FixedScaleDecimal(4)]
    public decimal RevisedBudget { get; init; }

    /// <summary>Gets the manual estimate to complete.</summary>
    [FixedScaleDecimal(4)]
    public decimal? ManualEtcOverride { get; init; }

    /// <summary>Builds the answer of a line.</summary>
    /// <param name="line">The line.</param>
    /// <returns>The answer.</returns>
    public static BaselineLineDto From(PrjBaselineWbsCostLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return new BaselineLineDto
        {
            Id = line.Id,
            BaselineBudgetId = line.BaselineBudgetId,
            WbsNodeId = line.WbsNodeId,
            CostCategory = line.CostCategory,
            BudgetedQty = line.BudgetedQty,
            BudgetedUnitCost = line.BudgetedUnitCost,
            TotalBaselineCost = line.TotalBaselineCost,
            ApprovedVariations = line.ApprovedVariations,
            RevisedBudget = line.RevisedBudget,
            ManualEtcOverride = line.ManualEtcOverride,
        };
    }
}
