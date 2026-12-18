// <copyright file="ControlTowerKpisDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.ControlTower;

/// <summary>The totals of the control tower.</summary>
public sealed record ControlTowerKpisDto
{
    /// <summary>Gets the contracted revenue.</summary>
    public decimal ContractedRevenue { get; init; }

    /// <summary>Gets the baseline cost.</summary>
    public decimal TotalBaseline { get; init; }

    /// <summary>Gets the approved variations.</summary>
    public decimal TotalVariations { get; init; }

    /// <summary>Gets the revised budget.</summary>
    public decimal TotalRevisedBudget { get; init; }

    /// <summary>Gets the committed amount.</summary>
    public decimal TotalCommitted { get; init; }

    /// <summary>Gets the accrued amount.</summary>
    public decimal TotalAccrued { get; init; }

    /// <summary>Gets the actual amount.</summary>
    public decimal TotalActual { get; init; }

    /// <summary>Gets the exposure.</summary>
    public decimal TotalExposure { get; init; }

    /// <summary>Gets the estimate to complete.</summary>
    public decimal TotalEtc { get; init; }

    /// <summary>Gets the estimate at completion.</summary>
    public decimal TotalEac { get; init; }

    /// <summary>Gets the margin of the baseline in percent.</summary>
    public decimal InitialMarginPct { get; init; }

    /// <summary>Gets the expected margin in percent.</summary>
    public decimal ExpectedMarginPct { get; init; }

    /// <summary>Gets a value indicating whether the estimate at completion exceeds the contracted revenue.</summary>
    public bool CfoRedAlert { get; init; }
}
