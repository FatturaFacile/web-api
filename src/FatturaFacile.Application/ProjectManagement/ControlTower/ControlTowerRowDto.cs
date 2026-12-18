// <copyright file="ControlTowerRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.ControlTower;

/// <summary>The budget, exposure and forecast of one WBS node and cost category.</summary>
public sealed record ControlTowerRowDto
{
    /// <summary>Gets the baseline cost line.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the WBS node.</summary>
    public Guid WbsNodeId { get; init; }

    /// <summary>Gets the cost category.</summary>
    public string CostCategory { get; init; } = string.Empty;

    /// <summary>Gets the baseline cost.</summary>
    public decimal BaselineCost { get; init; }

    /// <summary>Gets the approved variations.</summary>
    public decimal ApprovedVariations { get; init; }

    /// <summary>Gets the revised budget.</summary>
    public decimal RevisedBudget { get; init; }

    /// <summary>Gets the committed amount not yet invoiced.</summary>
    public decimal CommittedUninvoiced { get; init; }

    /// <summary>Gets the received amount not yet invoiced.</summary>
    public decimal ReceivedAccrued { get; init; }

    /// <summary>Gets the invoiced or labour amount.</summary>
    public decimal ActualInvoicedLabor { get; init; }

    /// <summary>Gets the total exposure.</summary>
    public decimal TotalExposure { get; init; }

    /// <summary>Gets the estimate to complete.</summary>
    public decimal Etc { get; init; }

    /// <summary>Gets the estimate at completion.</summary>
    public decimal Eac { get; init; }

    /// <summary>Gets the manual estimate to complete.</summary>
    public decimal? ManualEtcOverride { get; init; }
}
