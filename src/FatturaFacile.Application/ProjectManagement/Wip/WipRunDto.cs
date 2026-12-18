// <copyright file="WipRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Wip;

/// <summary>A period-end work in progress valuation run of a project.</summary>
public record WipRunDto
{
    /// <summary>Gets the run.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the recognition run behind the valuation.</summary>
    public Guid? RevenueRecognitionId { get; init; }

    /// <summary>Gets the period end.</summary>
    public DateOnly PeriodEndDate { get; init; }

    /// <summary>Gets the valuation method.</summary>
    public string ValuationMethod { get; init; } = string.Empty;

    /// <summary>Gets the accounting standard.</summary>
    public string AccountingStandard { get; init; } = string.Empty;

    /// <summary>Gets the actual cost to date.</summary>
    public decimal CumulativeActualCostToDate { get; init; }

    /// <summary>Gets the estimated total cost at completion.</summary>
    public decimal EstimatedTotalCostAtCompletion { get; init; }

    /// <summary>Gets the completion ratio (0 to 1).</summary>
    public decimal CompletionRatio { get; init; }

    /// <summary>Gets the revenue recognised to date.</summary>
    public decimal RecognizedRevenueToDate { get; init; }

    /// <summary>Gets the revenue billed to date.</summary>
    public decimal BilledToDate { get; init; }

    /// <summary>Gets the contract asset (positive) or the contract liability (negative).</summary>
    public decimal WipAssetOrDeferredRevenueDiff { get; init; }

    /// <summary>Gets the provision of the expected loss.</summary>
    public decimal ExpectedLossProvision { get; init; }

    /// <summary>Gets the ledger entry of the recognition.</summary>
    public Guid? GlJournalEntryId { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;
}
