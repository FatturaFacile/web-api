// <copyright file="JobPnlDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Jobs;

/// <summary>The profit and loss of a job against its budget (Laravel "CostCenterReportService::jobPnl").</summary>
public sealed record JobPnlDto
{
    /// <summary>Gets the job.</summary>
    public Guid JobId { get; init; }

    /// <summary>Gets the code of the job.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name of the job.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the status of the job.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the value of the contract.</summary>
    public decimal ContractValue { get; init; }

    /// <summary>Gets the revenue posted to the job.</summary>
    public decimal InvoicedToDate { get; init; }

    /// <summary>Gets the contract value not yet invoiced.</summary>
    public decimal OpenToInvoice { get; init; }

    /// <summary>Gets the direct material costs.</summary>
    public decimal DirectMaterial { get; init; }

    /// <summary>Gets the direct labor costs.</summary>
    public decimal DirectLabor { get; init; }

    /// <summary>Gets the other direct costs.</summary>
    public decimal OtherDirectCosts { get; init; }

    /// <summary>Gets the overhead allocated to the job.</summary>
    public decimal AllocatedOverheads { get; init; }

    /// <summary>Gets the direct costs plus the allocated overhead.</summary>
    public decimal ActualCost { get; init; }

    /// <summary>Gets the estimated cost of the job.</summary>
    public decimal EstimatedCostBudget { get; init; }

    /// <summary>Gets the share of the estimated cost already spent.</summary>
    public decimal CostConsumedPercent { get; init; }

    /// <summary>Gets the estimated cost not yet spent.</summary>
    public decimal OpenCommitments { get; init; }

    /// <summary>Gets the hours of the direct labor postings.</summary>
    public decimal LaborHours { get; init; }

    /// <summary>Gets the revenue less the actual cost.</summary>
    public decimal ActualMargin { get; init; }

    /// <summary>Gets the contract value less the estimated cost.</summary>
    public decimal EstimatedMargin { get; init; }

    /// <summary>Gets the contract value less the estimate at completion.</summary>
    public decimal ProjectedFinalMargin { get; init; }

    /// <summary>Gets the completion by cost, at most 100.</summary>
    public decimal CompletionPercent { get; init; }
}
