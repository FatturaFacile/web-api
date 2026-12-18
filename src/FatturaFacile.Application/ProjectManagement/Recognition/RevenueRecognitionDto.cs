// <copyright file="RevenueRecognitionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Recognition;

/// <summary>A revenue recognition run of a project.</summary>
public sealed record RevenueRecognitionDto
{
    /// <summary>Gets the run.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the accounting date.</summary>
    public DateOnly AccountingPeriodDate { get; init; }

    /// <summary>Gets the recognition method.</summary>
    public string? RecognitionMethod { get; init; }

    /// <summary>Gets the contract value.</summary>
    public decimal ContractValue { get; init; }

    /// <summary>Gets the actual cost to date.</summary>
    public decimal CumulativeActualCost { get; init; }

    /// <summary>Gets the estimated total cost.</summary>
    public decimal EstimatedTotalCost { get; init; }

    /// <summary>Gets the completion percentage.</summary>
    public decimal CompletionPercentage { get; init; }

    /// <summary>Gets the revenue recognised to date.</summary>
    public decimal CumulativeRecognizedRevenue { get; init; }

    /// <summary>Gets the revenue recognised by this run.</summary>
    public decimal PeriodRevenue { get; init; }

    /// <summary>Gets the revenue billed to date.</summary>
    public decimal CumulativeBilledRevenue { get; init; }

    /// <summary>Gets the contract asset.</summary>
    public decimal ContractAssetBalance { get; init; }

    /// <summary>Gets the change of the contract asset in this run.</summary>
    public decimal PeriodContractAssetAdjustment { get; init; }

    /// <summary>Gets the cost of revenue to date.</summary>
    public decimal CumulativeCostOfRevenue { get; init; }

    /// <summary>Gets the cost of revenue released by this run.</summary>
    public decimal PeriodCostOfRevenue { get; init; }

    /// <summary>Gets a value indicating whether the run booked an entry in the ledger.</summary>
    public bool IsPostedToGl { get; init; }
}
