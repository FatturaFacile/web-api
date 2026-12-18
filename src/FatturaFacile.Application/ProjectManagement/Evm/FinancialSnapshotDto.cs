// <copyright file="FinancialSnapshotDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>The financial and earned value figures of a project or of a WBS node on a day.</summary>
public sealed record FinancialSnapshotDto
{
    /// <summary>Gets the snapshot.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the task (WBS node); none for the project.</summary>
    public Guid? WbsNodeId { get; init; }

    /// <summary>Gets the day.</summary>
    public DateOnly SnapshotDate { get; init; }

    /// <summary>Gets the currency.</summary>
    public string CurrencyCode { get; init; } = string.Empty;

    /// <summary>Gets the budget at completion.</summary>
    [FixedScaleDecimal(4)]
    public decimal BudgetAtCompletionBac { get; init; }

    /// <summary>Gets the planned value.</summary>
    [FixedScaleDecimal(4)]
    public decimal PlannedValuePv { get; init; }

    /// <summary>Gets the earned value.</summary>
    [FixedScaleDecimal(4)]
    public decimal EarnedValueEv { get; init; }

    /// <summary>Gets the actual cost.</summary>
    [FixedScaleDecimal(4)]
    public decimal ActualCostAc { get; init; }

    /// <summary>Gets the committed cost.</summary>
    [FixedScaleDecimal(4)]
    public decimal CommittedCost { get; init; }

    /// <summary>Gets the cost variance.</summary>
    [FixedScaleDecimal(4)]
    public decimal CostVarianceCv { get; init; }

    /// <summary>Gets the schedule variance.</summary>
    [FixedScaleDecimal(4)]
    public decimal ScheduleVarianceSv { get; init; }

    /// <summary>Gets the cost performance index.</summary>
    [FixedScaleDecimal(4)]
    public decimal? CostPerformanceIndexCpi { get; init; }

    /// <summary>Gets the schedule performance index.</summary>
    [FixedScaleDecimal(4)]
    public decimal? SchedulePerformanceIndexSpi { get; init; }

    /// <summary>Gets the traffic light of the cost performance index.</summary>
    public string CpiLight { get; init; } = string.Empty;

    /// <summary>Gets the traffic light of the schedule performance index.</summary>
    public string SpiLight { get; init; } = string.Empty;

    /// <summary>Gets the estimate at completion.</summary>
    [FixedScaleDecimal(4)]
    public decimal EstimateAtCompletionEac { get; init; }

    /// <summary>Gets the estimate to complete.</summary>
    [FixedScaleDecimal(4)]
    public decimal EstimateToCompleteEtc { get; init; }

    /// <summary>Gets the variance at completion.</summary>
    [FixedScaleDecimal(4)]
    public decimal VarianceAtCompletionVac { get; init; }

    /// <summary>Gets the budget absorption in percent.</summary>
    [FixedScaleDecimal(2)]
    public decimal? BudgetAbsorptionPercent { get; init; }

    /// <summary>Gets the recognized revenue.</summary>
    [FixedScaleDecimal(4)]
    public decimal RecognizedRevenue { get; init; }

    /// <summary>Gets the gross margin.</summary>
    [FixedScaleDecimal(4)]
    public decimal GrossMarginAmount { get; init; }

    /// <summary>Gets the gross margin in percent.</summary>
    [FixedScaleDecimal(2)]
    public decimal? GrossMarginPercent { get; init; }

    /// <summary>Gets the manual estimate to complete.</summary>
    [FixedScaleDecimal(4)]
    public decimal? ManualEtcOverride { get; init; }

    /// <summary>Gets what caused the snapshot.</summary>
    public string SnapshotTrigger { get; init; } = string.Empty;

    /// <summary>Gets the version of the formulas.</summary>
    public string CalculationVersion { get; init; } = string.Empty;

    /// <summary>Gets the reconciliation with the statutory valuation.</summary>
    [JsonConverter(typeof(RawJsonStringConverter))]
    public string? Reconciliation { get; init; }

    /// <summary>Gets when the snapshot was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets when the snapshot was last changed.</summary>
    public DateTime? UpdatedAt { get; init; }

    /// <summary>Builds the answer of a snapshot.</summary>
    /// <param name="snapshot">The snapshot.</param>
    /// <returns>The answer.</returns>
    public static FinancialSnapshotDto From(PrjFinancialSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        return new FinancialSnapshotDto
        {
            Id = snapshot.Id,
            ProjectId = snapshot.ProjectId,
            WbsNodeId = snapshot.WbsNodeId,
            SnapshotDate = snapshot.SnapshotDate,
            CurrencyCode = snapshot.CurrencyCode,
            BudgetAtCompletionBac = snapshot.BudgetAtCompletion,
            PlannedValuePv = snapshot.PlannedValue,
            EarnedValueEv = snapshot.EarnedValue,
            ActualCostAc = snapshot.ActualCost,
            CommittedCost = snapshot.CommittedCost,
            CostVarianceCv = snapshot.CostVariance,
            ScheduleVarianceSv = snapshot.ScheduleVariance,
            CostPerformanceIndexCpi = snapshot.CostPerformanceIndex,
            SchedulePerformanceIndexSpi = snapshot.SchedulePerformanceIndex,
            CpiLight = FinancialEvm.TrafficLight(snapshot.CostPerformanceIndex),
            SpiLight = FinancialEvm.TrafficLight(snapshot.SchedulePerformanceIndex),
            EstimateAtCompletionEac = snapshot.EstimateAtCompletion,
            EstimateToCompleteEtc = snapshot.EstimateToComplete,
            VarianceAtCompletionVac = snapshot.VarianceAtCompletion,
            BudgetAbsorptionPercent = snapshot.BudgetAbsorptionPercent,
            RecognizedRevenue = snapshot.RecognizedRevenue,
            GrossMarginAmount = snapshot.GrossMarginAmount,
            GrossMarginPercent = snapshot.GrossMarginPercent,
            ManualEtcOverride = snapshot.ManualEtcOverride,
            SnapshotTrigger = snapshot.SnapshotTrigger,
            CalculationVersion = snapshot.CalculationVersion,
            Reconciliation = snapshot.Reconciliation,
            CreatedAt = snapshot.CreatedAt,
            UpdatedAt = snapshot.UpdatedAt,
        };
    }
}
